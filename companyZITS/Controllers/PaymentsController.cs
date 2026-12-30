using companyZITS.Api.Dtos;
using companyZITS.Core;
using companyZITS.Core.Helpers;
using companyZITS.Core.IRepositories;
using companyZITS.Core.ModelDto;
using companyZITS.Core.Models;
using companyZITS.Core.SearchModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;

namespace companyZITS.Api.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        int MenuId = 19;

        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<PaymentsController> _localizer;
        private readonly IAuthService _authService;

        public PaymentsController(IStringLocalizer<PaymentsController> localizer, IUnitOfWork unitOfWork, IAuthService authService)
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
        public IActionResult Get([FromQuery] FilterParams filterParams, [FromQuery] Core.SearchModels.PaymentSM sm)
        {
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole").Value });
            }
            try
            {
                Expression<Func<PaymentsView, bool>> criteria = c => (
                                                     (string.IsNullOrEmpty(filterParams.SearchValue)
                                                     || c.PaymentMethod_Ar.Contains(filterParams.SearchValue) ||
                                                     c.PaymentMethod_En.Contains(filterParams.SearchValue) ||
                                                     c.FullName.Contains(filterParams.SearchValue) ||
                                                     c.Status_Ar.Contains(filterParams.SearchValue) ||
                                                     c.Status_En.Contains(filterParams.SearchValue) ||
                                                     c.TransactionID.Contains(filterParams.SearchValue))
                                                     && (sm == null || sm.Id == null || c.Id == sm.Id)
                                                     && (sm == null || sm.OrderId == null || c.OrderId == sm.OrderId)
                                                     && (sm == null || sm.PaymentStatusId == null || c.PaymentStatusId == sm.PaymentStatusId)
                                                     && (sm == null || sm.PaymentMethodId == null || c.PaymentMethodId == sm.PaymentMethodId));

                var _list = _unitOfWork.PaymentsView.FindAll(criteria, null, null, filterParams.SortField, filterParams.SortDirection);

                var list = PagedList<PaymentsView>.Create(_list.AsQueryable(), filterParams.PageNumber, filterParams.PageSize);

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
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole").Value });
            }
            try
            {
                var payments = await _unitOfWork.PaymentsView.FindAsync(c => c.Id == id);
                if (payments != null)
                {
                    return Ok(new { result = payments, rank = payments.RowNo, totalCount = await _unitOfWork.PaymentsView.CountAsync() });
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
        public async Task<IActionResult> Post([FromBody] PaymentDTO dto)
        {
            if (dto == null)
            {
                return BadRequest(new { message = "Invalid data." });
            }

            try
            {
                var Payment = new Payment
                {
                    PaymentStatusId = dto.PaymentStatusId,
                    PaymentMethodId = dto.PaymentMethodId,
                    OrderId = dto.OrderId,
                    PaymentDate = DateTime.UtcNow.GetLocalDateTime(),
                    Amount = dto.Amount,
                    TransactionID = dto.TransactionID,
                };

                await _unitOfWork.Payments.AddAsync(Payment);
                _unitOfWork.Complete();


                var AddedPayment = _unitOfWork.PaymentsView.Find(c => c.Id == Payment.Id);
                {
                    return Ok(new
                    {
                        result = Payment,
                        rank = AddedPayment.RowNo,
                        totalCount = _unitOfWork.PaymentsView.CountAsync()
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] PaymentDTO dto)
        {
            try
            {
                if (dto == null)
                {
                    return NotFound(new { message = _localizer.GetString("notFoundRow").Value });
                }

                var Payment = _unitOfWork.Payments.GetById(id);
                if (Payment == null)
                    return NotFound(new { message = _localizer.GetString("notFoundRow").Value });


                Payment.PaymentStatusId = dto.PaymentStatusId;
                Payment.PaymentMethodId = dto.PaymentMethodId;
                Payment.OrderId = dto.OrderId;
                Payment.PaymentDate = DateTime.Now.GetLocalDateTime();
                Payment.Amount = dto.Amount;
                Payment.TransactionID = dto.TransactionID;


                _unitOfWork.Payments.Update(Payment);
                _unitOfWork.Complete();

                var AddedPayment = _unitOfWork.PaymentsView.Find(c => c.Id == Payment.Id);
                {
                    return Ok(new
                    {
                        result = Payment,
                        rank = AddedPayment.RowNo,
                        totalCount =await _unitOfWork.PaymentsView.CountAsync()
                    });
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException.ToString().Contains("Cannot insert duplicate key in object"))
                    return BadRequest(new { message = _localizer.GetString("alreadyExists").Value });
                return BadRequest(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole").Value });
            }

            var Payments = _unitOfWork.Payments.Find(c => c.Id == id);
            if (Payments == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow").Value });
            }
            try
            {
                _unitOfWork.Payments.Delete(Payments);
                _unitOfWork.Complete();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData").Value });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully").Value });
        }
        [Authorize]
        [HttpPost("CompletePayment")]
        public async Task<IActionResult> CompletePayment(int paymentId)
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
                        message = _localizer.GetString("checkRole").Value
                    });
                }

                var payment = await _unitOfWork.Payments.FindAsync(
                    p => p.Id == paymentId && p.PaymentStatusId != 2
                );

                if (payment == null)
                {
                    return NotFound(new
                    {
                        message = "Payment not found or already completed."
                    });
                }

                payment.PaymentStatusId = 2;
                payment.PaymentDate = DateTime.Now.GetLocalDateTime();

                _unitOfWork.Payments.Update(payment);
                _unitOfWork.Complete();

                return Ok(new
                {
                    message = "Payment completed successfully",
                    result = payment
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
