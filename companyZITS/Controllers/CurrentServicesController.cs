using companyZITS.Core;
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
    public class CurrentServicesController : ControllerBase
    {
        int MenuId = 4;
        #region Constructor
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageService _imageService;
        private readonly IAuthService _authService;
        private readonly IStringLocalizer<BrandsController> _localizer;

        public CurrentServicesController(IUnitOfWork unitOfWork, IImageService imageService, IAuthService authService, IStringLocalizer<BrandsController> localizer)
        {
            _unitOfWork = unitOfWork;
            _imageService = imageService;
            _authService = authService;
            _localizer = localizer;
        }
        #endregion

        #region Get User
        private int GetUserTypeId()
        {
            return int.Parse(User.FindFirst("userTypeId")?.Value ?? "0");
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirst("uid")?.Value ?? "0");
        }
        #endregion

        #region Get All
        [HttpGet]
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.CurrentServicesSM sm)
        {
            try
            {
                Expression<Func<CurrentServicesView, bool>> criteria = c => 
                (
                    (string.IsNullOrEmpty(filterParams.SearchValue) ||
                     c.Title_Ar.Contains(filterParams.SearchValue) ||
                     c.Title_En.Contains(filterParams.SearchValue) ||
                     c.SubTitle_Ar.Contains(filterParams.SearchValue) ||
                     c.SubTitle_En.Contains(filterParams.SearchValue))
                    &&
                    (sm == null || sm.Id == null || c.Id == sm.Id)
                );

                var _list = _unitOfWork.CurrentServicesView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<CurrentServicesView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

                return Ok(new { items = list, itemsCount = list.TotalCount, totalPages = list.TotalPages });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while processing the request.", details = ex.Message });
            }
        }
        #endregion

        #region Get By Id
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var CurrentService = await _unitOfWork.CurrentServicesView.FindAsync(c => c.Id == id);
                if (CurrentService != null)
                {
                    return Ok(new { result = CurrentService, rank = CurrentService.RowNo, totalCount = await _unitOfWork.CurrentServicesView.CountAsync() });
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
        #endregion

        #region Post
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Dtos.CurrentServicesDTO dto)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var user = _unitOfWork.Users.GetById(GetUserId());
                if (user == null)
                {
                    return BadRequest();
                }

                var CurrentService = new CurrentServices()
                {
                    Title_Ar = dto.Title_Ar,
                    Title_En = dto.Title_En,
                    SubTitle_Ar = dto.SubTitle_Ar,
                    SubTitle_En = dto.SubTitle_En,
                    IconUrl = dto.IconUrl,
                    Url = dto.Url,
                    IsDeleted = false
                };

                var Result = await _unitOfWork.currentServices.AddAsync(CurrentService);
                _unitOfWork.Complete();

                var AddedCurresntServices = _unitOfWork.CurrentServicesView.Find(c => c.Id == CurrentService.Id);

                return Ok(new
                {
                    result = AddedCurresntServices,
                    rank = AddedCurresntServices.RowNo,
                    totalCount = await _unitOfWork.CurrentServicesView.CountAsync()
                });

            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        #endregion

        #region Put
        [Authorize]
        [HttpPut]
        public async Task<IActionResult> Put(int id, [FromBody] Dtos.CurrentServicesDTO dto)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var user = _unitOfWork.Users.GetById(GetUserId());
                if (user == null)
                {
                    return BadRequest();
                }


                var obj = _unitOfWork.currentServices.Find(c => c.Id == id && c.IsDeleted != true);
                if (obj == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });

                obj.Title_Ar = dto.Title_Ar;
                obj.Title_En = dto.Title_En;
                obj.SubTitle_Ar = dto.SubTitle_Ar;
                obj.SubTitle_En = dto.SubTitle_En;
                obj.IconUrl = dto.IconUrl;
                obj.Url = dto.Url;
                obj.IsDeleted = false;
                var _currentService = _unitOfWork.currentServices.Update(obj);
                _unitOfWork.Complete();

                var AddedcurrentService = _unitOfWork.CurrentServicesView.Find(c => c.Id == id);
                {
                    return Ok(new
                    {
                        result = AddedcurrentService,
                        rank = AddedcurrentService.RowNo,
                        totalCount = await _unitOfWork.CurrentServicesView.CountAsync()
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        #endregion

        #region Delete
        [Authorize]
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }


                var _currentService = _unitOfWork.currentServices.Find(c => c.Id == id && c.IsDeleted != true);
                if (_currentService == null)
                {
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });
                }

                _currentService.IsDeleted = true;

                _unitOfWork.currentServices.Update(_currentService);
                _unitOfWork.Complete();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData") });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully") });
        }
        #endregion
    }
}