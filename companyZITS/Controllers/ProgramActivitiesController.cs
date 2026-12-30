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
    public class ProgramActivitiesController : ControllerBase
    {
        int MenuId = 7;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthService _authService;
        private readonly IImageService _imageService;
        private readonly IStringLocalizer<ProgramActivitiesController> _localizer;

        public ProgramActivitiesController(IStringLocalizer<ProgramActivitiesController> localizer, IUnitOfWork unitOfWork, IImageService imageService, IAuthService authService)
        {
            _localizer = localizer;
            _unitOfWork = unitOfWork;
            _imageService = imageService;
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
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.ProgramActivitySM sm)
        {
            try
            {
                // Define the filter criteria with correct logical grouping
                Expression<Func<ProgramActivitiesView, bool>> criteria = c => (
                    (string.IsNullOrEmpty(filterParams.SearchValue) ||
                     c.Name_Ar.Contains(filterParams.SearchValue) ||
                     c.Name_En.Contains(filterParams.SearchValue) ||
                     c.ProgramActivity_Ar.Contains(filterParams.SearchValue) ||
                     c.ProgramActivity_En.Contains(filterParams.SearchValue))
                    &&
                    (sm == null || sm.Id == null || c.Id == sm.Id) &&
                    (sm == null || sm. ProgramId == null || c.ProgramId == sm.ProgramId)            
                );


                var _list = _unitOfWork.ProgramActivitiesView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<ProgramActivitiesView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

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
                var comp = await _unitOfWork.ProgramActivitiesView.FindAsync(c => c.Id == id );
                if (comp != null)
                {
                    return Ok(new { result = comp, rank = comp.RowNo, totalCount = await _unitOfWork.ProgramActivitiesView.CountAsync() });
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


        [HttpGet("First")]
        public async Task<IActionResult> First()
        {
            try
            {
                var ProgramActivities = _unitOfWork.ProgramActivitiesView
                    .GetAll()
                    .OrderBy(c => c.RowNo)
                    .FirstOrDefault();

                if (ProgramActivities != null)
                {
                    return Ok(new { result = ProgramActivities, rank = ProgramActivities.RowNo, totalCount = await _unitOfWork.ProgramActivitiesView.CountAsync() });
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

        [HttpGet("Next/{rank}")]
        public async Task<IActionResult> Next(int rank)
        {
            try
            {
                var ProgramActivities = _unitOfWork.ProgramActivitiesView
                   .GetAll()
                   .Where(c => c.RowNo == rank + 1)
                   .FirstOrDefault();

                if (ProgramActivities != null)
                    return Ok(new
                    {
                        result = ProgramActivities,
                        rank = ProgramActivities.RowNo,
                        totalCount = await _unitOfWork.ProgramActivitiesView.CountAsync()
                    });

                return NotFound();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("Previous/{rank}")]
        public async Task<IActionResult> Previous(int rank)
        {
            try
            {
                var ProgramActivities = _unitOfWork.ProgramActivitiesView
                   .GetAll()
                   .Where(c => c.RowNo == rank - 1)
                   .FirstOrDefault();

                if (ProgramActivities != null)
                    return Ok(new
                    {
                        result = ProgramActivities,
                        rank = ProgramActivities.RowNo,
                        totalCount = await _unitOfWork.ProgramActivitiesView.CountAsync()
                    });
                return NotFound();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("Last")]
        public async Task<IActionResult> Last()
        {
            try
            {
                var ProgramActivities = _unitOfWork.ProgramActivitiesView.GetAll()
                    .OrderByDescending(c => c.Id)
                    .FirstOrDefault();

                if (ProgramActivities != null)
                    return Ok(new
                    {
                        result = ProgramActivities,
                        rank = ProgramActivities.RowNo,
                        totalCount = await _unitOfWork.ProgramActivitiesView.CountAsync()
                    });
                return NotFound();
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

                var last = _unitOfWork.ProgramActivities.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
                var lastView = _unitOfWork.ProgramActivitiesView.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();

                long rank = 0;
                long id = 0;
                if (last != null)
                {
                    id = last.Id;
                    rank = lastView.RowNo ?? 0;
                }
                return Ok(new
                {
                    id = id + 1,
                    rank = rank + 1,
                    totalCount = await _unitOfWork.ProgramActivitiesView.CountAsync()
                });

            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromQuery] int ProgramId, [FromBody] Dtos.ProgramActivitiesDTO dto)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var obj = new ProgramActivitie()
                {
                    InsertedDate = DateTime.UtcNow.GetLocalDateTime(),
                    InsertedUserId = GetUserId(),
                    IsDeleted = false,
                    LastModifiedDate = null,
                    LastModifiedUserId = null,
                    ProgramId = ProgramId,
                    Name_Ar = dto.Name_Ar,
                    Name_En = dto.Name_En,
                    PhotoTitle = dto.Photo?.PhotoTitle,
                    PhotoDiscription = dto.Photo?.PhotoDiscription
                };

                if (_imageService.IsBase64(dto.Photo?.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    obj.PhotoURL = _imageService.Upload(imgName, dto.Photo?.Base64String, "ProgramActivities");
                }

                var _ProgramActivities = await _unitOfWork.ProgramActivities.AddAsync(obj);
                _unitOfWork.Complete();

                var AddedProgramActivitie = _unitOfWork.ProgramActivitiesView.Find(c => c.Id == obj.Id);
                {
                    return Ok(new
                    {
                        result = obj,
                        rank = AddedProgramActivitie.RowNo,
                        totalCount = await _unitOfWork.ProgramActivitiesView.CountAsync()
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
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Dtos.ProgramActivitiesDTO dto)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var _Programs = _unitOfWork.ProgramActivities.GetById(id);
                if (_Programs == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });

                _Programs.Name_Ar = dto.Name_Ar;
                _Programs.Name_Ar = dto.Name_En;
                _Programs.LastModifiedUserId = GetUserId();
                _Programs.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();
                var _Program = _unitOfWork.ProgramActivities.Update(_Programs);

                _unitOfWork.Complete();

                var AddedProgram = _unitOfWork.ProgramActivitiesView.Find(c => c.Id == _Programs.Id);

                return Ok(new
                {
                    result = _Program,
                    rank = AddedProgram.RowNo,
                    totalCount = await _unitOfWork.ProgramActivitiesView.CountAsync()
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
        [HttpPut("UpdatePhoto/{id}")]
        public IActionResult UpdatePhoto(int id, [FromBody] Dtos.PhotoDTO dto)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var _ProgramActivities = _unitOfWork.ProgramActivities.GetById(id);
                if (_ProgramActivities == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });
               
                var PhotoURL = _ProgramActivities.PhotoURL;
                _ProgramActivities.PhotoTitle = dto.PhotoTitle;
                _ProgramActivities.PhotoDiscription = dto.PhotoDiscription;
                _ProgramActivities.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();
                _ProgramActivities.LastModifiedUserId = GetUserId();

                var ProgramActivities = _unitOfWork.ProgramActivities.Update(_ProgramActivities);

                if (_imageService.IsBase64(dto.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    _ProgramActivities.PhotoURL = _imageService.Upload(imgName, dto.Base64String, "ProgramActivities");
                }
                else
                {
                    return BadRequest(new { message = _localizer.GetString("makeSureFromBaseString") });

                }

                _unitOfWork.ProgramActivities.Update(_ProgramActivities);
                _unitOfWork.Complete();

                if (PhotoURL != null)
                    _imageService.DeleteFile(PhotoURL);

                return Ok(_ProgramActivities);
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
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var _ProgramActivities = _unitOfWork.ProgramActivities.Find(c => c.Id == id);
            if (_ProgramActivities == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {

                var PhotoURL = _ProgramActivities.PhotoURL;
                _ProgramActivities.PhotoURL = null;
                _ProgramActivities.LastModifiedUserId = GetUserId();
                _ProgramActivities.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();
              
                _unitOfWork.ProgramActivities.Update(_ProgramActivities);
                _unitOfWork.Complete();

                if (PhotoURL != null)
                    _imageService.DeleteFile(PhotoURL);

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
            int userTypeId = GetUserTypeId();

            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }
            var _ProgramActivitie = _unitOfWork.ProgramActivities.Find(c => c.Id == id);
            if (_ProgramActivitie == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {
                int userId = GetUserId();

                var PhotoURL = _ProgramActivitie.PhotoURL;
                _ProgramActivitie.LastModifiedUserId = userId;
                _ProgramActivitie.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();
                _ProgramActivitie.IsDeleted = true;

                _unitOfWork.ProgramActivities.Update(_ProgramActivitie);
                _unitOfWork.Complete();
                
                if (PhotoURL != null)
                    _imageService.DeleteFile(PhotoURL);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData") });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully") });
        }


    }
}
