using companyZITS.Core.ModelDto;
using companyZITS.Api.Helpers;
using companyZITS.Core;
using companyZITS.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;
using companyZITS.Api.Dtos;
using companyZITS.Core.SearchModels;

namespace companyZITS.Api.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class ProductRatingController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IStringLocalizer<ProductRatingController> _localizer;

        public ProductRatingController(IStringLocalizer<ProductRatingController> localizer, IUnitOfWork unitOfWork)
        {
            _localizer = localizer;
            _unitOfWork = unitOfWork;

        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirst("uid")?.Value ?? "0");
        }

        [HttpGet]
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.ProductRatingSM sm)
        {
            try
            {
                Expression<Func<ProductRatingsView, bool>> criteria = c => (
                                                     (string.IsNullOrEmpty(filterParams.SearchValue) || 
                                                     c.ProductsName_Ar.Contains(filterParams.SearchValue) ||
                                                     c.ProductsName_En.Contains(filterParams.SearchValue) ||
                                                     c.FullName.Contains(filterParams.SearchValue))
                                                     && (sm == null || sm.UserId == null || c.UserId == sm.UserId)
                                                     && (sm == null || sm.ProductId == null || c.ProductId == sm.ProductId));


                var _list = _unitOfWork.ProductRatingsView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<ProductRatingsView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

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
                var rate = await _unitOfWork.ProductRatingsView.FindAsync(c => c.Id == id);
                if (rate != null)
                {
                    return Ok(new { result = rate, rank = rate.RowNo, totalCount = await _unitOfWork.ProductRatingsView.CountAsync() });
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
        public async Task<IActionResult> Post([FromQuery] int ProductId, [FromBody] ProductRatingDTO dto)
        {
            if (dto == null)
            {
                return BadRequest(new { message = "Invalid data." });
            }

            try
            {
                var ProductRating = new ProductRating
                {
                    UserId = GetUserId(),
                    ProductId = ProductId,
                    Rating = dto.Rating,

                };

                await _unitOfWork.ProductRatings.AddAsync(ProductRating);
                _unitOfWork.Complete();

                return Ok(ProductRating);

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] ProductRatingDTO dto)
        {
            if (dto == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }

            try
            {
                var ProductRatings = _unitOfWork.ProductRatings.GetById(id);
                if (ProductRatings == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });

                ProductRatings.UserId = GetUserId();
                ProductRatings.Rating = dto.Rating;


                _unitOfWork.ProductRatings.Update(ProductRatings);
                _unitOfWork.Complete();

                return Ok(ProductRatings);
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
            var ProductRatings = _unitOfWork.ProductRatings.Find(c => c.Id == id && c.UserId == GetUserId());
            if (ProductRatings == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {
                _unitOfWork.ProductRatings.Delete(ProductRatings);
                _unitOfWork.Complete();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData") });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully") });
        }

    }
}
