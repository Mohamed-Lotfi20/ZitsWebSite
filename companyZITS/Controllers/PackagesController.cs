using companyZITS.Core.IRepositories;
using companyZITS.Core;
using companyZITS.Services.IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.AspNetCore.Authorization;
using companyZITS.Core.Models;
using companyZITS.Core.ModelDto;
using System.Linq.Expressions;
using companyZITS.Core.SearchModels;

namespace companyZITS.Api.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class PackagesController : ControllerBase
    {
        int MenuId = 9;

        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageService _imageService;
        private readonly IAuthService _authService;
        private readonly IStringLocalizer<PackagesController> _localizer;

        public PackagesController(IStringLocalizer<PackagesController> localizer, IUnitOfWork unitOfWork, IImageService imageService, IAuthService authService)
        {
            _localizer = localizer;
            _unitOfWork = unitOfWork;
            _imageService = imageService;
            _authService = authService;
        }

        #region Get User
        private int GetUserTypeId()
        {
            return int.Parse(User.FindFirst("userTypeId")?.Value ?? "0");
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirst("uid")?.Value ?? "0");
        }
        #endregion

        #region Packages
        [HttpGet("GetAllPackages")]
        public IActionResult GetAllPackages([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.PackageSM sm)
        {
            try
            {
                Expression<Func<PackagesView, bool>> criteria = c => (
                    (string.IsNullOrEmpty(filterParams.SearchValue) ||
                     c.Name_Ar.Contains(filterParams.SearchValue) ||
                     c.Name_En.Contains(filterParams.SearchValue))
                    &&
                    (sm == null || sm.Id == null || c.Id == sm.Id)
                );

                var _list = _unitOfWork.PackagesView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<PackagesView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

                return Ok(new { items = list, itemsCount = list.TotalCount, totalPages = list.TotalPages });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while processing the request.", details = ex.Message });
            }
        }

        [HttpGet("GetPackage/{id}")]
        public async Task<IActionResult> GetPackage(int id)
        {
            try
            {
                var Package = await _unitOfWork.PackagesView.FindAsync(c => c.Id == id);
                if (Package != null)
                {
                    return Ok(new { result = Package, rank = Package.RowNo, totalCount = await _unitOfWork.PackagesView.CountAsync() });
                }
                else
                {
                    return NotFound(new { message = _localizer.GetString("notFoundRow").Value });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        #region Post
        [HttpPost("InsertPackage")]
        public async Task<IActionResult> InsertPackage([FromBody] Dtos.PackageMainDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { message = _localizer.GetString("completeData").Value });
            }
            try
            {
                #region Check Role 
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole").Value });
                }
                #endregion

                var Package = new Package()
                {

                    Name_Ar = dto.Name_Ar,
                    Name_En = dto.Name_En,
                    Description_Ar = dto.Description_Ar,
                    Description_En = dto.Description_En,
                    ImageURL=dto?.ImageURL?.Base64String,
                    Discount = dto.Discount,
                    IsValid=dto.IsValid,

                };

                if (_imageService.IsBase64(dto.ImageURL.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    Package.ImageURL = _imageService.Upload(imgName, dto.ImageURL.Base64String, "PackagePhotos");
                }

                var packageMain = await _unitOfWork.Packages.AddAsync(Package);
                int x = _unitOfWork.Complete();

                int count = await _unitOfWork.PackagesView.CountAsync();


                return Ok(new
                {              
                    result = Package,
                    message = _localizer.GetString("added_successfully").Value,
                    rank = count,
                    totalCount = count
                });

            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        #endregion

        #region Put
        [HttpPut("UpdatePackage/{id}")]
        public async Task<IActionResult>UpdatePackage(int id, [FromBody] Dtos.PackageMainPutDTO dto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                    {
                        return BadRequest(new { message = _localizer.GetString("checkRole") });
                    }

                    var user = _unitOfWork.Users.GetById(GetUserId());
                    if (user == null)
                    {
                        return BadRequest();
                    }

                    var package = _unitOfWork.Packages.Find(p => p.Id == id && p.IsDeleted != true);

                    if (package != null)
                    {
                        package.Name_Ar = dto.Name_Ar;
                        package.Name_En = dto.Name_En;
                        package.Description_Ar = dto.Description_Ar;
                        package.Description_En = dto.Description_En;
                        package.Discount = dto.Discount;
                        package.IsValid = dto.IsValid;

                        var Result = _unitOfWork.Packages.Update(package);
                        _unitOfWork.Complete();

                        var Addedpackage = _unitOfWork.PackagesView.Find(c => c.Id == package.Id);

                        return Ok(new
                        {
                            result = Addedpackage,
                            message = _localizer.GetString("updatedSuccessfully").ToString(),
                            rank = Addedpackage.RowNo,
                            totalCount = await _unitOfWork.PackagesView.CountAsync()
                        });
                    }
                    else
                    {
                        return NotFound(new { Message = _localizer.GetString("notFoundRow").Value });
                    }


                }
                catch (Exception ex)
                {
                    return BadRequest(new { message = ex.Message });
                }
            }
            else
            {
                return BadRequest(new { message = _localizer.GetString("completeData").Value });
            }
            
        }
        #endregion

        #region Delate
        [HttpDelete("DeletePackage/{id}")]
        public IActionResult DeletePackage(int id)
        {

            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var _Package = _unitOfWork.Packages.Find(c => c.Id == id && c.IsDeleted != true);
            if (_Package == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow").Value });
            }
            try
            {             
                _Package.IsDeleted = true;
                _Package.IsValid = false;

                _unitOfWork.Packages.Update(_Package);
                _unitOfWork.Complete();

                #region Delete Details which related by package
                var packageDetails = _unitOfWork.PackageDetails.FindAll(p => p.PackageId == _Package.Id).ToList();
                foreach (var pac in packageDetails)
                {
                    pac.IsDeleted = true;
                    _unitOfWork.PackageDetails.Update(pac);
                    _unitOfWork.Complete();
                }

                #endregion
            }

            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData").Value });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully").Value });
        }
        #endregion

        #region Update Photo
        [HttpPut("UpdatePhoto/{id}")]
        public IActionResult UpdatePhoto(int id, [FromBody] Dtos.Base64Dto dto)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }
                var obj = _unitOfWork.Packages.Find(c => c.Id == id && c.IsDeleted != true);

                if (obj == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow").Value });

                obj.ImageURL = dto.Base64String;

                if (_imageService.IsBase64(dto.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    obj.ImageURL = _imageService.Upload(imgName, dto.Base64String, "PackagePhotos");
                }
                else
                {
                    return BadRequest(new { message = _localizer.GetString("makeSureFromBaseString") });

                }

                _unitOfWork.Packages.Update(obj);
                _unitOfWork.Complete();

                return Ok(obj);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        #endregion

        #region Delete Photo
        [HttpDelete("DeletePhoto/{id}")]
        public IActionResult DeletePhoto(int id)
        {

            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var _package = _unitOfWork.Packages.Find(c => c.Id == id && c.IsDeleted != true);
            if (_package == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow").Value });
            }
            try
            {

                var PhotoURL = _package.ImageURL;
                _package.ImageURL = null;

                _unitOfWork.Packages.Update(_package);
                _unitOfWork.Complete();

                _imageService.DeleteFile(PhotoURL);
                _unitOfWork.Complete();

            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData").Value });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully").Value });
        }
        #endregion

        #endregion

        #region Package Details

        #region Get All
        [HttpGet("GetAllPackageDetails")]
        public IActionResult GetAllPackageDetails([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.PackageDetailsSM sm)
        {
            try
            {
                Expression<Func<PackageDetailView, bool>> criteria = c => (
                    (string.IsNullOrEmpty(filterParams.SearchValue) ||
                     c.ProductName_Ar.Contains(filterParams.SearchValue) ||
                     c.ProductName_En.Contains(filterParams.SearchValue) ||
                     c.PackageName_Ar.Contains(filterParams.SearchValue) ||
                     c.PackageName_En.Contains(filterParams.SearchValue) )
                    &&
                    (sm == null || sm.Id == null || c.Id == sm.Id) 
                    &&
                    (sm == null || sm.PackageId == null || c.PackageId == sm.PackageId )
                );

                var _list = _unitOfWork.PackageDetailView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<PackageDetailView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

                return Ok(new { items = list, itemsCount = list.TotalCount, totalPages = list.TotalPages });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while processing the request.", details = ex.Message });
            }
        }
        #endregion

        #region GetPackageDetail
        [HttpGet("GetPackageDetail/{id}")]
        public async Task<IActionResult> GetPackageDetails(int id)
        {
            try
            {
                var PackageDetails = await _unitOfWork.PackageDetailView.FindAsync(c => c.Id == id);
                if (PackageDetails != null)
                {
                    return Ok(new { result = PackageDetails, rank = PackageDetails.RowNo, totalCount = await _unitOfWork.PackagesView.CountAsync() });
                }
                else
                {
                    return NotFound(new { message = _localizer.GetString("notFoundRow").Value });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        #endregion

        #region Post
        [HttpPost("InsertPackageDetail")]
        public async Task<IActionResult> InsertPackageDetail([FromBody] Dtos.PackageDetailsDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { message = _localizer.GetString("completeData").Value });
            }
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole").Value });
                }

                var obj = new PackageDetail()
                {
                    PackageId = dto.PackageId,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    IsDeleted = false,
                };
                if(_unitOfWork.PackageDetails.Any(p => p.ProductId == dto.ProductId && p.PackageId == dto.PackageId))
                {
                    return BadRequest(new { message = "This Package Details Already Exist" });
                }
                var packageMain = await _unitOfWork.PackageDetails.AddAsync(obj);
                _unitOfWork.Complete();

               int count = await _unitOfWork.PackageDetailView.CountAsync();
                return Ok(new
                {
                    result = obj,
                    message = _localizer.GetString("added_successfully").Value,
                    rank = count,
                    totalCount = count
                });

            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        #endregion

        #region Put
        [HttpPut("UpdatePackageDetail/{id}")]
        public async Task<IActionResult> UpdatePackageDetail(int id, [FromBody] Dtos.PackageDetailsDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { message = _localizer.GetString("checkRole").Value });
            }
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }
                var user = _unitOfWork.Users.GetById(GetUserId());
                if (user == null)
                {
                    return BadRequest();
                }

                var packageDetails = _unitOfWork.PackageDetails.Find(p => p.Id == id && p.IsDeleted != true);           

                if (packageDetails != null)
                {
                    packageDetails.PackageId = dto.PackageId;
                    packageDetails.ProductId = dto.ProductId;
                    packageDetails.Quantity = dto.Quantity;
                    packageDetails.IsDeleted = false;
                }

                var Result = _unitOfWork.PackageDetails.Update(packageDetails);
                _unitOfWork.Complete();

                var AddedpackageDetails = _unitOfWork.PackageDetailView.Find(c => c.Id == packageDetails.Id);


                return Ok(new
                {
                    result = AddedpackageDetails,
                    message = _localizer.GetString("updatedSuccessfully").ToString(),
                    rank = AddedpackageDetails.RowNo,
                    totalCount = await _unitOfWork.PackagesView.CountAsync()
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        #endregion

        #region delete
        [HttpDelete("DeletePackageDetail/{id}")]
        public async Task<IActionResult> DeletePackageDetail(int id)
        {
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var user = _unitOfWork.Users.GetById(GetUserId());
            if (user == null)
            {
                return BadRequest();
            }

            var packageDetails = _unitOfWork.PackageDetails.Find(p => p.Id == id && p.IsDeleted != true);





            if (packageDetails == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow").Value });

            }

            try
            {
                packageDetails.IsDeleted = true;
                _unitOfWork.PackageDetails.Update(packageDetails);
                _unitOfWork.Complete();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData").Value });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully").Value });
        }
        #endregion
        #endregion
    }
}