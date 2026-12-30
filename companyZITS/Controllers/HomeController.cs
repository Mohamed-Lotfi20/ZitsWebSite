using companyZITS.Core.ModelDto;
using companyZITS.Core.Helpers;
using companyZITS.Core;
using companyZITS.Core.Models;
using companyZITS.EF;
using companyZITS.EF.Data;
using companyZITS.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Collections.Generic;
using System.Linq.Expressions;
using companyZITS.Api.Dtos;

namespace companyZITS.Api.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        #region Constructor
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<HomeController> _localizer;
        public HomeController(IStringLocalizer<HomeController> localizer, IUnitOfWork unitOfWork)
        {
            _localizer = localizer;
            _unitOfWork = unitOfWork;
        }
        #endregion

        #region Get User
        private int GetUserId()
        {
            return int.Parse(User.FindFirst("uid")?.Value ?? "0");
        }
        #endregion

        [HttpGet("GetHomeSettings")]
        public IActionResult GetHomeSettings() // Sub Land Section
        {
            var setting = _unitOfWork.HomeSettings.FindAll(p => 1 == 1).FirstOrDefault();

            return Ok(setting);
        } 

        [HttpGet("GetLandSectionPhotos")]
        public async Task<IActionResult> GetLandSectionPhotos() // الاعلان الرئيسي
        {
            var LandSectionPhoto = _unitOfWork.LandSectionPhotoView.FindAll(p => 1 == 1);

            return Ok(new { result = LandSectionPhoto });  
        } 

        [HttpGet("GetBrands")]
        public async Task<IActionResult> GetBrands() // العلامات التجارية
        {
            var brands = _unitOfWork.BrandsView.FindAll(p => 1 == 1);

            return Ok(new { result = brands });
        }

        [HttpGet("GetPrograms")]
        public async Task<IActionResult> GetPrograms() // البرامج
        {
            try
            {
                var Programs = _unitOfWork.OurProgramsView.GetAll().ToList();

                if (Programs != null)
                {
                    var lst = Programs.Select(OurProgram => new
                    {
                        ProgramId = OurProgram.Id,
                        OurProgram.Name_Ar,
                        OurProgram.Name_En,
                        OurProgram.PhotoURL,
                        OurProgram.DownloadLink

                    }).ToList();

                    return Ok(new
                    {
                        result = lst,
                    });
                }
                else
                {
                    return NotFound(new { message = "No categories found." });
                }
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("GetHWWSections")]
        public async Task<IActionResult> GetHWWSections() // من نحن
        {
            try
            {
                var HWWSections = _unitOfWork.HWWSectionsView.GetAll().ToList();

                if (HWWSections != null)
                {
                    var lst = HWWSections.Select(HWWSection => new
                    {
                        HWWSectionId = HWWSection.Id,
                        HWWSection.Title_Ar,
                        HWWSection.Title_En,
                        HWWSection.Discription_Ar,
                        HWWSection.Discription_En,
                        HWWSection.PhotoURL

                    }).ToList();

                    return Ok(new
                    {
                        result = lst,
                    });
                }
                else
                {
                    return NotFound(new { message = "No categories found." });
                }
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("GetArticles")]
        public async Task<IActionResult> GetArticles() // المدونه
        {
            try
            {
                var Articles = _unitOfWork.ArticleView.GetAll().ToList();

                if (Articles != null)
                {
                    var lst = Articles.Select(Article => new
                    {
                        ArticleId = Article.Id,
                        Article.Title_Ar,
                        Article.Title_En,
                        Article.Discription_Ar,
                        Article.Discription_En,
                        Article.PhotoURL,
                        Article.InsertedDate,
                        Article.ViewsCount
                    }).ToList();

                    return Ok(new
                    {
                        result = lst,
                    });
                }
                else
                {
                    return NotFound(new { message = "No categories found." });
                }
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("GetClients")]
        public async Task<IActionResult> GetClients() // عملائنا
        {
            try
            {
                var Clients = _unitOfWork.ClientsView.GetAll().ToList();

                if (Clients != null)
                {
                    var lst = Clients.Select(Client => new
                    {
                        ClientId = Client.Id,
                        Client.Name,
                        Client.JobTitle_Ar,
                        Client.JobTitle_En,
                        Client.PhotoURL,
                        Client.PhotoTitle,
                        Client.PhotoDiscription

                    }).ToList();

                    return Ok(new
                    {
                        result = lst,
                    });
                }
                else
                {
                    return NotFound(new { message = "No categories found." });
                }
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
      
        [HttpGet("GetReviews")]
        public async Task<IActionResult> GetReviews()
        {
            try
            {
                var Reviews = _unitOfWork.ReviewsView.GetAll().ToList();

                if (Reviews != null)
                {
                    var lst = Reviews.Select(Review => new
                    {
                        ReviewId = Review.Id,
                        Review.ClientName,
                        Review.ClientAddress,
                        Review.ActivityType,
                        Review.SoftwareName,
                        Review.PhotoURL,
                        Review.PhotoTitle,
                        Review.PhotoDiscription

                    }).ToList();

                    return Ok(new
                    {
                        result = lst,
                    });
                }
                else
                {
                    return NotFound(new { message = "No categories found." });
                }
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("GetOurTeams")]
        public async Task<IActionResult> GetOurTeams() // من نحن --> فريق العمل
        {
            try
            {
                var OurTeam = _unitOfWork.OurTeamsView.GetAll().ToList();

                if (OurTeam != null)
                {
                    var lst = OurTeam.Select(OurTeam => new
                    {
                        OurTeamId = OurTeam.Id,
                        OurTeam.Name,
                        OurTeam.Title,
                        OurTeam.PhotoURL,
                        OurTeam.PhotoTitle,
                        OurTeam.PhotoDiscription

                    }).ToList();

                    return Ok(new
                    {
                        result = lst,
                    });
                }
                else
                {
                    return NotFound(new { message = "No categories found." });
                }
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
       
        [HttpGet("GetWorkingHours")]
        public async Task<IActionResult> GetWorkingHours() // تواصل معنا --> مواعيد العمل
        {
            try
            {
                var WorkHour = _unitOfWork.WorkingHoursView.GetAll().ToList();

                if (WorkHour != null)
                {
                    var lst = WorkHour.Select(WorkHour => new
                    {
                        WorkHourId = WorkHour.Id,
                        WorkHour.Day_Ar,
                        WorkHour.Day_En,
                        WorkHour.FromHour,
                        WorkHour.ToHour,
                        WorkHour.PhotoURL,
                        WorkHour.PhotoTitle,
                        WorkHour.PhotoDiscription

                    }).ToList();

                    return Ok(new
                    {
                        result = lst,
                    });
                }
                else
                {
                    return NotFound(new { message = "No categories found." });
                }
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("GetCategories")]
        public async Task<IActionResult> GetCategories([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.CategorySM sm) 
        {
            Expression<Func<CategoriesView, bool>> criteria = c =>
                (string.IsNullOrEmpty(filterParams.SearchValue) ||
                 c.Name_Ar.Contains(filterParams.SearchValue) ||
                 c.Name_EN.Contains(filterParams.SearchValue))
                &&
                (sm == null || sm.Id == null || c.Id == sm.Id);

            var products = _unitOfWork.ProductsView.GetAll().Select(p => new { p.Id, p.CategoryId, p.Name_Ar, p.Name_En }).ToList();

            var categoriesQuery = _unitOfWork.CategoriesView
                .FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

            var totalCount = categoriesQuery.Count();

            var pagedCategories = categoriesQuery
                .Skip((filterParams.PageNumber - 1) * filterParams.PageSize)
                .Take(filterParams.PageSize)
                .ToList();

            var result = pagedCategories.Select(c => new
            {
                c.Id,
                c.RowNo,
                c.Name_Ar,
                c.Name_EN,
                c.PhotoURL,
                c.PhotoTitle,
                c.PhotoDiscription,
                c.IsInTop5,
                c.InsertedDate,
                c.InsertedUserId,
                c.InsertedUserName,
                c.LastModifiedUserId,
                c.LastModifiedUserName,
                c.LastModifiedDate,
                Products = products.Where(p => p.CategoryId == c.Id).ToList()
            }).ToList();

            var totalPages = (int)Math.Ceiling(totalCount / (double)filterParams.PageSize);

            return Ok(new
            {
                items = result,
                itemsCount = totalCount,
                totalPages = totalPages
            });
        }

        [HttpGet("GetCategory/{id}")]
        public async Task<IActionResult> GetCategory(int id) 
        {
            var category = await _unitOfWork.CategoriesView.FindAsync(c => c.Id == id);
            if (category == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }

            // Get the products and their favorites in a single query
            var productsWithFavorites = await _unitOfWork.ProductsView.GetAllQuery()
                .Where(p => p.CategoryId == id)
                .Select(p => new FavoriteProductDto
                {
                    Id = p.Id,
                    RowNo = p.RowNo,
                    Name_Ar = p.Name_Ar,
                    Name_En = p.Name_En,
                    Specfication_Ar = p.Specfication_Ar,
                    Specfication_En = p.Specfication_En,
                    BrandId = p.BrandId,
                    BrandName_Ar = p.BrandName_Ar,
                    BrandName_En = p.BrandName_En,
                    CategoryId = p.CategoryId,
                    CategoryName_Ar = p.CategoryName_Ar,
                    CategoryName_En = p.CategoryName_En,
                    StatusId = p.StatusId,
                    ProductStatusName_Ar = p.ProductStatusName_Ar,
                    ProductStatusName_En = p.ProductStatusName_En,
                    ModelName = p.ModelName,
                    CountryId = p.CountryId,
                    CountryName_Ar = p.CountryName_Ar,
                    CountryName_En = p.CountryName_En,
                    OldPrice = p.OldPrice,
                    NewPrice = p.NewPrice,
                    IsOffer = p.IsOffer,
                    IsBestSeller = p.IsBestSeller,
                    IsNewArrival = p.IsNewArrival,
                    InsertedDate = p.InsertedDate,
                    InsertedUserName = p.InsertedUserName,
                    LastModifiedUserId = p.LastModifiedUserId,
                    LastModifiedUserName = p.LastModifiedUserName,
                    LastModifiedDate = p.LastModifiedDate,
                    PhotoURL = p.PhotoURL,
                    PhotoTitle = p.PhotoTitle,
                    PhotoDiscription = p.PhotoDiscription,
                    IsFavorite = _unitOfWork.UPFavorites
                        .GetAllQuery()
                        .Any(f => f.UserId == GetUserId() && f.ProductId == p.Id)
                })
                .ToListAsync();

            return Ok(productsWithFavorites);
        }

        [HttpGet("GetProducts")]
        public async Task<IActionResult> GetProducts() // المتجر --> المنتجات
        {

            var lst = await _unitOfWork.ProductsView.GetAllQuery().Where(p => p.IsOffer == true).Take(10).ToListAsync();
            return Ok(lst);
        }

        [HttpGet("GetAllNewArrivalProducts")]
        public async Task<IActionResult> GetAllNewArrivalProducts() // عروض اليوم
        {
            try
            {
                var categories = _unitOfWork.CategoriesView.GetAll().ToList();

                if (categories.Any())
                {
                    var products = _unitOfWork.ProductsView.GetAll()
                                .Where(p => p.IsNewArrival == true)
                                .ToList();

                    return Ok(new
                    {
                        result = products,
                    });
                }
                else
                {
                    return NotFound(new { message = "No categories found." });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("GetAllOfferProducts")]
        public async Task<IActionResult> GetAllOfferProducts() // الأصناف المميزة
        {
            try
            {
                var categories = _unitOfWork.CategoriesView.GetAll().ToList();

                if (categories.Any()) 
                {
                    var products = _unitOfWork.ProductsView.GetAll()
                                .Where(p => categories.Any(c => c.Id == p.CategoryId) && p.IsOffer == true)
                                .ToList();

                    return Ok(new
                    {
                        result = products, 
                    });
                }
                else
                {
                    return NotFound(new { message = "No categories found." });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message }); 
            }
        }

        [HttpGet("GetAllBestSellerProducts")]
        public async Task<IActionResult> GetAllBestSellerProducts() // الاكثر مبيعا
        {
            try
            {
                var categories = _unitOfWork.CategoriesView.GetAll().ToList();

                if (categories.Any()) 
                {
                    var products = _unitOfWork.ProductsView.GetAll()
                                .Where(p => categories.Any(c => c.Id == p.CategoryId) && p.IsBestSeller == true)
                                .ToList();

                    return Ok(new
                    {
                        result = products, 
                    });
                }
                else
                {
                    return NotFound(new { message = "No categories found." });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message }); 
            }
        }

        [HttpGet("GetAllCurrentServices")]
        public async Task<IActionResult> GetAllCurrentServices() // خدماتنا الحصرية
        {
            try
            {
                var currentServices = _unitOfWork.CurrentServicesView.GetAll().ToList();
                if (currentServices != null)
                {
                    var lst = currentServices.Select(CurrentServices => new
                    {
                        CurrentServices.Title_Ar ,
                        CurrentServices.Title_En ,
                        CurrentServices.SubTitle_Ar ,
                        CurrentServices.SubTitle_En ,
                        CurrentServices.IconUrl,
                        CurrentServices.Url
                    }).ToList();

                    return Ok(new
                    {
                        Result = lst
                    });
                }
                else
                {
                    return NotFound(new { message = "No categories found." });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("GetAllPackages")]
        public async Task<IActionResult> GetAllPackages() 
        {
            var Packages = _unitOfWork.PackagesView.GetAll().ToList();
            if (Packages != null)
            {
                var lst = Packages.Select(Package => new
                {
                    Package.Id,
                    Package.Name_Ar,
                    Package.Name_En,
                    Package.Description_Ar,
                    Package.Description_En,
                    Package.ImageURL,
                    Package.Discount,
                    Package.TotalBeforeDiscount,
                    Package.Final,
                    Package.IsValid,
                }).ToList();

                return Ok(new
                {
                    Result = lst
                });
            }
            else
            {
                return NotFound(new { message = "No categories found." });
            }
        }

        [HttpGet("GetAllPackageDetails")]
        public async Task<IActionResult> GetAllPackageDetails([FromQuery] Core.SearchModels.PackageDetailsHomeSM sm) 
        {
            if (sm.PackageId== null ||sm.PackageId == 0) {
                return BadRequest(new { message = "Please Enter Id Of Package." });
            }
            Expression<Func<PackageDetailView, bool>> criteria = c => (sm == null || sm.PackageId == null || c.PackageId == sm.PackageId);
           
            var packageDetails = _unitOfWork.PackageDetailView.FindAll(criteria);

            if (packageDetails != null)
            {
                var lst = packageDetails.Select(packageDetails => new
                {
                    packageDetails.Id,
                    packageDetails.RowNo,
                    packageDetails.PackageId,
                    packageDetails.ProductId,
                    packageDetails.PackageName_Ar,
                    packageDetails.PackageName_En,
                    packageDetails.ProductName_Ar,
                    packageDetails.ProductName_En,
                    packageDetails.ProductStandardPrice,
                    packageDetails.ProductPackagePrice,
                    packageDetails.Quantity,
                    packageDetails.Discount,
                    packageDetails.Total,
                    packageDetails.PriceDiff,
                    packageDetails.ImageURL,
                }).ToList();

                return Ok(new
                {
                    Result = lst
                });
            }
            else
            {
                return NotFound(new { message = "No categories found." });
            }
        }
    }
}