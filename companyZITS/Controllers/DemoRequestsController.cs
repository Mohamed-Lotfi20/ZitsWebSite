using companyZITS.Core.Helpers;
using companyZITS.Core;
using companyZITS.Core.IRepositories;
using companyZITS.Core.Models;
using companyZITS.Services.IServices;
using companyZITS.Services.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;
using System.Numerics;
using companyZITS.Core.ModelDto;
using companyZITS.Core.Helpers;
using companyZITS.Core.SearchModels;

namespace companyZITS.Api.Controllers
{
  
    [Route("api/[controller]")]
    [ApiController]
    public class DemoRequestsController : ControllerBase
    {
        int MenuId = 18;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthService _authService;
        private readonly IStringLocalizer<DemoRequestsController> _localizer;
        public DemoRequestsController(IStringLocalizer<DemoRequestsController> localizer, IUnitOfWork unitOfWork, IAuthService authService)
        {
            _localizer = localizer;
            _unitOfWork = unitOfWork;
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
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.DemoRequestSM sm)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }
                Expression<Func<DemoRequestsView, bool>> criteria = c => (
                                                     (string.IsNullOrEmpty(filterParams.SearchValue)
                                                     || c.Name.Contains(filterParams.SearchValue) ||
                                                     c.Email.Contains(filterParams.SearchValue) ||
                                                     c.Phone.Contains(filterParams.SearchValue) ||
                                                     c.CompanyName.Contains(filterParams.SearchValue))
                                                     && (sm == null || sm.Id == null || c.Id == sm.Id)
                                                   );


                var _list = _unitOfWork.DemoRequestsView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<DemoRequestsView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

                return Ok(new { items = list, itemsCount = list.TotalCount, list.TotalPages });
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            };
        }
      
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var Demo = await _unitOfWork.DemoRequestsView.FindAsync(c => c.Id == id);
                if (Demo != null)
                {
                    return Ok(new { result = Demo, rank = Demo.RowNo, totalCount = await _unitOfWork.DemoRequestsView.CountAsync() });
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
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Dtos.DemoRequestDTO dto)
        {
            try
            {
                var obj = new DemoRequest()
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    ActivityType = dto.ActivityType,
                    CompanyName = dto.CompanyName,
                    ProgramId = dto.ProgramId,
                    IsDone = false
                };


                var DemoRequest = await _unitOfWork.DemoRequests.AddAsync(obj);
                _unitOfWork.Complete();

                var AddedDemoRequest = _unitOfWork.DemoRequestsView.Find(c => c.Id == obj.Id);


                return Ok(new
                {
                    result = obj,
                    rank = AddedDemoRequest.RowNo,
                    totalCount = await _unitOfWork.DemoRequestsView.CountAsync()
                });

            }

            catch (Exception ex)
            {
                if (ex.InnerException.ToString().Contains("Cannot insert duplicate key in object"))
                    return BadRequest(new { message = _localizer.GetString("alreadyExists") });
                return BadRequest(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Dtos.DemoRequestPutDTO dto)
        {

            try
            {
                int userTypeId = GetUserTypeId();
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, userTypeId))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var DemoRequest = _unitOfWork.DemoRequests.Find(c => c.Id == id);
                if (DemoRequest == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });

                DemoRequest.IsDone = dto.IsDone;
                DemoRequest.ProgramId = dto.ProgramId;

                var _DemoRequest = _unitOfWork.DemoRequests.Update(DemoRequest);
                _unitOfWork.Complete();

                var AddedDemoRequest = _unitOfWork.DemoRequestsView.Find(c => c.Id == id);
                var TotalCount = await _unitOfWork.DemoRequestsView.CountAsync();

                {
                    return Ok(new
                    {
                        result = _DemoRequest,
                        rank = AddedDemoRequest.RowNo,
                        totalCount = TotalCount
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
        [HttpPut("AcceptDemo")]
        public async Task<IActionResult> AcceptDemo(int id)
        {

            try
            {
                int userTypeId = GetUserTypeId();
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, userTypeId))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var DemoRequest = _unitOfWork.DemoRequests.Find(c => c.Id == id);
                if (DemoRequest == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });

                DemoRequest.IsDone = true;

                var _DemoRequest = _unitOfWork.DemoRequests.Update(DemoRequest);
                _unitOfWork.Complete();

                {
                    return Ok(new
                    {
                        result = true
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
    }
}
