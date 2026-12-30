using companyZITS.Api.Dtos;
using companyZITS.Core;
using companyZITS.Core.ModelDto;
using companyZITS.Core.Models;
using companyZITS.Core.SearchModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;

namespace companyZITS.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserCartItemsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IStringLocalizer<UserCartItemsController> _localizer;
        public UserCartItemsController(IStringLocalizer<UserCartItemsController> localizer, IUnitOfWork unitOfWork)
        {
            _localizer = localizer;
            _unitOfWork = unitOfWork;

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
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.UserCartItemSM sm)
        {
            try
            {
                int userTypeId = GetUserTypeId();

                if (userTypeId != 2)
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });

                }
                Expression<Func<UserCartItemsView, bool>> criteria = c => (
                                                     (string.IsNullOrEmpty(filterParams.SearchValue)
                                                     || c.Name_Ar.Contains(filterParams.SearchValue) ||
                                                     c.Name_En.Contains(filterParams.SearchValue) ||
                                                     c.FullName.Contains(filterParams.SearchValue) ||
                                                     c.PackageName_Ar.Contains(filterParams.SearchValue) ||
                                                     c.PackageName_En.Contains(filterParams.SearchValue))

                                                     && (sm == null || sm.Id == null || c.Id == sm.Id)
                                                     && (sm == null || sm.UserId == null || c.UserId == sm.UserId)
                                                     && (sm == null || sm.ProductId == null || c.ProductId == sm.ProductId)
                                                     && (sm == null || sm.PackageId == null || c.PackageId == sm.PackageId)
                                                   );


                var _list = _unitOfWork.UserCartItemsView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<UserCartItemsView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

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
                var UserCartItems = await _unitOfWork.UserCartItemsView.FindAsync(c => c.Id == id && c.UserId == GetUserId());
                if (UserCartItems != null)
                {
                    return Ok(new { result = UserCartItems, rank = UserCartItems.RowNo, totalCount = await _unitOfWork.UserCartItemsView.CountAsync() });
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
       
        [HttpGet("GetByUserId")]
        public async Task<IActionResult> GetByUserId()
        {
            int userId = GetUserId();

            try
            {
                var UserCartItem = await _unitOfWork.UserCartItemsView.FindAllAsync(c => c.UserId == userId);
                var totalAmount = UserCartItem.Sum(c => c.Total);

                if (UserCartItem != null)
                {
                    return Ok(new { result = UserCartItem, totalCount = UserCartItem.Count(), totalPrice = totalAmount });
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

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] UserCartItemsDTO dto)
        {
            if (dto == null)
            {
                return BadRequest(new { message = "Invalid data." });
            }

            bool isProductSelected = dto.ProductId != null;
            bool isPackageSelected = dto.PackageId != null;

            if ((isProductSelected && isPackageSelected) || (isProductSelected && isPackageSelected))
            {
                return BadRequest(new { message = _localizer.GetString("mustChooseOnlyOneOfProductOrPackage") });
            }

            int userId = GetUserId();
            var currentUser = _unitOfWork.Users.GetById(userId);

            if (currentUser == null)
            {
                return NotFound(new { message = "User not found." });
            }

            try
            {
                var existingCartItem = await _unitOfWork.UserCartItems
                    .FindAsync(c => c.UserId == currentUser.Id && c.ProductId == dto.ProductId && c.PackageId == dto.PackageId);

                if (existingCartItem != null)
                {
                    existingCartItem.Quantity += 1;

                    _unitOfWork.UserCartItems.Update(existingCartItem);
                }
                else
                {
                    var product = isProductSelected
                        ? await _unitOfWork.Products.FindAsync(p => p.Id == dto.ProductId && p.IsDeleted != true)
                        : null;

                    var package = isPackageSelected
                        ? await _unitOfWork.Packages.FindAsync(p => p.Id == dto.PackageId && p.IsDeleted != true && p.IsValid == true)
                        : null;

                    if (product == null && package == null)
                    {
                        return BadRequest(new { message = _localizer.GetString("mustChooseOnlyOneOfProductOrPackage") });
                    }


                    var newCartItem = new UserCartItem
                    {
                        UserId = currentUser.Id,
                        ProductId = dto.ProductId,
                        PackageId = dto.PackageId,
                        Quantity = 1,

                    };

                    await _unitOfWork.UserCartItems.AddAsync(newCartItem);
                    existingCartItem = newCartItem;
                }

                _unitOfWork.Complete();

                return Ok(existingCartItem);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] UpdateUserCartItemDTO dto)
        {
            int userId = GetUserId();
            var currentUser = _unitOfWork.UsersView.GetById(userId);

            if (dto == null || currentUser == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }

            bool isProductSelected = dto.ProductId != null;
            bool isPackageSelected = dto.PackageId != null;

            if ((isProductSelected && isPackageSelected) || (!isProductSelected && !isPackageSelected))
            {
                return BadRequest(new { message = _localizer.GetString("mustChooseOnlyOneOfProductOrPackage") });
            }

            try
            {
                var cartItem = _unitOfWork.UserCartItems.GetById(id);
                if (cartItem == null)
                {
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });
                }

                cartItem.ProductId = dto.ProductId;
                cartItem.PackageId = dto.PackageId;
                cartItem.Quantity = dto.Quantity;

                var product = isProductSelected
                    ? await _unitOfWork.Products.FindAsync(p => p.Id == dto.ProductId && p.IsDeleted != true)
                    : null;

                var package = isPackageSelected
                    ? await _unitOfWork.PackagesView.FindAsync(p => p.Id == dto.PackageId && p.IsValid == true)
                    : null;

                if (product == null && package == null)
                {
                    return BadRequest(new { message = _localizer.GetString("mustChooseOnlyOneOfProductOrPackage") });
                }

                var price = product?.NewPrice ?? package?.Final;

                if (price == null)
                {
                    return BadRequest(new { message = _localizer.GetString("invalidPrice") });
                }

                _unitOfWork.UserCartItems.Update(cartItem);
                _unitOfWork.Complete();

                return Ok(cartItem);
            }
            catch (Exception ex)
            {
                if (ex.InnerException?.ToString().Contains("Cannot insert duplicate key in object") == true)
                {
                    return BadRequest(new { message = _localizer.GetString("alreadyExists") });
                }

                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var userCartItems = _unitOfWork.UserCartItems.Find(c => c.Id == id && c.UserId == GetUserId());
            if (userCartItems == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {
                _unitOfWork.UserCartItems.Delete(userCartItems);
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
