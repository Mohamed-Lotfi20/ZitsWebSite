using companyZITS.Core.ModelDto;
using companyZITS.Core.Helpers;
using companyZITS.Core;
using companyZITS.Core.IRepositories;
using companyZITS.Core.Models;
using companyZITS.EF.Helpers;
using companyZITS.EF.Repositories;
using companyZITS.Services.IServices;
using companyZITS.Services.Services;
using FirebaseAdmin.Messaging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;
using companyZITS.Core.SearchModels;
using companyZITS.Api.Dtos;

namespace companyZITS.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        int MenuId = 10;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageService _imageService;
        private readonly IAuthService _authService;
        private readonly ITokenService _tokenService;
        private readonly ISmsService _smsService;

        private readonly IStringLocalizer<UsersController> _localizer;
        public UsersController(ITokenService tokenService, IStringLocalizer<UsersController> localizer, IUnitOfWork unitOfWork, ISmsService smsService, IImageService imageService, IAuthService authService)
        {
            _localizer = localizer;
            _unitOfWork = unitOfWork;
            _imageService = imageService;
            _authService = authService;
            _tokenService = tokenService;
            _smsService = smsService;

        }

        private int GetUserTypeId()
        {
            return int.Parse(User.FindFirst("userTypeId")?.Value ?? "0");
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirst("uid")?.Value ?? "0");
        }

        [HttpGet]
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.UserSM sm)
        {

            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole").Value });
                }

                // Define the filter criteria with correct logical grouping
                Expression<Func<UsersView, bool>> criteria = c => (
                    (string.IsNullOrEmpty(filterParams.SearchValue) ||
                     c.FullName.Contains(filterParams.SearchValue) ||
                     c.Email.Contains(filterParams.SearchValue) ||
                     c.Mobile.Contains(filterParams.SearchValue))
                    &&
                    (sm == null || sm.UserTypeId == null || c.UserTypeId == sm.UserTypeId)
                    &&
                    (sm == null || sm.GovernmentId == null || c.GovernmentId == sm.GovernmentId)
                    &&
                    (sm == null || sm.CityId == null || c.CityId == sm.CityId));
                    

                var _list = _unitOfWork.UsersView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<UsersView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

                return Ok(new { items = list, itemsCount = list.TotalCount, totalPages = list.TotalPages });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while processing the request.", details = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {

            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole").Value });
                }

                var user = await _unitOfWork.UsersView.FindAsync(c => c.Id == id);

                if (user != null)
                {
                    return Ok(new { result = user, rank = user.RowNo, totalCount = await _unitOfWork.UsersView.CountAsync() });
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpGet("PreparedForInsert")]

        public async Task<IActionResult> PreparedForInsert()
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole").Value });
                }

                var last = _unitOfWork.Users.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
                var lastView = _unitOfWork.UsersView.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();

                long rank = 0;
                long id = 0;
                if (last != null)
                {
                    id = last.Id;
                    if (lastView == null)
                        rank = 0;
                    else
                        rank = lastView.RowNo ?? 0;
                }
                return Ok(new
                {
                    id = id + 1,
                    rank = rank + 1,
                    totalCount = await _unitOfWork.UsersView.CountAsync()
                });

            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] UsersDTO dto)
        {
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole").Value });
            }

            if (dto == null)
            {
                return BadRequest(new { message = "Invalid data." });
            }
            int userId = GetUserId();
            if (dto.UserTypeId <= 0)
                return BadRequest(new { Message = _localizer.GetString("checkUserType").Value });

            if (await _unitOfWork.Users.AnyAsync(u => u.Email == dto.Email))
                return BadRequest(new { Message = _localizer.GetString("emailIsExists").Value });

            if (await _unitOfWork.Users.AnyAsync(u => u.Mobile == dto.Mobile))
                return BadRequest(new { Message = _localizer.GetString("mobileIsExists").Value });
            try
            {
                var refreshToken = _tokenService.GenerateRefreshToken();
              
                var userAddress = new UserAddress
                {
                    GovernmentId = dto.GovernmentId,
                    CityId = dto.CityId,
                    Address = dto.Address
                };

                await _unitOfWork.UsersAddress.AddAsync(userAddress);
                await _unitOfWork.CompleteAsync();

                var user = new User
                {
                    UserTypeId = dto.UserTypeId,
                    FullName = dto.FullName,
                    Email = dto.Email,
                    Mobile = dto.Mobile,
                    Password = Encryption.Encryptdata(Encryption.Encryptdata(dto.Password)),
                    DefaultLang = dto.DefaultLang,
                    RefreshToken = refreshToken,
                    InsertDate = DateTime.Now.GetLocalDateTime(),
                    InsertedUserId = userId,
                    IsDeleted = false,
                    LastModifiedDate = null,
                    LastModifiedUserId = null,
                    IsInTop = dto.IsInTop,
                };

                if (_imageService.IsBase64(dto.Photo.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    user.PhotoURL = _imageService.Upload(imgName, dto.Photo.Base64String, "UsersPhoto");
                }

                await _unitOfWork.Users.AddAsync(user);
                await _unitOfWork.CompleteAsync();

                userAddress.UserId = user.Id;
                _unitOfWork.UsersAddress.Update(userAddress);
                await _unitOfWork.CompleteAsync();

                var AddedUser = _unitOfWork.UsersView.Find(c => c.Id == user.Id);

                return Ok(new
                {
                    result = user,
                    rank = AddedUser.RowNo,
                    totalCount = await _unitOfWork.UsersView.CountAsync()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id,int addressId, [FromBody] UsersPutDTO dto)
        {

            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole").Value });
            }

            if (dto == null)
                return BadRequest(new { message = _localizer.GetString("invalidData").Value });

            if (dto.Id != id)
                return BadRequest(new { message = _localizer.GetString("mismatchedId").Value });
    

            int userId = GetUserId();
            if (dto.UserTypeId <= 0)
                return BadRequest(new { Message = _localizer.GetString("checkUserType").Value });

            if (await _unitOfWork.Users.AnyAsync(u => u.Email == dto.Email && u.Id != dto.Id)) 
                return BadRequest(new { Message = _localizer.GetString("emailIsExists").Value });

            if (await _unitOfWork.Users.AnyAsync(u => u.Mobile == dto.Mobile && u.Id != dto.Id))
                return BadRequest(new { Message = _localizer.GetString("mobileIsExists").Value });
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(id);

                if (user == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow").Value });

                if (user.IsAdmin == true)
                {
                    if (userId != user.Id)
                    {
                        return BadRequest(new { message = _localizer.GetString("checkRole").Value });
                    }
                }

                var userAddress =await _unitOfWork.UsersAddress.FindAsync(c => c.Id == addressId && c.UserId == user.Id);
                if (userAddress == null)
                {
                    return NotFound(new { message = _localizer.GetString("notFoundRow").Value });
                }

                user.UserTypeId = dto.UserTypeId;
                user.FullName = dto.FullName;
                user.Mobile = dto.Mobile;
                user.Email = dto.Email;
                user.DefaultLang = dto.DefaultLang;                
                user.IsInTop = dto.IsInTop;
                _unitOfWork.Users.Update(user);

                userAddress.CityId = dto.CityId;
                userAddress.GovernmentId = dto.GovernmentId;
                userAddress.Address = dto.Address;
                _unitOfWork.UsersAddress.Update(userAddress);
                _unitOfWork.Complete();

                var AddedUser = _unitOfWork.UsersView.GetById( user.Id);

                return Ok(new
                {
                    result = user,
                    rank = AddedUser.RowNo,
                    totalCount = await _unitOfWork.UsersView.CountAsync()
                });
            }
            catch (Exception ex)
            {
                if (ex.InnerException.ToString().Contains("Cannot insert duplicate key in object"))
                    return BadRequest(new { message = _localizer.GetString("alreadyExists").Value });
                return BadRequest(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPut("UpdatePhoto/{id}")]
        public IActionResult UpdatePhoto(int id, [FromBody] Dtos.PhotoDTO dto)
        {

            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole").Value    });
                }

                var user = _unitOfWork.Users.GetById(id);

                if (user == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow").Value    });

                if (user.IsAdmin == true)
                {
                    var currentUser = GetUserId();

                    if (currentUser != user.Id)
                    {
                        return BadRequest(new { message = _localizer.GetString("checkRole").Value });
                    }
                }


                var obj = _unitOfWork.Users.Find(c => c.Id == id && c.IsDeleted != true);

                if (obj == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow").Value });
               
                var PhotoURL = obj.PhotoURL;
                obj.PhotoTitle = dto.PhotoTitle;
                obj.PhotoDiscription = dto.PhotoDiscription;
                obj.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();
                obj.LastModifiedUserId = user.Id;

                if (_imageService.IsBase64(dto.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    obj.PhotoURL = _imageService.Upload(imgName, dto.Base64String, "UsersPhoto");
                }
                else
                {
                    return BadRequest(new { message = _localizer.GetString("makeSureFromBaseString").Value });

                }


                _unitOfWork.Users.Update(obj);
                _unitOfWork.Complete();

                if (PhotoURL != null)
                    _imageService.DeleteFile(PhotoURL);

                return Ok(obj);
            }
            catch (Exception ex)
            {
                if (ex.InnerException.ToString().Contains("Cannot insert duplicate key in object"))
                    return BadRequest(new { message = _localizer.GetString("alreadyExists").Value });
                return BadRequest(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpDelete("DeletePhoto/{id}")]
        public IActionResult DeletePhoto(int id)
        {
            int userId = GetUserId();


            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole").Value });
            }

            var User = _unitOfWork.Users.Find(c => c.Id == id && c.IsDeleted != true);
            if (User == null)
                return NotFound(new { message = _localizer.GetString("notFoundRow").Value });


            if (User.IsAdmin == true)
            {
                if (userId != User.Id)
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole").Value });
                }
                return BadRequest(new { message = _localizer.GetString("notAllow").Value });
            }

            try
            {

                var PhotoURL = User.PhotoURL;
                User.PhotoURL = null;
                User.LastModifiedUserId = userId;
                User.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();

                _unitOfWork.Users.Update(User);
                _unitOfWork.Complete();

                if (PhotoURL != null)
                    _imageService.DeleteFile(PhotoURL);


            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData").Value });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully").Value });
        }
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            int userId = GetUserId();

            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole").Value });
            }
            var user = _unitOfWork.Users.GetById(id);

            if (user == null)
                return NotFound(new { message = _localizer.GetString("notFoundRow").Value });

            if (user.IsAdmin == true)
            {
                if (userId != user.Id)
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole").Value });
                }
                return BadRequest(new { message = _localizer.GetString("notAllow").Value });
            }


            try
            {
                var PhotoURL = user.PhotoURL;
                user.PhotoURL = null;
                user.LastModifiedUserId = userId;
                user.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();
                user.IsDeleted = true;

                _unitOfWork.Users.Update(user);
                _unitOfWork.Complete();
                
                if(PhotoURL !=null)
                  _imageService.DeleteFile(PhotoURL);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData").Value });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully").Value });
        }
        [Authorize]
        [HttpPost("UserAddress")]
        public async Task<IActionResult> UserAddress([FromBody] UsersAddressDTO dto)
        {
            if (!_authService.checkIfUserHavePermission(GetUserId(), 501, Core.Consts.ActionTypes.insert, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole").Value });
            }


            try
            {
                var UserAddress = new UserAddress
                {
                    UserId = dto.UserId,
                    GovernmentId = dto.GovernmentId,
                    CityId = dto.CityId,
                    Address = dto.Address,
                };

                await _unitOfWork.UsersAddress.AddAsync(UserAddress);


                _unitOfWork.Complete();

                return Ok(UserAddress);

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

        [Authorize]
        [HttpDelete("DeleteUserAddress")]
        public IActionResult DeleteUserAddress(int addressId, int userId)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), 501, Core.Consts.ActionTypes.delete, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole").Value });
                }

                var _UsersAddress = _unitOfWork.UsersAddress.Find(c => c.Id == addressId && c.UserId == userId);
                if (_UsersAddress == null)
                {
                    return NotFound(new { message = _localizer.GetString("notFoundRow").Value });
                }

                _UsersAddress.IsDeleted = true;
                _unitOfWork.UsersAddress.Update(_UsersAddress);
                _unitOfWork.Complete();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData").Value });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully").Value });
        }
    }
}

