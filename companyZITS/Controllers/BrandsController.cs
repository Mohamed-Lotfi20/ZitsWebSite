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
    public class BrandsController : ControllerBase
    {
        int MenuId = 1;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageService _imageService;
        private readonly IAuthService _authService;
        private readonly IStringLocalizer<BrandsController> _localizer;

        public BrandsController(IStringLocalizer<BrandsController> localizer, IUnitOfWork unitOfWork, IImageService imageService, IAuthService authService)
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
                Expression<Func<BrandsView, bool>> criteria = c => (
                    (string.IsNullOrEmpty(filterParams.SearchValue) ||
                     c.Name_Ar.Contains(filterParams.SearchValue) ||
                     c.Name_En.Contains(filterParams.SearchValue))
                    &&
                    (sm == null || sm.Id == null || c.Id == sm.Id) 

                );

                var _list = _unitOfWork.BrandsView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<BrandsView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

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
                var Brand = await _unitOfWork.BrandsView.FindAsync(c => c.Id == id );
                if (Brand != null)
                {
                    return Ok(new { result = Brand, rank = Brand.RowNo, totalCount = await _unitOfWork.BrandsView.CountAsync() }); 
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
                var last = _unitOfWork.Brands.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
                var lastView = _unitOfWork.BrandsView.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();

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
                    totalCount = await _unitOfWork.BrandsView.CountAsync()
                });

            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Dtos.BrandsDTO dto)
        {
            try
            {
                int userTypeId = GetUserTypeId();

                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, userTypeId))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }
                int userId = GetUserId();

                var obj = new Brand()
                {
                    InsertedDate = DateTime.Now.GetLocalDateTime(),
                    InsertedUserId = userId,
                    IsDeleted = false,
                    LastModifiedDate = null,
                    LastModifiedUserId = null,
                    Name_Ar = dto.Name_Ar,
                    Name_En = dto.Name_En,
                    PhotoTitle = dto.Photo.PhotoTitle,
                    PhotoDiscription = dto.Photo.PhotoDiscription,
                };

                if (_imageService.IsBase64(dto.Photo.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    obj.PhotoURL = _imageService.Upload(imgName, dto.Photo.Base64String, "Brands");
                }

                var _Brands = await _unitOfWork.Brands.AddAsync(obj);
                _unitOfWork.Complete();
                var AddedBrand = _unitOfWork.BrandsView.Find(c => c.Id == obj.Id);


                return Ok(new
                {
                    result = _Brands,
                    rank = AddedBrand.RowNo,
                    totalCount = await _unitOfWork.BrandsView.CountAsync()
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
        public async Task<IActionResult> Put(int id, [FromBody] Dtos.BrandsPutDTO dto)
        {
            try
            {
                int userTypeId = GetUserTypeId();
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, userTypeId))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }
                int userId = GetUserId();

                var Brands = _unitOfWork.Brands.Find(c => c.Id == id && c.IsDeleted != true);
                if (Brands == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });


                Brands.Name_Ar = dto.Name_Ar;
                Brands.Name_En = dto.Name_En;
                Brands.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                Brands.LastModifiedUserId = userId;


                var _Brands = _unitOfWork.Brands.Update(Brands);
                _unitOfWork.Complete();

                var AddedBrand = _unitOfWork.BrandsView.Find(c => c.Id == id);
                var TotalCount = await _unitOfWork.BrandsView.CountAsync();

                {
                    return Ok(new
                    {
                        result = _Brands,
                        rank = AddedBrand.RowNo,
                        totalCount = TotalCount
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
                int userTypeId = GetUserTypeId();

                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, userTypeId))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }
                int userId = GetUserId();

                var obj = _unitOfWork.Brands.Find(c => c.Id == id && c.IsDeleted != true);
                if (obj == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });

                var PhotoURL = obj.PhotoURL;
                obj.PhotoTitle = dto.PhotoTitle;
                obj.PhotoDiscription = dto.PhotoDiscription;
                obj.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                obj.LastModifiedUserId = userId;

                if (_imageService.IsBase64(dto.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    obj.PhotoURL = _imageService.Upload(imgName, dto.Base64String, "Brands");
                }
                else
                {
                    return BadRequest(new { message = _localizer.GetString("makeSureFromBaseString") });

                }

                _unitOfWork.Brands.Update(obj);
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
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var _Brand = _unitOfWork.Brands.Find(c => c.Id == id && c.IsDeleted != true);
            if (_Brand == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {
                int userId = GetUserId();
                var PhotoURL = _Brand.PhotoURL;
                _Brand.PhotoURL = null;
                _Brand.LastModifiedUserId = userId;
                _Brand.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                _Brand.IsDeleted = true;
                _unitOfWork.Brands.Update(_Brand);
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

            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var brand = _unitOfWork.Brands.Find(c => c.Id == id && c.IsDeleted != true);
            if (brand == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {
                int userId = GetUserId();

                var PhotoURL = brand.PhotoURL;
                brand.PhotoURL = null;
                brand.LastModifiedUserId = userId;
                brand.LastModifiedDate = DateTime.Now.GetLocalDateTime();

                _unitOfWork.Brands.Update(brand);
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

        // GET api/Brands/First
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
                var brand = _unitOfWork.BrandsView
                    .GetAll()
                    .OrderBy(c => c.RowNo)
                    .FirstOrDefault();

                if (brand != null)
                {
                    return Ok(new { result = brand, rank = brand.RowNo, totalCount = await _unitOfWork.BrandsView.CountAsync() });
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

        // GET api/brands/Next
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
                var brand = _unitOfWork.BrandsView
                   .GetAll()
                   .Where(c => c.RowNo == rank + 1)
                   .FirstOrDefault();

                if (brand != null)
                    return Ok(new
                    {
                        result = brand,
                        rank = brand.RowNo,
                        totalCount = await _unitOfWork.BrandsView.CountAsync()
                    });

                return NotFound();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // GET api/Brands/Previous/5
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
                var brand = _unitOfWork.BrandsView
                   .GetAll()
                   .Where(c => c.RowNo == rank - 1)
                   .FirstOrDefault();

                if (brand != null)
                    return Ok(new
                    {
                        result = brand,
                        rank = brand.RowNo,
                        totalCount = await _unitOfWork.BrandsView.CountAsync()
                    });
                return NotFound();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // GET api/Brands/Last/5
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
                var Brand = _unitOfWork.BrandsView.GetAll()
                    .OrderByDescending(c => c.Id)
                    .FirstOrDefault();

                if (Brand != null)
                    return Ok(new
                    {
                        result = Brand,
                        rank = Brand.RowNo,
                        totalCount = await _unitOfWork.BrandsView.CountAsync()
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
