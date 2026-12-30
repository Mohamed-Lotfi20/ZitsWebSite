using companyZITS.Api.Dtos;
using companyZITS.Core;
using companyZITS.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace companyZITS.Api.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    public class ArticleFavoriteController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<ArticleFavoriteController> _localizer;
        public ArticleFavoriteController(IStringLocalizer<ArticleFavoriteController> localizer, IUnitOfWork unitOfWork)
        {
            _localizer = localizer;
            _unitOfWork = unitOfWork;

        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirst("uid")?.Value ?? "0");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                int userId = GetUserId();
                var comp = await _unitOfWork.ArticleFavoritesView.FindAsync(c => c.Id == id );
                if (comp != null)
                {
                    return Ok(new { result = comp, rank = comp.RowNo, totalCount = await _unitOfWork.ArticleFavoritesView.CountAsync() });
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

       
        [HttpGet("GetArticleFavouriteByUserId")]
        public async Task<IActionResult> GetArticleFavouriteByUserId()
        {
            int userId = GetUserId();
            try
            {
                var ArticleFavourite = await _unitOfWork.ArticleFavoritesView.GetAllAsync(c => c.UserId == userId);
                if (ArticleFavourite != null)
                {
                    return Ok(new { result = ArticleFavourite?.ToList() });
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
        [HttpPost("Set")]
        public async Task<IActionResult> Set([FromQuery] int ArticleId, [FromBody] ArticleFavoriteDTO dto)
        {
            int userId = GetUserId();

            if (dto == null || userId == null)
            {
                return BadRequest(new { message = "Invalid data." });
            }

            try
            {
                var ArticleFavorite = new ArticleFavorite
                {
                    UserId = userId,
                    ArticleId = ArticleId,
                    IsActive = dto.IsActive,
                };

                await _unitOfWork.ArticleFavorites.AddAsync(ArticleFavorite);
                _unitOfWork.Complete();
                var AddedArticleFavorite = _unitOfWork.ArticleFavoritesView.Find(c => c.Id == ArticleFavorite.Id);


                return Ok(new
                {
                    result = ArticleFavorite,
                    rank = AddedArticleFavorite.RowNo,
                    totalCount = await _unitOfWork.ArticleFavoritesView.CountAsync()
                });


            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpDelete("UnSet{id}")]
        public IActionResult UnSet(int id)
        {
            var _ArticleFavorites = _unitOfWork.ArticleFavorites.Find(c => c.Id == id && c.UserId == GetUserId());
            if (_ArticleFavorites == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {
                _unitOfWork.ArticleFavorites.Delete(_ArticleFavorites);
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

