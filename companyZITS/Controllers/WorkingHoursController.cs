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
    public class WorkingHoursController : ControllerBase
    {
        int MenuId = 12;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageService _imageService;
        private readonly IAuthService _authService;
        private readonly IStringLocalizer<WorkingHoursController> _localizer;

        public WorkingHoursController(IStringLocalizer<WorkingHoursController> localizer, IUnitOfWork unitOfWork, IImageService imageService, IAuthService authService)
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
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.WorkingHourSM sm)
        {
            try
            {

                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                Expression<Func<WorkingHoursView, bool>> criteria = c => (
                    (string.IsNullOrEmpty(filterParams.SearchValue) ||
                     c.Day_Ar.Contains(filterParams.SearchValue) ||
                     c.Day_En.Contains(filterParams.SearchValue) ||
                     c.PhotoTitle.Contains(filterParams.SearchValue))

                    &&
                    (sm == null || sm.Id == null || c.Id == sm.Id)
                );

                var _list = _unitOfWork.WorkingHoursView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<WorkingHoursView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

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
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var client = await _unitOfWork.WorkingHoursView.FindAsync(c => c.Id == id);

                if (client != null)
                {
                    return Ok(new { result = client, rank = client.RowNo, totalCount = await _unitOfWork.WorkingHoursView.CountAsync() });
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

                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var WorkingHour = _unitOfWork.WorkingHoursView
                    .GetAll()
                    .OrderBy(c => c.RowNo)
                    .FirstOrDefault();

                if (WorkingHour != null)
                {
                    return Ok(new { result = WorkingHour, rank = WorkingHour.RowNo, totalCount = await _unitOfWork.WorkingHoursView.CountAsync() });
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

                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var WorkingHour = _unitOfWork.WorkingHoursView
                   .GetAll()
                   .Where(c => c.RowNo == rank + 1)
                   .FirstOrDefault();

                if (WorkingHour != null)
                    return Ok(new
                    {
                        result = WorkingHour,
                        rank = WorkingHour.RowNo,
                        totalCount = await _unitOfWork.WorkingHoursView.CountAsync()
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
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var WorkingHour = _unitOfWork.WorkingHoursView
                   .GetAll()
                   .Where(c => c.RowNo == rank - 1)
                   .FirstOrDefault();

                if (WorkingHour != null)
                    return Ok(new
                    {
                        result = WorkingHour,
                        rank = WorkingHour.RowNo,
                        totalCount = await _unitOfWork.WorkingHoursView.CountAsync()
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
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var WorkingHour = _unitOfWork.WorkingHoursView.GetAll()
                    .OrderByDescending(c => c.Id)
                    .FirstOrDefault();

                if (WorkingHour != null)
                    return Ok(new
                    {
                        result = WorkingHour,
                        rank = WorkingHour.RowNo,
                        totalCount = await _unitOfWork.WorkingHoursView.CountAsync()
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

                var last = _unitOfWork.WorkingHours.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
                var lastView = _unitOfWork.WorkingHoursView.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();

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
                    totalCount = await _unitOfWork.WorkingHoursView.CountAsync()
                });

            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] WorkingHourDTO dto)
        {
            if (dto == null)
            {
                return BadRequest(new { message = "Invalid data." });
            }

            int userId = GetUserId();

            if (!_authService.checkIfUserHavePermission(userId, MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            try
            {
                var WorkingHour = new WorkingHour
                {
                    Day_Ar = dto.Day_Ar,
                    Day_En = dto.Day_En,
                    FromHour = dto.FromHour,
                    ToHour = dto.ToHour,
                    InsertedDate = DateTime.Now.GetLocalDateTime(),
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
                    WorkingHour.PhotoURL = _imageService.Upload(imgName, dto.Photo.Base64String, "WorkingHoursPhoto");
                }

                await _unitOfWork.WorkingHours.AddAsync(WorkingHour);
                _unitOfWork.Complete();

                var AddedClient = _unitOfWork.WorkingHoursView.Find(c => c.Id == WorkingHour.Id);

                return Ok(new
                {
                    result = WorkingHour,
                    rank = AddedClient.RowNo,
                    totalCount = await _unitOfWork.WorkingHoursView.CountAsync()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Dtos.WorkingHourPutDTO dto)
        {

            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                int userId = GetUserId();

                var WorkingHour = _unitOfWork.WorkingHours.Find(c => c.Id == id && c.IsDeleted != true);
                if (WorkingHour == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });


                WorkingHour.Day_Ar = dto.Day_Ar;
                WorkingHour.Day_En = dto.Day_En;
                WorkingHour.FromHour = dto.FromHour;
                WorkingHour.ToHour = dto.ToHour;
                WorkingHour.LastModifiedUserId = userId;
                WorkingHour.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();

                _unitOfWork.WorkingHours.Update(WorkingHour);
                _unitOfWork.Complete();

                var AddedClientt = _unitOfWork.WorkingHoursView.Find(c => c.Id == WorkingHour.Id);
                {
                    return Ok(new
                    {
                        result = WorkingHour,
                        rank = AddedClientt.RowNo,
                        totalCount = await _unitOfWork.WorkingHoursView.CountAsync()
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

                var WorkingHour = _unitOfWork.WorkingHours.Find(c => c.Id == id && c.IsDeleted != true);
                if (WorkingHour == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });

                WorkingHour.PhotoTitle = dto.PhotoTitle;
                WorkingHour.PhotoDiscription = dto.PhotoDiscription;
                WorkingHour.LastModifiedUserId = userId;
                WorkingHour.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();

                _unitOfWork.WorkingHours.Update(WorkingHour);
                _imageService.DeleteFile(WorkingHour.PhotoURL);

                if (_imageService.IsBase64(dto.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    WorkingHour.PhotoURL = _imageService.Upload(imgName, dto.Base64String, "WorkingHoursPhoto");
                }
                else
                {
                    return BadRequest(new { message = _localizer.GetString("makeSureFromBaseString") });

                }

                _unitOfWork.WorkingHours.Update(WorkingHour);
                _unitOfWork.Complete();
                return Ok(WorkingHour);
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

            if (!_authService.checkIfUserHavePermission(userId, MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var WorkingHour = _unitOfWork.WorkingHours.Find(c => c.Id == id && c.IsDeleted != true);
            if (WorkingHour == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {

                var PhotoURL = WorkingHour.PhotoURL;
                WorkingHour.PhotoURL = null;
                WorkingHour.LastModifiedUserId = userId;
                WorkingHour.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();
              
                _unitOfWork.WorkingHours.Update(WorkingHour);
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
            int userId = GetUserId();

            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var WorkingHour = _unitOfWork.WorkingHours.Find(c => c.Id == id && c.IsDeleted != true);
            if (WorkingHour == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {

                var PhotoURL = WorkingHour.PhotoURL;
                WorkingHour.PhotoURL = null;
                WorkingHour.LastModifiedUserId = userId;
                WorkingHour.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();
                WorkingHour.IsDeleted = true;
                _unitOfWork.WorkingHours.Update(WorkingHour);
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
