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
using companyZITS.Api.Dtos;
using companyZITS.Core.SearchModels;
using companyZITS.Core.ViewModels;

namespace companyZITS.Api.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        int MenuId = 15;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageService _imageService;
        private readonly IAuthService _authService;
        private readonly IStringLocalizer<ReviewsController> _localizer;
        public ReviewsController(IStringLocalizer<ReviewsController> localizer, IUnitOfWork unitOfWork, IImageService imageService, IAuthService authService)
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
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.ReviewSM sm)
        {
            try
            {

                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }
                Expression<Func<ReviewsView, bool>> criteria = c => (
                    (string.IsNullOrEmpty(filterParams.SearchValue) ||
                     c.ClientName.Contains(filterParams.SearchValue) ||
                     c.ClientAddress.Contains(filterParams.SearchValue) ||
                     c.SoftwareName.Contains(filterParams.SearchValue))

                    &&
                    (sm == null || sm.Id == null || c.Id == sm.Id)
                );

                var _list = _unitOfWork.ReviewsView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<ReviewsView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

                return Ok(new { items = list, itemsCount = list.TotalCount, totalPages = list.TotalPages });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(_localizer.GetString("InternalServerError").Value, ex.Message));
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {

            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole").Value });
                }
                var review = await _unitOfWork.ReviewsView.FindAsync(c => c.Id == id);

                if (review != null)
                {
                    return Ok(new { result = review, rank = review.RowNo, totalCount = await _unitOfWork.ReviewsView.CountAsync() });
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(_localizer.GetString("InternalServerError").Value, ex.Message));
            }
        }

        [HttpGet("PreparedForInsert")]
        public async Task<IActionResult> PreparedForInsert()
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole").Value });
                }

                var last = _unitOfWork.Reviews.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
                var lastView = _unitOfWork.ReviewsView.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();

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
                    totalCount = await _unitOfWork.ReviewsView.CountAsync()
                });

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(_localizer.GetString("InternalServerError").Value, ex.Message));
            }
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ReviewsDTO dto)
        {
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole").Value });
            }

            if (dto == null)
            {
                return BadRequest(new { message = _localizer.GetString("invalidData").Value });
            }
            int userId = GetUserId();

            try
            {
                var review = new Review
                {
                    ClientName = dto.ClientName,
                    ClientAddress = dto.ClientAddress,
                    ActivityType = dto.ActivityType,
                    SoftwareName = dto.SoftwareName,
                    InsertDate = DateTime.Now.GetLocalDateTime(),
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
                    review.PhotoURL = _imageService.Upload(imgName, dto.Photo.Base64String, "Reviews");
                }

                await _unitOfWork.Reviews.AddAsync(review);
                _unitOfWork.Complete();

                var AddedReview = _unitOfWork.ReviewsView.Find(c => c.Id == review.Id);

                return Ok(new
                {
                    result = review,
                    rank = AddedReview.RowNo,
                    totalCount = await _unitOfWork.ReviewsView.CountAsync()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(_localizer.GetString("InternalServerError").Value, ex.Message));
            }
        }
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Dtos.ReviewsPutDTO dto)
        {

            try
            {

                int userId = GetUserId();
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole").Value });
                }
                var Review = _unitOfWork.Reviews.Find(c => c.Id == id && c.IsDeleted != true);
                if (Review == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow").Value });


                Review.ClientName = dto.ClientName;
                Review.ClientAddress = dto.ClientAddress;
                Review.ActivityType = dto.ActivityType;
                Review.SoftwareName = dto.SoftwareName;
                Review.LastModifiedUserId = userId;
                Review.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();

                _unitOfWork.Reviews.Update(Review);
                _unitOfWork.Complete();

                var AddedReview = _unitOfWork.ReviewsView.Find(c => c.Id == Review.Id);
                {
                    return Ok(new
                    {
                        result = Review,
                        rank = AddedReview.RowNo,
                        totalCount = await _unitOfWork.ReviewsView.CountAsync()
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(_localizer.GetString("InternalServerError").Value, ex.Message));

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
                    return BadRequest(new { message = _localizer.GetString("checkRole").Value });
                }
                int userId = GetUserId();

                var Review = _unitOfWork.Reviews.Find(c => c.Id == id && c.IsDeleted != true);
                if (Review == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow").Value });
               
                var PhotoURL = Review.PhotoURL;
                Review.PhotoTitle = dto.PhotoTitle;
                Review.PhotoDiscription = dto.PhotoDiscription;
                Review.LastModifiedUserId = userId;
                Review.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();

                if (_imageService.IsBase64(dto.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    Review.PhotoURL = _imageService.Upload(imgName, dto.Base64String, "Reviews");
                }
                else
                {
                    return BadRequest(new { message = _localizer.GetString("makeSureFromBaseString").Value });

                }

                _unitOfWork.Reviews.Update(Review);
                _unitOfWork.Complete();

                if (PhotoURL != null)
                    _imageService.DeleteFile(PhotoURL);

                return Ok(Review);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(_localizer.GetString("InternalServerError").Value, ex.Message));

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
            int userId = GetUserId();

            var Review = _unitOfWork.Reviews.Find(c => c.Id == id && c.IsDeleted != true);
            if (Review == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow").Value });
            }
            try
            {
                var PhotoURL = Review.PhotoURL;
                Review.PhotoURL = null;
                Review.LastModifiedUserId = userId;
                Review.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();

                _unitOfWork.Reviews.Update(Review);
                _unitOfWork.Complete();

                if (PhotoURL != null)
                    _imageService.DeleteFile(PhotoURL);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData").Value });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully").Value });
        }
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole").Value });
            }
            int userId = GetUserId();

            var Review = _unitOfWork.Reviews.Find(c => c.Id == id && c.IsDeleted != true);
            if (Review == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow").Value });
            }
            try
            {

                var PhotoURL = Review.PhotoURL;
                Review.PhotoURL = null;
                Review.LastModifiedUserId = userId;
                Review.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();
                Review.IsDeleted = true;

                _unitOfWork.Reviews.Update(Review);
                _unitOfWork.Complete();

                if (PhotoURL != null)
                    _imageService.DeleteFile(PhotoURL);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(_localizer.GetString("InternalServerError").Value, ex.Message));
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully").Value });
        }

    }
}
