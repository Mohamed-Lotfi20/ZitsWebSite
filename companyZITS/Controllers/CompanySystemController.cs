using companyZITS.Core;
using companyZITS.Core.CSModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace companyZITS.Api.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class CompanySystemController : ControllerBase
    {
        private readonly IUnitOfWorkSystem _unitOfWork;
        private readonly IUnitOfWork _unit;

        private readonly IStringLocalizer<CompanySystemController> _localizer;

        public CompanySystemController(IStringLocalizer<CompanySystemController> localizer, IUnitOfWork unit, IUnitOfWorkSystem unitOfWork)
        {
            _localizer = localizer;
            _unitOfWork = unitOfWork;
            _unit = unit;
        }
        private int GetUserTypeId()
        {
            return int.Parse(User.FindFirst("userTypeId")?.Value ?? "0");
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirst("uid")?.Value ?? "0");
        }

        [HttpGet("{Serial}")]
        public async Task<IActionResult> Get(string Serial)
        {
            try
            {
                int userId = GetUserId();
                var user = await _unit.Users.GetByIdAsync(userId);
                var customer = await _unitOfWork.Customers.FindAsync(c => c.KeySystem == user.KeySystem);

                if (customer == null)
                {
                    return NotFound(new { message = _localizer.GetString("Customer not found.") });
                }

                var bill = await _unitOfWork.View_OrdersBills.FindAsync(c => c.Serial == Serial);

                if (bill == null)
                {
                    return NotFound(new { message = _localizer.GetString("No client bills found.") });
                }

                if (customer.Id != bill.ClientId)
                {
                    return NotFound(new { message = _localizer.GetString("This customer is not the invoice owner.") });
                }

                var clientBill = new
                {
                    bill,

                    Details = _unitOfWork.View_BillDetails.GetAllQuery()
                        .Where(s => s.BillId == bill.Id)
                        .Select(d => new
                        {
                            d.Id,
                            d.Name,
                            d.BillId,
                            d.OrderId,
                            d.Quantity,
                            d.Notes,
                            d.Specs,
                            d.UnitName,
                            d.Total,
                            d.Price
                        })
                        .OrderBy(x => x.Id)
                        .ToList()
                };

                return Ok(new { result = clientBill });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("GetClientBills")]
        public async Task<IActionResult> GetClientBills()
        {
            try
            {
                int userId = GetUserId();
                var User = await _unit.Users.GetByIdAsync(userId);
                var customer = await _unitOfWork.Customers.FindAsync(c => c.KeySystem == User.KeySystem);
                var ClientBills = _unitOfWork.View_Bills.GetAll().Where(c => c.ClientId == customer.Id).ToList();

                if (ClientBills != null)
                {

                    return Ok(new
                    {
                        result = ClientBills,
                    });
                }
                else
                {
                    return NotFound(new { message = _localizer.GetString("NoClientBillsfound.") });
                }
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("GetTickets")] 
        public async Task<IActionResult> GetTickets()
        {
            try
            {
                int userId = GetUserId();
                var user = await _unit.Users.GetByIdAsync(userId);
                if (user == null)
                    return NotFound(new { message = _localizer.GetString("Usernotfound.") });

                var customer = await _unitOfWork.Customers.FindAsync(c => c.KeySystem == user.KeySystem);
                if (customer == null)
                    return NotFound(new { message = _localizer.GetString("Customernotfound." )});

                var TSTicketCustomer = _unitOfWork.TSTicketsView.GetAll().Where(s => s.CustomerId == customer.Id)
                    .ToList();

                    return Ok(new { result = TSTicketCustomer });
                
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        [HttpGet("GetTicketByTssId/{tssid}")]
        public async Task<IActionResult> GetTicket(int tssid)
        {
            try
            {
                int userId = GetUserId();
                var user = await _unit.Users.GetByIdAsync(userId);
                if (user == null)
                    return NotFound(new { message = _localizer.GetString("Usernotfound.") });

                var customer = await _unitOfWork.Customers.FindAsync(c => c.KeySystem == user.KeySystem);
                if (customer == null)
                    return NotFound(new { message = _localizer.GetString("Customernotfound.") });
           
                var TSTicketCustomer = _unitOfWork.TSTicketsView.GetAll()
                    .Where(c => c.CustomerId == customer.Id && c.TSSId == tssid)
                    .ToList();
         

                    return Ok(new { result = TSTicketCustomer });
                
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        [HttpGet("GetSubscriptions")]
        public async Task<IActionResult> GetSubscriptions()
        {
            try
            {
                int userId = GetUserId();
                var User = await _unit.Users.GetByIdAsync(userId);
                var customer = await _unitOfWork.Customers.FindAsync(c => c.KeySystem == User.KeySystem);
                var SubscriptionsCustomer = _unitOfWork.TSSubscriptionsView.GetAll().Where(c => c.CustomerId == customer.Id).ToList();

                if (SubscriptionsCustomer != null)
                {
                   
                    return Ok(new
                    {
                        result = SubscriptionsCustomer,
                    });
                }
                else
                {
                    return NotFound(new { message = _localizer.GetString("NoTSTicketCustomerfound." )});
                }
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("GetAllDevices")]
        public async Task<IActionResult> GetAllDevices( )
        {
            try
            {
                int userId = GetUserId();
                var User = await _unit.Users.GetByIdAsync(userId);
                var customer = await _unitOfWork.Customers.FindAsync(c => c.KeySystem == User.KeySystem);
                var devices = _unitOfWork.CusomersDevices.GetAll().Where(c => c.CustomerId == customer.Id).ToList();
                if (devices == null || !devices.Any())
                {
                    return NotFound(new { message = _localizer.GetString("Nodevicesfound.") });
                }
                var deviceList = devices.Where(x => x.Serial != null).Select(device => new
                {
                   device.Id,
                   device.InsertDate,
                   IsActive = true 
                }).ToList();

                deviceList.AddRange(devices.Where(x => x.Serial == null).Select(device => new
                {
                    device.Id,
                    device.InsertDate,
                    IsActive = false 
                }));

                return Ok(new { result = deviceList });
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] TSRequest dto)
        {
            try
            {
                if (dto == null)
                {
                    return BadRequest(new { message = _localizer.GetString( "Invaliddata.") });
                }

                var obj = new TSRequest()
                {
                    ClientName = dto.ClientName,
                    ClientPhone = dto.ClientPhone,
                    Address = dto.Address,
                    Reason= dto.Reason,
                };

                var TSRequest = await _unitOfWork.TSRequests.AddAsync(obj);
                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    result = obj,
                });
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.Message.Contains("Cannot insert duplicate key in object"))
                {
                    return BadRequest(new { message = _localizer.GetString("alreadyExists") });
                }
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
