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
    public class CategoriesController : ControllerBase
    {
        int MenuId = 2;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<CategoriesController> _localizer;
        private readonly IAuthService _authService;
        private readonly IImageService _imageService;

        public CategoriesController(IStringLocalizer<CategoriesController> localizer, IUnitOfWork unitOfWork, IAuthService authService, IImageService imageService)
        {
            _localizer = localizer;
            _unitOfWork = unitOfWork;
            _authService = authService;
            _imageService = imageService;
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
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.CategorySM sm)
        {
            try
            {
                //int userTypeId = GetUserTypeId();

                //if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, userTypeId))
                //{
                //    return BadRequest(new { message = _localizer.GetString("checkRole") });
                //}
                Expression<Func<CategoriesView, bool>> criteria = c => (
                                                     (string.IsNullOrEmpty(filterParams.SearchValue)
                                                     || c.Name_Ar.Contains(filterParams.SearchValue) ||
                                                     c.Name_EN.Contains(filterParams.SearchValue))
                                                     && (sm == null || sm.Id == null || c.Id == sm.Id)
                                                   );

                var _list = _unitOfWork.CategoriesView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<CategoriesView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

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
                //int userTypeId = GetUserTypeId();

                //if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, userTypeId))
                //{
                //    return BadRequest(new { message = _localizer.GetString("checkRole") });
                //}

                var Category = await _unitOfWork.CategoriesView.FindAsync(c => c.Id == id );
                if (Category != null)
                {
                    return Ok(new { result = Category, rank = Category.RowNo, totalCount = await _unitOfWork.CategoriesView.CountAsync() });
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
                var last = _unitOfWork.CategoriesView.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
                var lastView = _unitOfWork.CategoriesView.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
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
                    totalCount = await _unitOfWork.CategoriesView.CountAsync()
                });

            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Dtos.CategoryDTO dto)
        {
            try
            {
                int userTypeId = GetUserTypeId();

                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, userTypeId))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }
                int userId = GetUserId();
                var obj = new Category()
                {
                    InsertedDate = DateTime.Now.GetLocalDateTime(),
                    InsertedUserId = userId,
                    IsDeleted = false,
                    LastModifiedDate = null,
                    LastModifiedUserId = null,
                    Name_Ar = dto.Name_Ar,
                    Name_EN = dto.Name_EN,
                    IsInTop5 = dto.IsInTop5,
                    PhotoTitle = dto.Photo.PhotoTitle,
                    PhotoDiscription = dto.Photo.PhotoDiscription
                };

                if (_imageService.IsBase64(dto.Photo.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    obj.PhotoURL = _imageService.Upload(imgName, dto.Photo.Base64String, "UPCategories");
                }
                var _Category = await _unitOfWork.Categories.AddAsync(obj);
                _unitOfWork.Complete();

                var AddedCategory = _unitOfWork.CategoriesView.Find(c => c.Id == obj.Id);
                {
                    return Ok(new
                    {
                        result = obj,
                        rank = AddedCategory.RowNo,
                        totalCount = await _unitOfWork.CategoriesView.CountAsync()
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
        public async Task<IActionResult> Put(int id, [FromBody] Dtos.CategoryDTO dto)
        {

            try
            {
                int userTypeId = GetUserTypeId();

                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, userTypeId))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                int userId = GetUserId();

                var obj = _unitOfWork.Categories.Find(c => c.Id == id && c.IsDeleted != true);
                if (obj == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });


                obj.Name_Ar = dto.Name_Ar;
                obj.Name_EN = dto.Name_EN;
                obj.IsInTop5 = dto.IsInTop5;

                obj.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                obj.LastModifiedUserId = userId;


                var _Category = _unitOfWork.Categories.Update(obj);
                _unitOfWork.Complete();

                var AddedCategory = _unitOfWork.CategoriesView.Find(c => c.Id == obj.Id);
                {
                    return Ok(new
                    {
                        result = obj,
                        rank = AddedCategory.RowNo,
                        totalCount = await _unitOfWork.CategoriesView.CountAsync()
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
        public IActionResult UpdatePhoto(int id, [FromBody] Dtos.AllowNullPhotoDTO dto)
        {

            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                int userId = GetUserId();

                var category = _unitOfWork.Categories.Find(c => c.Id == id && c.IsDeleted != true);
                if (category == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });

                var PhotoURL = category.PhotoURL;
                category.PhotoTitle = dto.PhotoTitle;
                category.PhotoDiscription = dto.PhotoDiscription;
                category.LastModifiedUserId = userId;
                category.LastModifiedDate = DateTime.Now.GetLocalDateTime();

                if (_imageService.IsBase64(dto.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    category.PhotoURL = _imageService.Upload(imgName, dto.Base64String, "UPCategories");
                }
                else
                {
                    return BadRequest(new { message = _localizer.GetString("makeSureFromBaseString") });

                }

                _unitOfWork.Categories.Update(category);
                _unitOfWork.Complete();

                if (PhotoURL != null)
                    _imageService.DeleteFile(PhotoURL);

                return Ok(category);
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

            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var category = _unitOfWork.Categories.Find(c => c.Id == id && c.IsDeleted != true);
            if (category == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {

                var PhotoURL = category.PhotoURL;
                category.PhotoURL = null;
                category.LastModifiedUserId = userId;
                category.LastModifiedDate = DateTime.Now.GetLocalDateTime();

                _unitOfWork.Categories.Update(category);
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
        public async Task<IActionResult> Delete(int id)
        {
            int userId = GetUserId();

            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var category = _unitOfWork.Categories.Find(c => c.Id == id && c.IsDeleted != true);
            if (category == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {

                var PhotoURL = category.PhotoURL;
                category.PhotoURL = null;
                category.LastModifiedUserId = userId;
                category.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                category.IsDeleted = true;

                _unitOfWork.Categories.Update(category);

                if (PhotoURL != null)
                    _imageService.DeleteFile(PhotoURL);

                var products = await _unitOfWork.Products.FindAllAsync(p => p.CategoryId == category.Id && p.IsDeleted != true);
                if (products.Any())
                {
                    foreach (var product in products)
                    {
                        product.IsDeleted = true;
                    }
                    _unitOfWork.Products.UpdateRange(products);
                }
                await _unitOfWork.CompleteAsync();

                return Ok(new { message = _localizer.GetString("deletedSuccessfully") });
            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData") });
            }
        }

        [HttpGet("First")]
        public async Task<IActionResult> First()
        {
            try
            {
                //int userTypeId = GetUserTypeId();

                //if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, userTypeId))
                //{
                //    return BadRequest(new { message = _localizer.GetString("checkRole") });
                //}

                var Categories = _unitOfWork.CategoriesView
                    .GetAll()
                    .OrderBy(c => c.RowNo)
                    .FirstOrDefault();

                if (Categories != null)
                {
                    return Ok(new { result = Categories, rank = Categories.RowNo, totalCount = await _unitOfWork.CategoriesView.CountAsync() });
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
                //int userTypeId = GetUserTypeId();

                //if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, userTypeId))
                //{
                //    return BadRequest(new { message = _localizer.GetString("checkRole") });
                //}

                var Categories = _unitOfWork.CategoriesView
                   .GetAll()
                   .Where(c => c.RowNo == rank + 1)
                   .FirstOrDefault();

                if (Categories != null)
                    return Ok(new
                    {
                        result = Categories,
                        rank = Categories.RowNo,
                        totalCount = await _unitOfWork.CategoriesView.CountAsync()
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
                //int userTypeId = GetUserTypeId();

                //if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, userTypeId))
                //{
                //    return BadRequest(new { message = _localizer.GetString("checkRole") });
                //}

                var Categories = _unitOfWork.CategoriesView
                   .GetAll()
                   .Where(c => c.RowNo == rank - 1)
                   .FirstOrDefault();

                if (Categories != null)
                    return Ok(new
                    {
                        result = Categories,
                        rank = Categories.RowNo,
                        totalCount = await _unitOfWork.CategoriesView.CountAsync()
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
                //int userTypeId = GetUserTypeId();

                //if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, userTypeId))
                //{
                //    return BadRequest(new { message = _localizer.GetString("checkRole") });
                //}

                var Categories = _unitOfWork.CategoriesView.GetAll()
                    .OrderByDescending(c => c.Id)
                    .FirstOrDefault();

                if (Categories != null)
                    return Ok(new
                    {
                        result = Categories,
                        rank = Categories.RowNo,
                        totalCount = await _unitOfWork.CategoriesView.CountAsync()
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
