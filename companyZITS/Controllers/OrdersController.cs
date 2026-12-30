using companyZITS.Core.ModelDto;
using companyZITS.Core.Helpers;
using companyZITS.Core;
using companyZITS.Core.IRepositories;
using companyZITS.Core.Models;
using companyZITS.EF.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;
using companyZITS.Core.SearchModels;
using companyZITS.Api.Dtos;

namespace companyZITS.Api.Controllers
{

    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        int MenuId = 6;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthService _authService;
        private readonly IStringLocalizer<OrdersController> _localizer;
        Random random = new Random();

        public OrdersController(IStringLocalizer<OrdersController> localizer, IUnitOfWork unitOfWork, IAuthService authService)
        {
            _localizer = localizer;
            _unitOfWork = unitOfWork;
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
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.OrderSM sm)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }


                Expression<Func<OrdersView, bool>> criteria = c => (
                                                     (string.IsNullOrEmpty(filterParams.SearchValue)
                                                     || c.FullName.Contains(filterParams.SearchValue) ||
                                                     c.Status_En.Contains(filterParams.SearchValue) ||
                                                     c.Status_Ar.Contains(filterParams.SearchValue))
                                                     && (sm == null || sm.UserId == null || c.UserId == sm.UserId)
                                                     && (sm == null || sm.OrderStutusId == null || c.OrderStutusId == sm.OrderStutusId));

                var _list = _unitOfWork.OrdersView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<OrdersView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

                return Ok(new { items = list, itemsCount = list.TotalCount, list.TotalPages });
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
            ;
        }

        [HttpGet("GetMyOrders")]
        public IActionResult GetMyOrders([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.MyOrderSM sm)
        {
            try
            {

                Expression<Func<OrdersView, bool>> criteria = c => (
                                                     (string.IsNullOrEmpty(filterParams.SearchValue)
                                                     || c.FullName.Contains(filterParams.SearchValue) ||
                                                     c.Status_En.Contains(filterParams.SearchValue) ||
                                                     c.Status_Ar.Contains(filterParams.SearchValue))
                                                     && (sm == null || sm.OrderStutusId == null || c.OrderStutusId == sm.OrderStutusId)
                                                     && (c.UserId == GetUserId())
                                                     );

                var _list = _unitOfWork.OrdersView.FindAllQuery(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<OrdersView>.Create(_list, filterParams.PageNumber, filterParams.PageSize);

                return Ok(new { items = list, itemsCount = list.TotalCount, list.TotalPages });
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
            ;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var checkUserOwner = await _unitOfWork.Orders.AnyAsync(o => o.UserId == GetUserId());
                if (!checkUserOwner)
                {
                    if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.read, GetUserTypeId()))
                    {
                        return BadRequest(new { message = _localizer.GetString("checkRole") });
                    }
                }

                var order = await _unitOfWork.OrdersView.FindAsync(c => c.Id == id && c.UserId == GetUserId());
                if (order != null)
                {
                    return Ok(new { result = order, rank = order.RowNo, totalCount = 1 });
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

        [HttpGet("GetOrderDetails/{orderId}")]
        public async Task<IActionResult> GetOrderDetails(int orderId)
        {
            try
            {
                var checkUserOwner = await _unitOfWork.Orders.AnyAsync(o => o.UserId == GetUserId());
            


                if (!checkUserOwner && GetUserTypeId()!=2)
                {
                   
                        return BadRequest(new { message = _localizer.GetString("checkRole") });
                   
                }

                var OrderDetails = await _unitOfWork.OrderDetailsView.FindAllAsync(c => c.OrderId == orderId && c.UserId == GetUserId());
                if (OrderDetails != null)
                {
                    return Ok(new { result = OrderDetails, totalCount = await _unitOfWork.OrderDetails.CountAsync() });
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
        private void DeleteCartItem()
        {

            var _UserCartItems = _unitOfWork.UserCartItems.FindAll(c => c.UserId == GetUserId());

            _unitOfWork.UserCartItems.DeleteRange(_UserCartItems);
            _unitOfWork.Complete();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] OrdersDTO dto)
        {
            int userId = GetUserId();

            if (dto == null || userId == null)
            {
                return BadRequest(new { message = "Invalid data." });
            }

            var isPhoneVerfied = await _unitOfWork.PhoneVerifications.FindAsync(p => p.Phone == dto.ClientPhone && p.IsVerified == true && p.UserId == userId);
            if (isPhoneVerfied == null)
            {
                return BadRequest(new { message = _localizer.GetString("phoneNumberHasNotVerified").Value });
            }
            try
            {
                var cartItems = _unitOfWork.UserCartItemsView.GetAll()
                .Where(uci => uci.UserId == userId)
                .ToList();

                foreach (var item in cartItems)
                {
                    if (item?.IsDeleted ?? false)
                    {
                        var userLanguages = Request.Headers["Accept-Language"].ToString();
                        bool isArabic = string.IsNullOrEmpty(userLanguages) || userLanguages.Contains("ar");
                        if (item.PackageId != null)
                        {

                            var Name = isArabic ? item.PackageName_Ar : item.PackageName_En;

                            //return BadRequest(new { message = $"This Package with Id {item.PackageName_Ar} Not Available" });
                            return BadRequest(new { message = $"{Name} :" + _localizer.GetString("notAvailableNow") });

                        }
                        else
                        {
                            var Name = isArabic ? item.Name_Ar : item.Name_En;

                            return BadRequest(new { message = $"{Name} :" + _localizer.GetString("notAvailableNow") });
                        }

                    }
                }

                if (cartItems.Count == 0)
                {
                    return NotFound(new { message = _localizer.GetString("userCartIsEmpry") });
                }
                var totalAmount = cartItems.Sum(uci => uci.Total);

                int orderCode = random.Next(1000000, 999999999);

                var _Order = new Order
                {
                    UserId = userId,
                    OrderStutusId = 3,
                    OrderDate = dto.OrderDate,
                    GovernmentId = dto.GovernmentId,
                    CityId = dto.CityId,
                    Address = dto.Address,
                    ClientPhone = dto.ClientPhone,
                    Discount = dto.Discount,
                    DeliveryDate = dto.DeliveryDate,
                    Notes = dto.Notes,
                    TotalAmount = totalAmount,
                    OrderCode = orderCode
                };
                await _unitOfWork.Orders.AddAsync(_Order);
                _unitOfWork.Complete();

                foreach (var item in cartItems)
                {
                    var det = new OrderDetail()
                    {
                        ProductId = item?.ProductId,
                        PackageId = item?.PackageId,
                        OrderId = _Order.Id,
                        Quantity = item.Quantity,
                        UnitPrice = item.ProductPrice ?? item.PackagePrice,
                        TotalPrice = item.Quantity * (item.ProductPrice ?? item.PackagePrice),

                    };
                    await _unitOfWork.OrderDetails.AddAsync(det);

                }

                _unitOfWork.Complete();

                try
                {
                    DeleteCartItem();
                }
                catch
                {
                    return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData") });
                }


                var AddedOrder = _unitOfWork.OrdersView.Find(c => c.Id == _Order.Id);
                var totalCount = await _unitOfWork.OrdersView.CountAsync();

                {
                    return Ok(new
                    {
                        result = _Order,
                        rank = AddedOrder.RowNo,
                        TotalCount = totalCount
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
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
            var _Order = _unitOfWork.Orders.Find(c => c.Id == id);
            if (_Order == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {
                _unitOfWork.Orders.Delete(_Order);
                _unitOfWork.Complete();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData") });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully") });
        }
        [Authorize]
        [HttpPost("CancelOrder")]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(
                    GetUserId(),
                    MenuId,
                    Core.Consts.ActionTypes.read,
                    GetUserTypeId()))
                {
                    return BadRequest(new
                    {
                        message = _localizer.GetString("checkRole")
                    });
                }

                var order = await _unitOfWork.Orders.FindAsync(
                    o => o.Id == orderId && o.OrderStutusId == 3
                );

                if (order == null)
                {
                    return BadRequest(new
                    {
                        message = _localizer.GetString("OrderNotFound").Value
                    });
                }
                var payment = await _unitOfWork.Payments.FindAsync(p => p.OrderId == orderId);
                if (payment != null)
                {
                    payment.PaymentStatusId = 3;
                    _unitOfWork.Payments.Update(payment);
                }
                order.OrderStutusId = 2;


                _unitOfWork.Orders.Update(order);
                _unitOfWork.Complete();


                return Ok(new
                {
                    message = "Order cancelled successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message
                });
            }
        }
        [Authorize]
        [HttpPost("AcceptOrder")]
        public async Task<IActionResult> AcceptOrder(int orderId)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(
                    GetUserId(),
                    MenuId,
                    Core.Consts.ActionTypes.update,
                    GetUserTypeId()))
                {
                    return BadRequest(new
                    {
                        message = _localizer.GetString("checkRole")
                    });
                }

                var order = await _unitOfWork.Orders.FindAsync(
                    o => o.Id == orderId && o.OrderStutusId == 3
                );

                if (order == null)
                {
                    return BadRequest(new
                    {
                        message = "Order not found or already accepted."
                    });
                }

                order.OrderStutusId = 6;
               

                _unitOfWork.Orders.Update(order);
                _unitOfWork.Complete();

                return Ok(new
                {
                    message = "Order accepted successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message
                });
            }
        }
        [Authorize]
        [HttpPost("CompleteOrder")]
        public async Task<IActionResult> CompleteOrder(int orderId)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(
                    GetUserId(),
                    MenuId,
                    Core.Consts.ActionTypes.update,
                    GetUserTypeId()))
                {
                    return BadRequest(new
                    {
                        message = _localizer.GetString("checkRole")
                    });
                }

                var order = await _unitOfWork.Orders.FindAsync(
                    o => o.Id == orderId && o.OrderStutusId == 6 && o.Payments.Any(p => p.PaymentStatusId == 2)

                );

                if (order == null)
                {
                    return BadRequest(new
                    {
                        message= "OrderNotFound or Already Completed"
                    });
                }

                order.OrderStutusId = 1;

                _unitOfWork.Orders.Update(order);
                _unitOfWork.Complete();

                return Ok(new
                {
                    message = "Order accepted successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message
                });
            }
        }
    }

}