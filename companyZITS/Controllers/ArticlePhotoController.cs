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
    public class ArticlePhotoController : ControllerBase
    {
        int MenuId = 13; 
        private readonly IAuthService _authService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageService _imageService;
        private readonly IStringLocalizer<ArticlePhotoController> _localizer;

        public ArticlePhotoController(IStringLocalizer<ArticlePhotoController> localizer, IUnitOfWork unitOfWork, IImageService imageService, IAuthService authService)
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
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.ArticlePhotoSM sm)
        {
            try
            {

                //if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                //{
                //    return BadRequest(new { message = _localizer.GetString("checkRole") });
                //}

                // Define the filter criteria with correct logical grouping
                Expression<Func<ArticlePhotosView, bool>> criteria = c => (
                    (string.IsNullOrEmpty(filterParams.SearchValue) ||
                     c.Title_Ar.Contains(filterParams.SearchValue) ||
                     c.Title_En.Contains(filterParams.SearchValue) ||
                     c.Creator.Contains(filterParams.SearchValue) ||
                     c.Discription_Ar.Contains(filterParams.SearchValue)||
                     c.Discription_En.Contains(filterParams.SearchValue))

                    &&
                    (sm == null || sm.ArticleId == null || c.ArticleId == sm.ArticleId) 

                );
                var _list = _unitOfWork.ArticlePhotosView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<ArticlePhotosView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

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

                var ArticlePhoto = await _unitOfWork.ArticlePhotosView.FindAsync(c => c.Id == id );
                if (ArticlePhoto != null)
                {
                    return Ok(new { result = ArticlePhoto, rank = ArticlePhoto.RowNo, totalCount = await _unitOfWork.ArticlePhotosView.CountAsync() });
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

                var last = _unitOfWork.ArticlePhotos.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
                var lastView = _unitOfWork.ArticlePhotosView.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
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
                    totalCount = await _unitOfWork.ArticlePhotosView.CountAsync()
                });

            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromQuery] int ArticleId, [FromBody] Dtos.PhotoDTO dto)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                int userId = GetUserId();
                var obj = new ArticlePhoto()
                {
                    InsertedDate = DateTime.Now.GetLocalDateTime(),
                    InsertedUserId = userId,
                    IsDeleted = false,
                    LastModifiedDate = null,
                    LastModifiedUserId = null,
                    ArticleId = ArticleId,
                    PhotoTitle = dto.PhotoTitle,
                    PhotoDiscription = dto.PhotoDiscription
                };

                if (_imageService.IsBase64(dto.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    obj.PhotoURL = _imageService.Upload(imgName, dto.Base64String, "ArticlePhotos");
                }
                else
                {
                    return BadRequest(new { message = _localizer.GetString("makeSureFromBaseString") });

                }


                var _ArticlePhoto = await _unitOfWork.ArticlePhotos.AddAsync(obj);
                _unitOfWork.Complete();
                var AddedArticlePhoto = _unitOfWork.ArticlePhotosView.Find(c => c.Id == obj.Id);


                return Ok(new
                {
                    result = obj,
                    rank = AddedArticlePhoto.RowNo,
                    totalCount = await _unitOfWork.ArticlePhotosView.CountAsync()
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
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }
            var _ArticlePhoto = _unitOfWork.ArticlePhotos.Find(c => c.Id == id && c.IsDeleted != true);
            if (_ArticlePhoto == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {
                int userId = GetUserId();

                var PhotoURL = _ArticlePhoto.PhotoURL;
                _ArticlePhoto.PhotoURL = null;
                _ArticlePhoto.LastModifiedUserId = userId;
                _ArticlePhoto.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                _ArticlePhoto.IsDeleted = true;

                _unitOfWork.ArticlePhotos.Update(_ArticlePhoto);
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

        [HttpGet("First")]
        public async Task<IActionResult> First()
        {
            try
            {
                var ArticlePhotos = _unitOfWork.ArticlePhotosView
                    .GetAll()
                    .OrderBy(c => c.RowNo)
                    .FirstOrDefault();

                if (ArticlePhotos != null)
                {
                    return Ok(new { result = ArticlePhotos, rank = ArticlePhotos.RowNo, totalCount = await _unitOfWork.ArticlePhotosView.CountAsync() });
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
                var ArticlePhotos = _unitOfWork.ArticlePhotosView
                   .GetAll()
                   .Where(c => c.RowNo == rank + 1)
                   .FirstOrDefault();

                if (ArticlePhotos != null)
                    return Ok(new
                    {
                        result = ArticlePhotos,
                        rank = ArticlePhotos.RowNo,
                        totalCount = await _unitOfWork.ArticlePhotosView.CountAsync()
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
                var ArticlePhotos = _unitOfWork.ArticlePhotosView
                   .GetAll()
                   .Where(c => c.RowNo == rank - 1)
                   .FirstOrDefault();

                if (ArticlePhotos != null)
                    return Ok(new
                    {
                        result = ArticlePhotos,
                        rank = ArticlePhotos.RowNo,
                        totalCount = await _unitOfWork.ArticlePhotosView.CountAsync()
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
                var ArticlePhotos = _unitOfWork.ArticlePhotosView.GetAll().OrderByDescending(c => c.Id).FirstOrDefault();

                if (ArticlePhotos != null)
                    return Ok(new
                    {
                        result = ArticlePhotos,
                        rank = ArticlePhotos.RowNo,
                        totalCount = await _unitOfWork.ArticlePhotosView.CountAsync()
                    });
                return NotFound();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
