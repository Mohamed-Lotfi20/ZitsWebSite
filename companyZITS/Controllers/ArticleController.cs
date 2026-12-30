using companyZITS.Core;
using companyZITS.Core.Helpers;
using companyZITS.Core.IRepositories;
using companyZITS.Core.ModelDto;
using companyZITS.Core.Models;
using companyZITS.Core.SearchModels;
using companyZITS.EF.Repositories;
using companyZITS.Services.IServices;
using companyZITS.Services.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;

namespace companyZITS.Api.Controllers;


[Route("api/[controller]")]
[ApiController]
public class ArticleController : ControllerBase
{
    private const int MenuId = 13;

    private readonly IImageService imageService;
    private readonly IAuthService authService;
    private readonly IUnitOfWork unitOfWork;
    private readonly IStringLocalizer<ArticleController> localizer;
    public ArticleController(IStringLocalizer<ArticleController> localizer, IUnitOfWork unitOfWork, IAuthService authService, IImageService imageService)
    {
        this.localizer = localizer;
        this.unitOfWork = unitOfWork;
        this.authService = authService;
        this.imageService = imageService;
    }

    private int GetUserTypeId() => int.TryParse(User.FindFirst("userTypeId")?.Value, out var id) ? id : 0;
    private int GetUserId() => int.TryParse(User.FindFirst("uid")?.Value, out var id) ? id : 0;

    [HttpGet]
    public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] ArticleSM sm)
    {
        try
        {
            Expression<Func<ArticleView, bool>> criteria = c =>
                (string.IsNullOrEmpty(filterParams.SearchValue) ||
                 c.Title_Ar.Contains(filterParams.SearchValue) ||
                 c.Title_En.Contains(filterParams.SearchValue) ||
                 c.Creator.Contains(filterParams.SearchValue) ||
                 c.Discription_Ar.Contains(filterParams.SearchValue) ||
                 c.Discription_En.Contains(filterParams.SearchValue))
                && (sm == null || sm.Id == null || c.Id == sm.Id);

            var query = unitOfWork.ArticleView.FindAllQuery(
                criteria,
                null,
                null,
                filterParams.SortField,
                filterParams.SortDirection);

            var list = PagedList<ArticleView>.Create(query, filterParams.PageNumber, filterParams.PageSize);

            return Ok(new { items = list, itemsCount = list.TotalCount, totalPages = list.TotalPages });
        }
        catch (Exception ex)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "An error occurred while processing the request.", details = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        try
        {
            var article = await unitOfWork.ArticleView.FindAsync(c => c.Id == id);
            if (article is null)
                return NotFound(new { message = localizer.GetString("notFoundRow") });

            return Ok(new
            {
                result = article,
                rank = article.RowNo,
                totalCount = await unitOfWork.ArticleView.CountAsync()
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("First")]
    public async Task<IActionResult> First()
    {
        try
        {
            var article = unitOfWork.ArticleView
                .GetAllQuery()
                .OrderBy(c => c.RowNo)
                .FirstOrDefault();

            if (article is null)
                return NotFound();

            return Ok(new
            {
                result = article,
                rank = article.RowNo,
                totalCount = await unitOfWork.ArticleView.CountAsync()
            });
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
            var article = unitOfWork.ArticleView
                .GetAllQuery()
                .FirstOrDefault(c => c.RowNo == rank + 1);

            if (article is null)
                return NotFound();

            return Ok(new
            {
                result = article,
                rank = article.RowNo,
                totalCount = await unitOfWork.ArticleView.CountAsync()
            });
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
            var article = unitOfWork.ArticleView
                .GetAllQuery()
                .FirstOrDefault(c => c.RowNo == rank - 1);

            if (article is null)
                return NotFound();

            return Ok(new
            {
                result = article,
                rank = article.RowNo,
                totalCount = await unitOfWork.ArticleView.CountAsync()
            });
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
            var article = unitOfWork.ArticleView
                .GetAllQuery()
                .OrderByDescending(c => c.Id)
                .FirstOrDefault();

            if (article is null)
                return NotFound();

            return Ok(new
            {
                result = article,
                rank = article.RowNo,
                totalCount = await unitOfWork.ArticleView.CountAsync()
            });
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
            if (!authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                return BadRequest(new { message = localizer.GetString("checkRole") });

            var last = unitOfWork.Articles.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
            var lastView = unitOfWork.ArticleView.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();

            long id = last?.Id ?? 0;
            long rank = last is null ? 0 : (lastView?.RowNo ?? 0);

            return Ok(new
            {
                id = id + 1,
                rank = rank + 1,
                totalCount = await unitOfWork.ArticleView.CountAsync()
            });
        }
        catch (Exception ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Dtos.ArticleDTO dto)
    {
        try
        {
            if (!authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                return BadRequest(new { message = localizer.GetString("checkRole") });

            var userId = GetUserId();
            var user = unitOfWork.Users.GetById(userId);
            if (user is null)
                return BadRequest();

            var now = DateTime.Now.GetLocalDateTime();
            var entity = new Article
            {
                Title_Ar = dto.Title_Ar,
                Title_En = dto.Title_En,
                Discription_Ar = dto.Discription_Ar,
                Discription_En = dto.Discription_En,
                CreationDate = now,
                Creator = user.FullName,
                ViewsCount = 0,
                IsArabic = dto.IsArabic,
                IsInTop = dto.IsInTop,
                InsertedDate = now,
                InsertedUserId = userId,
                IsDeleted = false,
                LastModifiedDate = null,
                LastModifiedUserId = null,
                PhotoTitle = dto.Photo.PhotoTitle,
                PhotoDiscription = dto.Photo.PhotoDiscription
            };

            if (imageService.IsBase64(dto.Photo.Base64String))
            {
                var imgName = Guid.NewGuid().ToString();
                entity.PhotoURL = imageService.Upload(imgName, dto.Photo.Base64String, "ArticlePhotos");
            }

            await unitOfWork.Articles.AddAsync(entity);
            unitOfWork.Complete();

            var addedView = unitOfWork.ArticleView.Find(c => c.Id == entity.Id);

            return Ok(new
            {
                result = entity,
                rank = addedView?.RowNo,
                totalCount = await unitOfWork.ArticleView.CountAsync()
            });
        }
        catch (Exception ex)
        {
            if (ex.InnerException?.ToString().Contains("Cannot insert duplicate key in object") == true)
                return BadRequest(new { message = localizer.GetString("alreadyExists") });

            return BadRequest(new { message = ex.Message });
        }
    }
    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] Dtos.ArticlePutDTO dto)
    {
        try
        {
            if (!authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
                return BadRequest(new { message = localizer.GetString("checkRole") });

            var userId = GetUserId();
            var user = unitOfWork.Users.GetById(userId);
            if (user is null)
                return BadRequest();

            var entity = unitOfWork.Articles.Find(c => c.Id == id && c.IsDeleted != true);
            if (entity is null)
                return NotFound(new { message = localizer.GetString("notFoundRow") });

            var now = DateTime.Now.GetLocalDateTime();
            entity.Title_Ar = dto.Title_Ar;
            entity.Title_En = dto.Title_En;
            entity.Discription_Ar = dto.Discription_Ar;
            entity.Discription_En = dto.Discription_En;
            entity.CreationDate = now;
            entity.Creator = user.FullName;
            entity.IsInTop = dto.IsInTop;
            entity.IsArabic = dto.IsArabic;
            entity.LastModifiedDate = now;
            entity.LastModifiedUserId = userId;

            unitOfWork.Articles.Update(entity);
            unitOfWork.Complete();

            var updatedView = unitOfWork.ArticleView.Find(c => c.Id == id);

            return Ok(new
            {
                result = entity,
                rank = updatedView?.RowNo,
                totalCount = await unitOfWork.ArticleView.CountAsync()
            });
        }
        catch (Exception ex)
        {
            if (ex.InnerException?.ToString().Contains("Cannot insert duplicate key in object") == true)
                return BadRequest(new { message = localizer.GetString("alreadyExists") });

            return BadRequest(new { message = ex.Message });
        }
    }
    [Authorize]
    [HttpPut("UpdatePhoto/{id}")]
    public IActionResult UpdatePhoto(int id, [FromBody] Dtos.PhotoDTO dto)
    {
        try
        {
            if (!authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
                return BadRequest(new { message = localizer.GetString("checkRole") });

            var userId = GetUserId();
            var entity = unitOfWork.Articles.Find(c => c.Id == id && c.IsDeleted != true);
            if (entity is null)
                return NotFound(new { message = localizer.GetString("notFoundRow") });

            if (!imageService.IsBase64(dto.Base64String))
                return BadRequest(new { message = localizer.GetString("makeSureFromBaseString") });

            var previousPhotoUrl = entity.PhotoURL;
            var imgName = Guid.NewGuid().ToString();

            entity.PhotoTitle = dto.PhotoTitle;
            entity.PhotoDiscription = dto.PhotoDiscription;
            entity.LastModifiedDate = DateTime.Now.GetLocalDateTime();
            entity.LastModifiedUserId = userId;
            entity.PhotoURL = imageService.Upload(imgName, dto.Base64String, "ArticlePhotos");

            unitOfWork.Articles.Update(entity);
            unitOfWork.Complete();

            if (!string.IsNullOrEmpty(previousPhotoUrl))
                imageService.DeleteFile(previousPhotoUrl);

            return Ok(entity);
        }
        catch (Exception ex)
        {
            if (ex.InnerException?.ToString().Contains("Cannot insert duplicate key in object") == true)
                return BadRequest(new { message = localizer.GetString("alreadyExists") });

            return BadRequest(new { message = ex.Message });
        }
    }
    [Authorize]
    [HttpDelete("DeletePhoto/{id}")]
    public IActionResult DeletePhoto(int id)
    {
        if (!authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            return BadRequest(new { message = localizer.GetString("checkRole") });

        var entity = unitOfWork.Articles.Find(c => c.Id == id && c.IsDeleted != true);
        if (entity is null)
            return NotFound(new { message = localizer.GetString("notFoundRow") });

        try
        {
            var userId = GetUserId();
            var previousPhotoUrl = entity.PhotoURL;

            entity.PhotoURL = null;
            entity.LastModifiedUserId = userId;
            entity.LastModifiedDate = DateTime.Now.GetLocalDateTime();

            unitOfWork.Articles.Update(entity);
            unitOfWork.Complete();

            if (!string.IsNullOrEmpty(previousPhotoUrl))
                imageService.DeleteFile(previousPhotoUrl);
        }
        catch
        {
            return NotFound(new { message = localizer.GetString("canNotDeleteRelatedData") });
        }

        return Ok(new { message = localizer.GetString("deletedSuccessfully") });
    }
    [Authorize]
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (!authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            return BadRequest(new { message = localizer.GetString("checkRole") });

        var entity = unitOfWork.Articles.Find(c => c.Id == id && c.IsDeleted != true);
        if (entity is null)
            return NotFound(new { message = localizer.GetString("notFoundRow") });

        try
        {
            var userId = GetUserId();
            var previousPhotoUrl = entity.PhotoURL;

            entity.PhotoURL = null;
            entity.LastModifiedUserId = userId;
            entity.LastModifiedDate = DateTime.Now.GetLocalDateTime();
            entity.IsDeleted = true;

            unitOfWork.Articles.Update(entity);
            unitOfWork.Complete();

            if (!string.IsNullOrEmpty(previousPhotoUrl))
                imageService.DeleteFile(previousPhotoUrl);
        }
        catch
        {
            return NotFound(new { message = localizer.GetString("canNotDeleteRelatedData") });
        }

        return Ok(new { message = localizer.GetString("deletedSuccessfully") });
    }
}