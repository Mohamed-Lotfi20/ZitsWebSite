using companyZITS.Api.Dtos;
using companyZITS.Api.SystemImageServices;
using companyZITS.Core;
using companyZITS.Core.Helpers;
using companyZITS.Core.IRepositories;
using companyZITS.Core.ModelDto;
using companyZITS.Core.ModelDto;
using companyZITS.Core.Models;
using companyZITS.Core.SearchModels;
using companyZITS.EF.Helpers;
using companyZITS.Services.IServices;
using companyZITS.Services.Services;
using DocumentFormat.OpenXml.ExtendedProperties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;

namespace companyZITS.Api.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        int MenuId = 14;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageService _imageService;
        private readonly IAuthService _authService;
        private readonly IStringLocalizer<ProductsController> _localizer;
        private readonly SystemImageService _systemImageService;

        public ProductsController(IStringLocalizer<ProductsController> localizer, IUnitOfWork unitOfWork, IImageService imageService, IAuthService authService, SystemImageService systemImageService)
        {
            _localizer = localizer;
            _unitOfWork = unitOfWork;
            _imageService = imageService;
            _authService = authService;
            _systemImageService = systemImageService;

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
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.ProductSM sm)
        {
            try
            {
                Expression<Func<ProductsView, bool>> criteria = c => (
                                                     (string.IsNullOrEmpty(filterParams.SearchValue)
                                                     || c.Name_Ar.Contains(filterParams.SearchValue) ||
                                                     c.Name_En.Contains(filterParams.SearchValue) ||
                                                     c.BrandName_Ar.Contains(filterParams.SearchValue) ||
                                                     c.BrandName_En.Contains(filterParams.SearchValue) ||
                                                     c.Specfication_Ar.Contains(filterParams.SearchValue)||
                                                     c.Specfication_En.Contains(filterParams.SearchValue) ||
                                                     c.ProductStatusName_Ar.Contains(filterParams.SearchValue) ||
                                                     c.ProductStatusName_En.Contains(filterParams.SearchValue) ||
                                                     c.CountryName_Ar.Contains(filterParams.SearchValue) ||
                                                     c.CountryName_En.Contains(filterParams.SearchValue) ||
                                                     c.ModelName.Contains(filterParams.SearchValue) ||
                                                     c.CategoryName_Ar.Contains(filterParams.SearchValue) ||
                                                     c.CategoryName_En.Contains(filterParams.SearchValue))
                                                     && (sm == null || sm.Id == null || c.Id == sm.Id)
                                                     && (sm == null || sm.BrandId == null || c.BrandId == sm.BrandId)
                                                     && (sm == null || sm.CategoryId == null || c.CategoryId == sm.CategoryId)
                                                     && (sm == null || sm.StatusId == null || c.StatusId == sm.StatusId)
                                                     && (sm == null || sm.StatusId == null || c.StatusId == sm.StatusId) 
                                                     && (sm == null || sm.CountryId == null || c.CountryId == sm.CountryId)
                                                   );


                var _list = _unitOfWork.ProductsView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<ProductsView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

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
                var products = await _unitOfWork.ProductsView.FindAsync(c => c.Id == id );
                if (products != null)
                {
                    return Ok(new { result = products, rank = products.RowNo, totalCount = await _unitOfWork.ProductsView.CountAsync() });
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
                var Product = _unitOfWork.ProductsView
                    .GetAll()
                    .OrderBy(c => c.RowNo)
                    .FirstOrDefault();

                if (Product != null)
                {
                    return Ok(new { result = Product, rank = Product.RowNo , totalCount = await _unitOfWork.ProductsView.CountAsync() });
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
                var Product = _unitOfWork.ProductsView
                   .GetAll()
                   .Where(c =>c.RowNo == rank + 1)
                   .FirstOrDefault();

                if (Product != null)
                    return Ok(new
                    {
                        result = Product,
                        rank = Product.RowNo,
                        totalCount = await _unitOfWork.ProductsView.CountAsync()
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
                var Product = _unitOfWork.ProductsView
                   .GetAll()
                   .Where(c => c.RowNo == rank - 1)
                   .FirstOrDefault();

                if (Product != null)
                    return Ok(new
                    {
                        result = Product,
                        rank = Product.RowNo,
                        totalCount = await _unitOfWork.ProductsView.CountAsync()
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
                var Product = _unitOfWork.ProductsView.GetAll()
                    .OrderByDescending(c => c.Id)
                    .FirstOrDefault();

                if (Product != null)
                    return Ok(new
                    {
                        result = Product,
                        rank = Product.RowNo,
                        totalCount = await _unitOfWork.ProductsView.CountAsync()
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

                var last = _unitOfWork.Products.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
                var lastView = _unitOfWork.ProductsView.GetAllQuery().OrderByDescending(p => p.Id).FirstOrDefault();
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
                    totalCount = await _unitOfWork.ProductsView.CountAsync()
                });

            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Dtos.ProductDTO dto)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                int userId = GetUserId();
                var obj = new Product()
                {
                    Name_Ar = dto.Name_Ar,
                    Name_En = dto.Name_En,
                    Specfication_Ar = dto.Specfication_Ar,
                    Specfication_En = dto.Specfication_En,
                    BrandId = dto.BrandId,
                    CategoryId = dto.CategoryId,
                    StatusId = dto.StatusId,
                    ModelName = dto.ModelName,
                    CountryId = dto.CountryId,
                    OldPrice = dto.OldPrice,
                    NewPrice = dto.NewPrice,
                    IsOffer = dto.IsOffer,
                    IsBestSeller = dto.IsBestSeller,
                    IsNewArrival = dto.IsNewArrival,
                    InsertedDate = DateTime.UtcNow.GetLocalDateTime(),
                    InsertedUserId = userId,
                    IsDeleted = false,
                    LastModifiedDate = null,
                    LastModifiedUserId = null,
                    PhotoTitle = dto.Photo?.PhotoTitle,
                    PhotoDiscription = dto.Photo?.PhotoDiscription
                };

               
                if (dto.Photo != null && !string.IsNullOrWhiteSpace(dto.Photo.Base64String) && _imageService.IsBase64(dto.Photo.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    obj.PhotoURL = _imageService.Upload(imgName, dto.Photo.Base64String, "ProductImages");
                }
             
                else if (!string.IsNullOrWhiteSpace(dto.SelectedSystemImageUrl))
                {
                    obj.PhotoURL = dto.SelectedSystemImageUrl;
                }
                //  المطعم مرفعش ولا اختار حاجة!
                else
                {
                    // اسم البرودكت
                    string searchName = !string.IsNullOrWhiteSpace(dto.Name_Ar) ? dto.Name_Ar : dto.Name_En;

                
                    obj.PhotoURL = await _systemImageService.GetBestSystemImageForProductAsync(searchName);
                }


                var _Products = await _unitOfWork.Products.AddAsync(obj);
                _unitOfWork.Complete();

                var AddedProduct = _unitOfWork.ProductsView.Find(c => c.Id == obj.Id);
                {
                    return Ok(new
                    {
                        result = obj,
                        rank = AddedProduct.RowNo,
                        totalCount = await _unitOfWork.ProductsView.CountAsync()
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
        public async Task<IActionResult> Put(int id, [FromBody] Dtos.PutProductDTO dto)
        {

            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                int userId = GetUserId();

                var Product = _unitOfWork.Products.Find(c => c.Id == id && c.IsDeleted != true);
                if (Product == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });


                Product.Name_Ar = dto.Name_Ar;
                Product.Name_En = dto.Name_En;
                Product.BrandId = dto.BrandId;
                Product.CategoryId = dto.CategoryId;
                Product.StatusId = dto.StatusId;
                Product.ModelName = dto.ModelName;
                Product.CountryId = dto.CountryId;
                Product.Specfication_Ar = dto.Specfication_Ar;
                Product.OldPrice = dto.OldPrice;
                Product.NewPrice = dto.NewPrice;
                Product.Specfication_En = dto.Specfication_En;
                Product.IsOffer = dto.IsOffer;
                Product.IsBestSeller = dto.IsBestSeller;
                Product.IsNewArrival = dto.IsNewArrival;
                Product.LastModifiedUserId = userId;
                Product.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();

                _unitOfWork.Products.Update(Product);
                _unitOfWork.Complete();

                var AddedProduct = _unitOfWork.ProductsView.Find(c => c.Id == Product.Id);
                {
                    return Ok(new
                    {
                        result = Product,
                        rank = AddedProduct.RowNo,
                        totalCount =await _unitOfWork.ProductsView.CountAsync()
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

                int userId = GetUserId();

                var product = _unitOfWork.Products.Find(c => c.Id == id && c.IsDeleted != true);
                if (product == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });
             
                var PhotoURL = product.PhotoURL;
                product.PhotoTitle = dto.PhotoTitle;
                product.PhotoDiscription = dto.PhotoDiscription;
                product.LastModifiedUserId = userId;
                product.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();

                if (_imageService.IsBase64(dto.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    product.PhotoURL = _imageService.Upload(imgName, dto.Base64String, "ProductImages");
                }
                else
                {
                    return BadRequest(new { message = _localizer.GetString("makeSureFromBaseString") });

                }

                _unitOfWork.Products.Update(product);
                _unitOfWork.Complete();

                if (PhotoURL != null)
                {
                    bool isDefaultPlaceholder = PhotoURL.Contains("default.png");
                    bool isSystemImage = _unitOfWork.SystemImages.Find(img => img.ImagePath == PhotoURL) != null;

                    if (!isDefaultPlaceholder && !isSystemImage)
                    {
                        _imageService.DeleteFile(PhotoURL);
                    }
                }

                return Ok(product);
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

            var _Products = _unitOfWork.Products.Find(c => c.Id == id && c.IsDeleted != true);
            if (_Products == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {

                var PhotoURL = _Products.PhotoURL;
                _Products.PhotoURL = null;
                _Products.LastModifiedUserId = GetUserId();
                _Products.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();
              
                _unitOfWork.Products.Update(_Products);
                _unitOfWork.Complete();

                if (PhotoURL != null)
                {
                    bool isDefaultPlaceholder = PhotoURL.Contains("default.png");
                    bool isSystemImage = _unitOfWork.SystemImages.Find(img => img.ImagePath == PhotoURL) != null;

                    if (!isDefaultPlaceholder && !isSystemImage)
                    {
                        _imageService.DeleteFile(PhotoURL);
                    }
                }


            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData") });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully") });
        }
        [Authorize]
        [HttpDelete("{id}")]
        public async Task <IActionResult> Delete(int id)
        {
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var product = _unitOfWork.Products.Find(c => c.Id == id && c.IsDeleted != true);
            if (product == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {

                var PhotoURL = product.PhotoURL;
                product.PhotoURL = null;
                product.LastModifiedUserId = GetUserId();
                product.LastModifiedDate = DateTime.UtcNow.GetLocalDateTime();
                product.IsDeleted = true;
               
                _unitOfWork.Products.Update(product);

                var packageDetails = await _unitOfWork.PackageDetails.FindAllAsync(p => p.ProductId == product.Id && p.IsDeleted != true);
                if (packageDetails.Any()) 
                {
                    return Conflict(new { message = _localizer.GetString("cannotDeleteProductLinkedToPackage").Value });
                }

                _unitOfWork.Complete();

                if (PhotoURL != null)
                {
                    bool isDefaultPlaceholder = PhotoURL.Contains("default.png");
                    bool isSystemImage = _unitOfWork.SystemImages.Find(img => img.ImagePath == PhotoURL) != null;

                    if (!isDefaultPlaceholder && !isSystemImage)
                    {
                        _imageService.DeleteFile(PhotoURL);
                    }
                }
            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData") });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully") });
        }
    }
}
