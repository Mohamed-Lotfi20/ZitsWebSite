using companyZITS.Core.IRepositories;
using companyZITS.Core;
using companyZITS.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using companyZITS.Core.ModelDto;
using companyZITS.Core.Helpers;
using System.Linq.Expressions;
using companyZITS.Core.Models;
using companyZITS.EF.Helpers;
using companyZITS.Core.SearchModels;

namespace companyZITS.Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class LandSectionPhotosController : ControllerBase
    {
        int MenuId = 309;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageService _imageService;
        private readonly IAuthService _authService;
        private readonly IStringLocalizer<LandSectionPhotosController> _localizer;

        public LandSectionPhotosController(IStringLocalizer<LandSectionPhotosController> localizer, IUnitOfWork unitOfWork, IImageService imageService, IAuthService authService)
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
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.ArticleSM sm)
        {
            try
            {  
                // Define the filter criteria with correct logical grouping
                Expression<Func<LandSectionPhotoView, bool>> criteria = c => (
                    (string.IsNullOrEmpty(filterParams.SearchValue) ||
                     c.Title_Ar.Contains(filterParams.SearchValue) ||
                     c.Title_En.Contains(filterParams.SearchValue) ||
                     c.SubTitle_Ar.Contains(filterParams.SearchValue) ||
                     c.SubTitle_En.Contains(filterParams.SearchValue))
                    &&
                    (sm == null || sm.Id == null || c.Id == sm.Id)

                );

                var _list = _unitOfWork.LandSectionPhotoView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<LandSectionPhotoView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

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
                var Landsection = await _unitOfWork.LandSectionPhotoView.FindAsync(c => c.Id == id);
                if (Landsection != null)
                {
                    return Ok(new { result = Landsection, rank = Landsection.RowNo, totalCount = await _unitOfWork.LandSectionPhotoView.CountAsync() });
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
                var Landsection = _unitOfWork.LandSectionPhotoView
                    .GetAll()
                    .OrderBy(c => c.RowNo)
                    .FirstOrDefault();

                if (Landsection != null)
                {
                    return Ok(new { result = Landsection, rank = Landsection.RowNo, totalCount = await _unitOfWork.LandSectionPhotoView.CountAsync() });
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
                int userTypeId = GetUserTypeId();

               
                var Landsection = _unitOfWork.LandSectionPhotoView
                   .GetAll()
                   .Where(c => c.RowNo == rank + 1)
                   .FirstOrDefault();

                if (Landsection != null)
                    return Ok(new
                    {
                        result = Landsection,
                        rank = Landsection.RowNo,
                        totalCount = await _unitOfWork.LandSectionPhotoView.CountAsync()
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
                int userTypeId = GetUserTypeId();

             
                var Landsection = _unitOfWork.LandSectionPhotoView
                   .GetAll()
                   .Where(c => c.RowNo == rank - 1)
                   .FirstOrDefault();

                if (Landsection != null)
                    return Ok(new
                    {
                        result = Landsection,
                        rank = Landsection.RowNo,
                        totalCount = await _unitOfWork.LandSectionPhotoView.CountAsync()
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
                var Landsection = _unitOfWork.LandSectionPhotoView.GetAll()
                    .OrderByDescending(c => c.Id)
                    .FirstOrDefault();

                if (Landsection != null)
                    return Ok(new
                    {
                        result = Landsection,
                        rank = Landsection.RowNo,
                        totalCount = await _unitOfWork.LandSectionPhotoView.CountAsync()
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
                var last = _unitOfWork.LandSectionPhotos.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
                var lastView = _unitOfWork.LandSectionPhotoView.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();

                long id = 0;
                long rank = 0;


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
                    totalCount = await _unitOfWork.LandSectionPhotoView.CountAsync()
                });

            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Dtos.LandSectionPhotoDTO dto)
        {
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            try
            {
                int userTypeId = GetUserTypeId();
                int userId = GetUserId();

                var obj = new LandSectionPhoto()
                {
                    InsertedUserId = userId,
                    IsDeleted = false,
                    LastModifiedDate = DateTime.Now.GetLocalDateTime(),
                    LastModifiedUserId = null,
                    Title_Ar = dto.Title_Ar,
                    Title_En = dto.Title_En,
                    SubTitle_Ar = dto.SubTitle_Ar,
                    SubTitle_En = dto.SubTitle_En,

                };

                if (!string.IsNullOrWhiteSpace(dto?.Base64String) && _imageService.IsBase64(dto.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    obj.PhotoUrl = _imageService.Upload(imgName, dto.Base64String, "LandSectionPhotos");
                }

                var _Landsection = await _unitOfWork.LandSectionPhotos.AddAsync(obj);
                _unitOfWork.Complete();
                var _AddedLandsections = _unitOfWork.LandSectionPhotoView.Find(c => c.Id == obj.Id);


                return Ok(new
                {
                    result = _Landsection,
                    rank = _AddedLandsections.RowNo,
                    totalCount = await _unitOfWork.LandSectionPhotoView.CountAsync()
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
        public async Task<IActionResult> Put(int id, [FromBody] Dtos.LandSectionPhotoDTO dto)
        {
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            try
            {
                int userTypeId = GetUserTypeId();

              
                int userId = GetUserId();

                var obj = _unitOfWork.LandSectionPhotos.Find(c => c.Id == id && c.IsDeleted != true);
                if (obj == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });

                var PhotoURL = obj.PhotoUrl;
                obj.Title_Ar = dto.Title_Ar;
                obj.Title_En = dto.Title_En; 
                obj.SubTitle_Ar = dto.SubTitle_Ar;
                obj.SubTitle_En = dto.SubTitle_En;
                obj.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                obj.LastModifiedUserId = userId;

                _unitOfWork.LandSectionPhotos.Update(obj);
                _unitOfWork.Complete();

                return Ok(obj);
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
        public IActionResult UpdatePhoto(int id, [FromBody] Dtos.putLandSectionPhotoDTO dto)
        {
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            try
            {
                var obj = _unitOfWork.LandSectionPhotos.Find(c => c.Id == id && c.IsDeleted != true);
                if (obj == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });

                var PhotoURL = obj.PhotoUrl;
                obj.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                obj.LastModifiedUserId = GetUserId();

                if (_imageService.IsBase64(dto.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    obj.PhotoUrl = _imageService.Upload(imgName, dto.Base64String, "LandSectionPhotos");
                }
                else
                {
                    return BadRequest(new { message = _localizer.GetString("makeSureFromBaseString") });

                }

                _unitOfWork.LandSectionPhotos.Update(obj);
                _unitOfWork.Complete();

                if (PhotoURL != null)
                    _imageService.DeleteFile(PhotoURL);

                return Ok(obj);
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
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var _LandSectionPhotos = _unitOfWork.LandSectionPhotos.Find(c => c.Id == id && c.IsDeleted != true);
            if (_LandSectionPhotos == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {
                int userId = GetUserId();
                var PhotoURL = _LandSectionPhotos.PhotoUrl;
                _LandSectionPhotos.PhotoUrl = null;
                _LandSectionPhotos.LastModifiedUserId = userId;
                _LandSectionPhotos.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                _LandSectionPhotos.IsDeleted = true;
                _unitOfWork.LandSectionPhotos.Update(_LandSectionPhotos);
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
        [HttpDelete("DeletePhoto/{id}")]
        public IActionResult DeletePhoto(int id)
        {
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }


            var landSection = _unitOfWork.LandSectionPhotos.Find(c => c.Id == id && c.IsDeleted != true);
            if (landSection == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {
                int userId = GetUserId();

                var PhotoURL = landSection.PhotoUrl;
                landSection.PhotoUrl = null;
                landSection.LastModifiedUserId = userId;
                landSection.LastModifiedDate = DateTime.Now.GetLocalDateTime();

                _unitOfWork.LandSectionPhotos.Update(landSection);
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
