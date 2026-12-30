using companyZITS.Api.Dtos;
using companyZITS.Core;
using companyZITS.Core.IRepositories;
using companyZITS.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace companyZITS.Api.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    public class UsersPermissionsController : ControllerBase
    {
        int MenuId = 11;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<UsersPermissionsController> _localizer;
        private readonly IAuthService _authService;

        public UsersPermissionsController(IUnitOfWork unitOfWork, IStringLocalizer<UsersPermissionsController> localizer, IAuthService authService)
        {
            _unitOfWork = unitOfWork;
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
        public IActionResult GetAll([FromQuery] int UserId)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var lst = _unitOfWork.UserPermsView.FindAll(x => x.UserId == UserId).ToList();
                UserPermsDTO result = new UserPermsDTO() {
                    UserId = UserId,
                    Perms = lst.Select(x => new MenuPermsDTO
                    {
                        Read = x.Read,
                        Delete = x.Delete,
                        Insert = x.Insert,
                        MenuId = x.MenuId,
                        Update = x.Update,
                    }).ToList()
            };
            return Ok(result);

        }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An error occurred while processing the request.",
                    details = ex.Message

                });

            }
        }
        [Authorize]
        [HttpPost("SetUserPermissionsCompany")]
        public async Task <IActionResult> SetUserPermissionsCompany([FromBody] UserPermsDTO dto)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var oldPerms = _unitOfWork.UserPerms.FindAll(x => x.UserId == dto.UserId).ToList();
                _unitOfWork.UserPerms.DeleteRange(oldPerms);
                _unitOfWork.Complete();

                var AllMenusId = _unitOfWork.Menus.GetAll().Select(x => x.Id).ToList();
                var RecivedMenusId = dto.Perms.Select(x => x.MenuId);

                foreach (var m in dto.Perms) {
                    var perm = new UserPerm()
                    {
                        MenuId = m.MenuId,
                        Update = m.Update,
                        Delete = m.Delete,
                        Insert = m.Insert,
                        UserId = dto.UserId
                    };
                    _unitOfWork.UserPerms.Add(perm);
                    _unitOfWork.Complete();
                }
                foreach   (var m in AllMenusId) {
                    if (RecivedMenusId.Contains(m))
                        continue;

                    var perm = new UserPerm()
                    {
                        MenuId =m,
                        Update = false,
                        Delete = false,
                        Insert = false,
                        UserId = dto.UserId,
                    };
                    _unitOfWork.UserPerms.Add(perm);
                    _unitOfWork.Complete();

                }
                return Ok(new { message = _localizer.GetString("added_successfully") });

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An error occurred while processing the request.",
                    details = ex.Message

                });

            }
        }
       
        [HttpGet("GetAllPermission")]
        public IActionResult GetAllPermissions()
        {
            try
            {
                var result = _unitOfWork.Menus
                    .GetAll()
                    .Select(r => new
                    {
                        id = r.Id,
                        caption = r.Caption,
                        FormName = r.FormName
                    })
                    .Distinct()
                    .ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An error occurred while processing the request.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("GetAllAdmin")]
        public async Task<IActionResult> GetAllAdmin()
        {
            try
            {
                var userLanguages = Request.Headers["Accept-Language"].ToString();

                var list = await _unitOfWork.Users.GetAllAsync(u => u.IsAdmin != true && u.UserTypeId == 2);

                return Ok(list.Select(c => new
                {
                    c.Id,
                    c.FullName
                }));
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}