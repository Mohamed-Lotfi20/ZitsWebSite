using companyZITS.Core;
using companyZITS.Core.ModelDto;
using companyZITS.Core.Models;
using companyZITS.Core.SearchModels;
using companyZITS.Services.IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;

namespace companyZITS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UProgramsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUnitOfWorkSystem _unitOfWorkSystem;
        private readonly IImageService _imageService;
        private readonly IStringLocalizer<UProgramsController> _localizer;

        public UProgramsController(IStringLocalizer<UProgramsController> localizer, IUnitOfWork unitOfWork, IImageService imageService, IUnitOfWorkSystem unitOfWorkSystem)
        {
            _localizer = localizer;
            _unitOfWork = unitOfWork;
            _imageService = imageService;
            _unitOfWorkSystem = unitOfWorkSystem;
        }

        [HttpGet]
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.OurProgramSM sm)
        {
            try
            {

                Expression<Func<OurProgramsView, bool>> criteria = c => (
                                                     (string.IsNullOrEmpty(filterParams.SearchValue)
                                                     || c.Name_Ar.Contains(filterParams.SearchValue) ||
                                                     c.Name_En.Contains(filterParams.SearchValue))
                                                     && (sm == null || sm.Id == null || c.Id == sm.Id));

                var _list = _unitOfWork.OurProgramsView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<OurProgramsView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

                return Ok(new { items = list, itemsCount = list.TotalCount, list.TotalPages });
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            };
        }

        [HttpGet("GetPhotosByBrogramId")]
        public async Task<IActionResult> GetPhotosByBrogramId(int ProgramId)
        {
            try
            {
                var lst = _unitOfWork.ProgramPhotosView.GetAll()
                            .Where(c => c.ProgramId == ProgramId)
                            .ToList();
                if (lst != null)
                {
                    return Ok(new { result = lst, totalCount = await _unitOfWork.ProgramPhotosView.CountAsync() });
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

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {

                var products = await _unitOfWork.OurProgramsView.FindAsync(c => c.Id == id);
                if (products != null)
                {
                    return Ok(new { result = products, rank = products.RowNo, totalCount = await _unitOfWork.OurProgramsView.CountAsync() });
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

        [HttpGet("GetFeaturesByBrogramId")]
        public async Task<IActionResult> GetFeaturesByBrogramId(int ProgramId)
        {
            try
            {
                var lst = _unitOfWork.ProgramFeaturesView.GetAll()
                            .Where(c => c.ProgramId == ProgramId)
                            .ToList();
                if (lst != null)
                {
                    return Ok(new { result = lst, totalCount = await _unitOfWork.ProgramFeaturesView.CountAsync() });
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

        [HttpGet("GetActivitiesByBrogramId")]
        public async Task<IActionResult> GetActivitiesByBrogramId(int ProgramId)
        {
            try
            {
                var lst = _unitOfWork.ProgramActivitiesView.GetAll()
                            .Where(c => c.ProgramId == ProgramId)
                            .ToList();
                if (lst != null)
                {
                    return Ok(new { result = lst, totalCount = await _unitOfWork.ProgramActivitiesView.CountAsync() });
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

        [HttpGet("GetTopPrograms")]
        public async Task<IActionResult> GetTopPrograms() 
        {
            var lst = _unitOfWork.OurProgramsView.GetAll().Where(p => p.IsInTop == true)
                .Take(6)
                .Select(p => new
                {
                    p.Id,
                    p.ProgramId,
                    p.RowNo,
                    p.Name_Ar,
                    p.Name_En,
                    p.Description1,
                    p.Description2,
                    p.PhotoURL,
                    p.PhotoTitle,
                    p.PhotoDiscription,
                    p.InsertedDate,
                    p.InsertedUserId,
                    p.InsertedUserName,
                    p.LastModifiedUserId,
                    p.LastModifiedUserName,
                    p.LastModifiedDate,
                    p.IsInTop,
                    NumberOfUsers = _unitOfWorkSystem.Customers.CountWhere(c => c.ProgramId == p.ProgramId),
                }).OrderBy(p=>p.NumberOfUsers).OrderByDescending(p => p.NumberOfUsers);
            return Ok(lst);
        }
    }
}
