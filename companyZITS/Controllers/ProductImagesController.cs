using companyZITS.Core.ModelDto;
using companyZITS.Core.Helpers;
using companyZITS.Core.Models;
using companyZITS.Core;
using companyZITS.Services.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using companyZITS.Core.IRepositories;
using companyZITS.EF.Helpers;
using companyZITS.Core.SearchModels;

namespace companyZITS.Api.Controllers
{
  
    [Route("api/[controller]")]
    [ApiController]
    public class ProductImagesController : ControllerBase
    {
        int MenuId = 14;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthService _authService;
        private readonly IImageService _imageService;
        private readonly IStringLocalizer<ProductImagesController> _localizer;
        public ProductImagesController(IStringLocalizer<ProductImagesController> localizer, IUnitOfWork unitOfWork,IImageService imageService, IAuthService authService)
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
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.ProductImageSM sm)
        {
            try
            {
                Expression<Func<ProductImagesView, bool>> criteria = c => (
                    (string.IsNullOrEmpty(filterParams.SearchValue) ||
                     c.Name_Ar.Contains(filterParams.SearchValue) ||
                     c.Name_En.Contains(filterParams.SearchValue))
                    &&
                    (sm == null || sm.Id == null || c.Id == sm.Id) &&
                    (sm == null || sm.ProductId == null || c.ProductId == sm.ProductId) 

                );

                var _list = _unitOfWork.ProductImagesView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<ProductImagesView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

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
                var ProductImage = await _unitOfWork.ProductImagesView.FindAsync(c => c.Id == id );
                if (ProductImage != null)
                {
                    return Ok(new { result = ProductImage, rank = ProductImage.RowNo, totalCount = await _unitOfWork.ProductImagesView.CountAsync() });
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
                var ProductImages = _unitOfWork.ProductImagesView
                    .GetAll()
                    .OrderBy(c => c.RowNo)
                    .FirstOrDefault();

                if (ProductImages != null)
                {
                    return Ok(new { result = ProductImages, rank = ProductImages.RowNo, totalCount = await _unitOfWork.ProductImagesView.CountAsync() });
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
                var ProductImages = _unitOfWork.ProductImagesView
                   .GetAll()
                   .Where(c => c.RowNo == rank + 1)
                   .FirstOrDefault();

                if (ProductImages != null)
                    return Ok(new
                    {
                        result = ProductImages,
                        rank = ProductImages.RowNo,
                        totalCount = await _unitOfWork.ProductImagesView.CountAsync()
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
                var ProductImages = _unitOfWork.ProductImagesView
                   .GetAll()
                   .Where(c => c.RowNo == rank - 1)
                   .FirstOrDefault();

                if (ProductImages != null)
                    return Ok(new
                    {
                        result = ProductImages,
                        rank = ProductImages.RowNo,
                        totalCount = await _unitOfWork.ProductImagesView.CountAsync()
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
                var ProductImages = _unitOfWork.ProductImagesView.GetAll()
                    .OrderByDescending(c => c.Id)
                    .FirstOrDefault();

                if (ProductImages != null)
                    return Ok(new
                    {
                        result = ProductImages,
                        rank = ProductImages.RowNo,
                        totalCount = await _unitOfWork.ProductImagesView.CountAsync()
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

                var last = _unitOfWork.ProductImages.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
                var lastView = _unitOfWork.ProductImagesView.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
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
                    totalCount = await _unitOfWork.ProductImagesView.CountAsync()
                });

            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromQuery] int ProductId,[FromBody] Dtos.PhotoDTO dto)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                int userId = GetUserId();
                var obj = new ProductImage()
                {
                    ProductId = ProductId,
                    PhotoTitle = dto.PhotoTitle,
                    PhotoDiscription = dto.PhotoDiscription,
                    InsertedDate = DateTime.Now.GetLocalDateTime(),
                    InsertedUserId = userId,
                    IsDeleted = false,
                    LastModifiedDate = null,
                    LastModifiedUserId = null,
                };

                if (_imageService.IsBase64(dto.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    obj.PhotoURL = _imageService.Upload(imgName, dto.Base64String, "/ProductImages");
                }
                else
                {
                    return BadRequest(new { message = _localizer.GetString("makeSureFromBaseString") });

                }

               await _unitOfWork.ProductImages.AddAsync(obj);
                _unitOfWork.Complete();


                var AddedProductImage = _unitOfWork.ProductImagesView.Find(c => c.Id == obj.Id);
                {
                    return Ok(new
                    {
                        result = obj,
                        rank = AddedProductImage.RowNo,
                        totalCount = await _unitOfWork.ProductImagesView.CountAsync()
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

            var _ProductImage = _unitOfWork.ProductImages.Find(c => c.Id == id && c.IsDeleted != true);
            if (_ProductImage == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {
                int userId = GetUserId();
                var PhotoURL = _ProductImage.PhotoURL;
                _ProductImage.PhotoURL = null;
                _ProductImage.LastModifiedUserId = userId;
                _ProductImage.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                _ProductImage.IsDeleted = true;
               
                _unitOfWork.ProductImages.Update(_ProductImage);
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
