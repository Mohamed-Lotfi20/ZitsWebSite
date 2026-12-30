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
    public class ProgramFeaturesController : ControllerBase
    {
        int MenuId = 7;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthService _authService;
        private readonly IImageService _imageService;
        private readonly IStringLocalizer<ProgramFeaturesController> _localizer;

        public ProgramFeaturesController(IStringLocalizer<ProgramFeaturesController> localizer, IUnitOfWork unitOfWork, IImageService imageService, IAuthService authService)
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
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.ProgramFeatureSM sm)
        {
            try
            {
                Expression<Func<ProgramFeaturesView, bool>> criteria = c => (
                    (string.IsNullOrEmpty(filterParams.SearchValue) ||
                     c.Name_Ar.Contains(filterParams.SearchValue) ||
                     c.Name_En.Contains(filterParams.SearchValue) ||
                     c.ProgramFeature_Ar.Contains(filterParams.SearchValue) ||
                     c.ProgramFeature_En.Contains(filterParams.SearchValue))
                    &&
                    (sm == null || sm.Id == null || c.Id == sm.Id) &&
                    (sm == null || sm.ProgramId == null || c.ProgramId == sm.ProgramId));

                var _list = _unitOfWork.ProgramFeaturesView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<ProgramFeaturesView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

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
                var ProgramFeature = await _unitOfWork.ProgramFeaturesView.FindAsync(c => c.Id == id );
                if (ProgramFeature != null)
                {
                    return Ok(new { result = ProgramFeature, rank = ProgramFeature.RowNo, totalCount = await _unitOfWork.ProgramFeaturesView.CountAsync() });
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
                var programFeatures = _unitOfWork.ProgramFeaturesView
                    .GetAll()
                    .OrderBy(c => c.RowNo)
                    .FirstOrDefault();

                if (programFeatures != null)
                {
                    return Ok(new { result = programFeatures, rank = programFeatures.RowNo, totalCount = await _unitOfWork.ProgramFeaturesView.CountAsync() });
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
                var programFeatures = _unitOfWork.ProgramFeaturesView
                   .GetAll()
                   .Where(c => c.RowNo == rank + 1)
                   .FirstOrDefault();

                if (programFeatures != null)
                    return Ok(new
                    {
                        result = programFeatures,
                        rank = programFeatures.RowNo,
                        totalCount = await _unitOfWork.ProgramFeaturesView.CountAsync()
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
                var programFeatures = _unitOfWork.ProgramFeaturesView
                   .GetAll()
                   .Where(c => c.RowNo == rank - 1)
                   .FirstOrDefault();

                if (programFeatures != null)
                    return Ok(new
                    {
                        result = programFeatures,
                        rank = programFeatures.RowNo,
                        totalCount = await _unitOfWork.ProgramFeaturesView.CountAsync()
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
                var programFeatures = _unitOfWork.ProgramFeaturesView.GetAll()
                    .OrderByDescending(c => c.Id)
                    .FirstOrDefault();

                if (programFeatures != null)
                    return Ok(new
                    {
                        result = programFeatures,
                        rank = programFeatures.RowNo,
                        totalCount = await _unitOfWork.ProgramFeaturesView.CountAsync()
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

                var last = _unitOfWork.ProgramFeatures.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
                var lastView = _unitOfWork.ProgramFeaturesView.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();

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
                    totalCount = await _unitOfWork.ProgramFeaturesView.CountAsync()
                });
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromQuery] int ProgramId, [FromBody] Dtos.ProgramFeatureDTO dto)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                int userId = GetUserId();
                var obj = new ProgramFeature()
                {
                    InsertedDate = DateTime.UtcNow.GetLocalDateTime(),
                    InsertedUserId = userId,
                    IsDeleted = false,
                    LastModifiedDate = null,
                    LastModifiedUserId = null,
                    ProgramId = ProgramId,
                    Name_Ar=dto.Name_Ar,
                    Name_En = dto.Name_En,
                    PhotoTitle = dto.Photo.PhotoTitle,
                    PhotoDiscription = dto.Photo.PhotoDiscription
                };

                if (_imageService.IsBase64(dto.Photo.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    obj.PhotoURL = _imageService.Upload(imgName, dto.Photo.Base64String, "ProgramFeatures");
                }
            
                var _ProgramFeature = await _unitOfWork.ProgramFeatures.AddAsync(obj);
                _unitOfWork.Complete();

                var AddedProgramFeature = _unitOfWork.ProgramFeaturesView.Find(c => c.Id == obj.Id);
                {
                    return Ok(new
                    {
                        result = obj,
                        rank = AddedProgramFeature.RowNo,
                        totalCount =await _unitOfWork.ProgramFeaturesView.CountAsync()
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
        public async Task<IActionResult> Put(int id, [FromBody] Dtos.putProgramFeatureDTO dto)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var obj = _unitOfWork.ProgramFeatures.GetById(id);
                if (obj == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });


                obj.Name_Ar = dto.Name_Ar;
                obj.Name_En = dto.Name_En;

                obj.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();
                obj.LastModifiedUserId = GetUserId();

                var ProgramFeature = _unitOfWork.ProgramFeatures.Update(obj);
                _unitOfWork.Complete();


                var AddedProgramFeature = _unitOfWork.ProgramFeaturesView.Find(c => c.Id == obj.Id);
                {
                    return Ok(new
                    {
                        result = obj,
                        rank = AddedProgramFeature.RowNo,
                        totalCount = await _unitOfWork.ProgramFeaturesView.CountAsync()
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

                var obj = _unitOfWork.ProgramFeatures.GetById(id);
                if (obj == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });

                var PhotoURL = obj.PhotoURL;
                obj.PhotoTitle = dto.PhotoTitle;
                obj.PhotoDiscription = dto.PhotoDiscription;
                obj.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();
                obj.LastModifiedUserId = GetUserId();

                if (_imageService.IsBase64(dto.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    obj.PhotoURL = _imageService.Upload(imgName, dto.Base64String, "ProgramFeatures");
                }
                else
                {
                    return BadRequest(new { message = _localizer.GetString("makeSureFromBaseString") });
                }

                _unitOfWork.ProgramFeatures.Update(obj);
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
        [HttpDelete("DeletePhoto/{id}")]
        public IActionResult DeletePhoto(int id)
        {
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var _ProgramFeatures = _unitOfWork.ProgramFeatures.Find(c => c.Id == id);

            if (_ProgramFeatures == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {
                var PhotoURL = _ProgramFeatures.PhotoURL;
                _ProgramFeatures.PhotoURL = null;
                _ProgramFeatures.LastModifiedUserId = GetUserId();
                _ProgramFeatures.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();
                
                _unitOfWork.ProgramFeatures.Update(_ProgramFeatures);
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
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var _ProgramFeature = _unitOfWork.ProgramFeatures.Find(c => c.Id == id);

            if (_ProgramFeature == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {
                int userId = GetUserId();

                var PhotoURL = _ProgramFeature.PhotoURL;
                _ProgramFeature.LastModifiedUserId = userId;
                _ProgramFeature.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();
                _ProgramFeature.IsDeleted = true;

                _unitOfWork.ProgramFeatures.Update(_ProgramFeature);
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
