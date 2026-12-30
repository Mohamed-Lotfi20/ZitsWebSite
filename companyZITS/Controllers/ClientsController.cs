using companyZITS.Api.Dtos;
using companyZITS.Core;
using companyZITS.Core.Helpers;
using companyZITS.Core.IRepositories;
using companyZITS.Core.ModelDto;
using companyZITS.Core.Models;
using companyZITS.Core.SearchModels;
using companyZITS.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;

namespace companyZITS.Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        int MenuId = 3;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageService _imageService;
        private readonly IAuthService _authService;
        private readonly IStringLocalizer<ClientsController> _localizer;
        public ClientsController( IStringLocalizer<ClientsController> localizer, IUnitOfWork unitOfWork, IImageService imageService, IAuthService authService)
        {
            _unitOfWork = unitOfWork;
            _imageService = imageService;
            _localizer = localizer;
            _authService = authService;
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
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.ClientSM sm)
        {
            try
            {

                Expression<Func<ClientsView, bool>> criteria = c => (
                    (string.IsNullOrEmpty(filterParams.SearchValue) ||
                     c.ActivityName.Contains(filterParams.SearchValue) ||
                     c.CompanyName.Contains(filterParams.SearchValue) ||
                     c.Name.Contains(filterParams.SearchValue))

                    &&
                    (sm == null || sm.Id == null || c.Id == sm.Id)

                    &&
                    (sm == null || sm.UserId == null || c.InsertedUserId == sm.UserId)
                );

                var _list = _unitOfWork.ClientsView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<ClientsView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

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
                //if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                //{
                //    return BadRequest(new { message = _localizer.GetString("checkRole") });
                //}

                var client = await _unitOfWork.ClientsView.FindAsync(c => c.Id == id);

                if (client != null)
                {
                    return Ok(new { result = client, rank = client.RowNo, totalCount = await _unitOfWork.ClientsView.CountAsync() });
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
     
        [HttpGet("PreparedForInsert")]
        public async Task<IActionResult> PreparedForInsert()
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var last = _unitOfWork.Clients.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
                var lastView = _unitOfWork.ClientsView.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();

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
                    totalCount = await _unitOfWork.ClientsView.CountAsync()
                });

            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ClientDTO dto)
        {

            if (dto == null)
            {
                return BadRequest(new { message = "Invalid data." });
            }
            int userId = GetUserId();

            try
            {
                var client = new Client
                {
                    Name=dto.Name,
                    CompanyName=dto.CompanyName,
                    ActivityName=dto.ActivityName, 
                    Phone=dto.Phone,
                    JobTitle_Ar=dto.JobTitle_Ar,
                    JobTitle_En = dto.JobTitle_En,
                    InsertDate = DateTime.Now.GetLocalDateTime(),
                    InsertedUserId = userId,
                    IsDeleted = false,
                    LastModifiedDate = null,
                    LastModifiedUserId = null,
                    PhotoTitle = dto.Photo.PhotoTitle,
                    PhotoDiscription = dto.Photo.PhotoDiscription
                };

                if (_imageService.IsBase64(dto.Photo.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    client.PhotoURL = _imageService.Upload(imgName, dto.Photo.Base64String, "ClientsPhoto");
                }

                await _unitOfWork.Clients.AddAsync(client);
                _unitOfWork.Complete();

                var AddedClient = _unitOfWork.ClientsView.Find(c => c.Id == client.Id);

                return Ok(new
                {
                    result = client,
                    rank = AddedClient.RowNo,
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
        public async Task<IActionResult> Put(int id, [FromBody] Dtos.ClientPutDTO dto)
        {

            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                int userId = GetUserId();

                var Client = _unitOfWork.Clients.Find(c => c.Id == id && c.IsDeleted != true);
                if (Client == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });


                Client.Name = dto.Name;
                Client.CompanyName = dto.CompanyName;
                Client.ActivityName = dto.ActivityName;
                Client.JobTitle_Ar = dto.JobTitle_Ar; 
                Client.JobTitle_En = dto.JobTitle_En;
                Client.Phone = dto.Phone;
                Client.LastModifiedUserId = userId;
                Client.LastModifiedDate = DateTime.Now.GetLocalDateTime();

                _unitOfWork.Clients.Update(Client);
                _unitOfWork.Complete();

                var AddedClientt = _unitOfWork.ClientsView.Find(c => c.Id == Client.Id);
                {
                    return Ok(new
                    {
                        result = Client,
                        rank = AddedClientt.RowNo,
                        totalCount = await _unitOfWork.ClientsView.CountAsync()
                    });
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException.ToString().Contains("Cannot insert duplicate key in object"))
                    return BadRequest(new { message = _localizer.GetString("alreadyExists") });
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
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                int userId = GetUserId();

                var Client = _unitOfWork.Clients.Find(c => c.Id == id && c.IsDeleted != true);
                if (Client == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });

                Client.PhotoTitle = dto.PhotoTitle;
                Client.PhotoDiscription = dto.PhotoDiscription;
                Client.LastModifiedUserId = userId;
                Client.LastModifiedDate = DateTime.Now.GetLocalDateTime();

                _unitOfWork.Clients.Update(Client);
                _imageService.DeleteFile(Client.PhotoURL);

                if (_imageService.IsBase64(dto.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    Client.PhotoURL = _imageService.Upload(imgName, dto.Base64String, "ClientsPhoto");
                }
                else
                {
                    return BadRequest(new { message = _localizer.GetString("makeSureFromBaseString") });

                }

                _unitOfWork.Clients.Update(Client);
                _unitOfWork.Complete();
                return Ok(Client);
            }
            catch (Exception ex)
            {
                if (ex.InnerException.ToString().Contains("Cannot insert duplicate key in object"))
                    return BadRequest(new { message = _localizer.GetString("alreadyExists") });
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
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var _Client = _unitOfWork.Clients.Find(c => c.Id == id && c.IsDeleted != true);
            if (_Client == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {

                var PhotoURL = _Client.PhotoURL;
                _Client.PhotoURL = null;
                _Client.LastModifiedUserId = userId;
                _Client.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                _unitOfWork.Clients.Update(_Client);
                _unitOfWork.Complete();
                _imageService.DeleteFile(PhotoURL);
                _unitOfWork.Complete();



            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData") });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully") });
        }
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            int userId = GetUserId();

            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var _Client = _unitOfWork.Clients.Find(c => c.Id == id && c.IsDeleted != true);
            if (_Client == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {

                var PhotoURL = _Client.PhotoURL;
                _Client.PhotoURL = null;
                _Client.LastModifiedUserId = userId;
                _Client.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                _Client.IsDeleted = true;
                _unitOfWork.Clients.Update(_Client);
                _unitOfWork.Complete();
                _imageService.DeleteFile(PhotoURL);
                _unitOfWork.Complete();

            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData") });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully") });
        }

    }
}
