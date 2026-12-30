using companyZITS.Core.ModelDto;
using companyZITS.Core.Helpers;
using companyZITS.Core.Models;
using companyZITS.Core;
using companyZITS.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;
using companyZITS.Core.IRepositories;
using companyZITS.EF.Helpers;
using companyZITS.Core.SearchModels;

namespace companyZITS.Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ProgramPhotosController : ControllerBase
    {
        int MenuId = 7;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthService _authService;
        private readonly IImageService _imageService;
        private readonly IStringLocalizer<ProgramPhotosController> _localizer;

        public ProgramPhotosController(IStringLocalizer<ProgramPhotosController> localizer, IUnitOfWork unitOfWork, IImageService imageService, IAuthService authService)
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
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.ProgramPhotoSM sm)
        {
            try
            {
                int userTypeId = GetUserTypeId();

                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                // Define the filter criteria with correct logical grouping
                Expression<Func<ProgramPhotosView, bool>> criteria = c => (
                    (string.IsNullOrEmpty(filterParams.SearchValue) ||
                     c.Name_Ar.Contains(filterParams.SearchValue) ||
                     c.Name_En.Contains(filterParams.SearchValue) )
                    &&
                    (sm == null || sm.Id == null || c.Id == sm.Id) &&
                    (sm == null || sm.ProgramId == null || c.ProgramId == sm.ProgramId)
                    
                );

                var _list = _unitOfWork.ProgramPhotosView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<ProgramPhotosView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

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

                var ProgramPhoto = await _unitOfWork.ProgramPhotosView.FindAsync(c => c.Id == id);
                if (ProgramPhoto != null)
                {
                    return Ok(new { result = ProgramPhoto, rank = ProgramPhoto.RowNo, totalCount = await _unitOfWork.ProgramPhotosView.CountAsync() });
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

                var ProgramPhotos = _unitOfWork.ProgramPhotosView
                    .GetAll()
                    .OrderBy(c => c.RowNo)
                    .FirstOrDefault();

                if (ProgramPhotos != null)
                {
                    return Ok(new { result = ProgramPhotos, rank = ProgramPhotos.RowNo, totalCount = await _unitOfWork.ProgramPhotosView.CountAsync() });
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

                var ProgramPhotos = _unitOfWork.ProgramPhotosView
                   .GetAll()
                   .Where(c => c.RowNo == rank + 1)
                   .FirstOrDefault();

                if (ProgramPhotos != null)
                    return Ok(new
                    {
                        result = ProgramPhotos,
                        rank = ProgramPhotos.RowNo,
                        totalCount = await _unitOfWork.ProgramPhotosView.CountAsync()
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

                var ProgramPhotos = _unitOfWork.ProgramPhotosView
                   .GetAll()
                   .Where(c => c.RowNo == rank - 1)
                   .FirstOrDefault();

                if (ProgramPhotos != null)
                    return Ok(new
                    {
                        result = ProgramPhotos,
                        rank = ProgramPhotos.RowNo,
                        totalCount = await _unitOfWork.ProgramPhotosView.CountAsync()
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

                var ProgramPhotos = _unitOfWork.ProgramPhotosView.GetAll()
                    .OrderByDescending(c => c.Id)
                    .FirstOrDefault();

                if (ProgramPhotos != null)
                    return Ok(new
                    {
                        result = ProgramPhotos,
                        rank = ProgramPhotos.RowNo,
                        totalCount = await _unitOfWork.ProgramPhotosView.CountAsync()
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
                var last = _unitOfWork.ProgramPhotos.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
                var lastView = _unitOfWork.ProgramPhotosView.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();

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
                    totalCount = await _unitOfWork.ProgramPhotosView.CountAsync()
                });

            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromQuery] int ProgramId, [FromBody] Dtos.PhotoDTO dto)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                int userId = GetUserId();
                var obj = new ProgramPhoto()
                {
                    ProgramId = ProgramId,
                    InsertedDate = DateTime.UtcNow.GetLocalDateTime(),
                    InsertedUserId = userId,
                    IsDeleted = false,
                    LastModifiedDate = null,
                    LastModifiedUserId = null,
                    PhotoTitle = dto.PhotoTitle,
                    PhotoDiscription = dto.PhotoDiscription
                };

                if (_imageService.IsBase64(dto.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    obj.PhotoURL = _imageService.Upload(imgName, dto.Base64String, "ProgramPhotos");
                }
                else
                {
                    return BadRequest(new { message = _localizer.GetString("makeSureFromBaseString") });

                }

                var _ProgramPhoto = await _unitOfWork.ProgramPhotos.AddAsync(obj);
                _unitOfWork.Complete();


                var AddedProgramPhotos = _unitOfWork.ProgramPhotosView.Find(c => c.Id == obj.Id);
                {
                    return Ok(new
                    {
                        result = obj,
                        rank = AddedProgramPhotos.RowNo,
                        totalCount =await _unitOfWork.ProgramPhotosView.CountAsync()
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
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var _ProgramPhoto = _unitOfWork.ProgramPhotos.Find(c => c.Id == id && c.IsDeleted != true);
            if (_ProgramPhoto == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {
                int userId = GetUserId();

                var PhotoURL = _ProgramPhoto.PhotoURL;
                _ProgramPhoto.PhotoURL = null;
                _ProgramPhoto.LastModifiedUserId = userId;
                _ProgramPhoto.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();
                _ProgramPhoto.IsDeleted = true;
               
                _unitOfWork.ProgramPhotos.Update(_ProgramPhoto);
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
