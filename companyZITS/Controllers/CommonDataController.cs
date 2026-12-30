using companyZITS.Core;
using Microsoft.AspNetCore.Mvc;

namespace companyZITS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommonDataController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUnitOfWorkSystem _unitOfWorkSystem;

        public CommonDataController(IUnitOfWork unitOfWork, IUnitOfWorkSystem unitOfWorkSystem)
        {
            _unitOfWork = unitOfWork;
            _unitOfWorkSystem = unitOfWorkSystem;
        }

        [HttpGet("FillProductStatusDropdown")]
        public async Task<IActionResult> FillProductStatusDropdown()
        {
            try
            {
                var userLanguages = Request.Headers["Accept-Language"].ToString();
                bool isArabic = string.IsNullOrEmpty(userLanguages) || userLanguages.Contains("ar");

                var list = await _unitOfWork.ProductStatus.GetAllAsync();

                return Ok(list.Select(c => new
                {
                    c.Id,
                    Name = isArabic ? c.Name_Ar : c.Name_En
                }));
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("FillOrderStatusDropdown")]
        public async Task<IActionResult> FillOrderStatusDropdown()
        {
            try
            {
                var userLanguages = Request.Headers["Accept-Language"].ToString();
                bool isArabic = string.IsNullOrEmpty(userLanguages) || userLanguages.Contains("ar");

                var list = await _unitOfWork.OrderStatus.GetAllAsync();

                return Ok(list.Select(c => new
                {
                    c.Id,
                    Name = isArabic ? c.Name_Ar : c.Name_En
                }));
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("FillGovernmentsDropdown")]
        public async Task<IActionResult> FillGovernmentsDropdown()
        {
            try
            {
                var userLanguages = Request.Headers["Accept-Language"].ToString();
                bool isArabic = string.IsNullOrEmpty(userLanguages) || userLanguages.Contains("ar");

                var list = await _unitOfWork.Governments.GetAllAsync();

                return Ok(list.Select(c => new
                {
                    c.Id,
                    Name = isArabic ? c.Name_Ar : c.Name_En
                }));
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("FillCitiesDropdown/{id}")]
        public async Task<IActionResult> FillCitiesDropdown(int id)
        {
            try
            {
                var userLanguages = Request.Headers["Accept-Language"].ToString();
                bool isArabic = string.IsNullOrEmpty(userLanguages) || userLanguages.Contains("ar");

                var list = await _unitOfWork.Cities.FindAllAsync(c => c.GovernmentId == id);

                return Ok(list.Select(c => new
                {
                    c.Id,
                    Name = isArabic ? c.Name_Ar : c.Name_En
                }));
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("FillOrderConditionsDropdown")]
        public async Task<IActionResult> FillOrderConditionsDropdown()
        {
            try
            {
                var userLanguages = Request.Headers["Accept-Language"].ToString();
                bool isArabic = string.IsNullOrEmpty(userLanguages) || userLanguages.Contains("ar");

                var list = await _unitOfWork.OrderConditions.GetAllAsync();

                return Ok(list.Select(c => new
                {
                    c.Id,
                    Name = isArabic ? c.Name_Ar : c.Name_En
                }));
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
 
        [HttpGet("FillUsersDropdown")]
        public async Task<IActionResult> FillUsersDropdown()
        {
            try
            {
                var list = await _unitOfWork.Users.GetAllAsync();
                return Ok(list.Select(c => new
                {
                    c.Id,
                    Name = c.FullName
                }));
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("FillProgramsDropdown")]
        public async Task<IActionResult> FillProgramsDropdown()
        {
            try
            {
                var list = await _unitOfWorkSystem.programs.GetAllAsync();

                return Ok(list.Select(c => new
                {
                    c.Id,
                    c.Name
                }));
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("FillBrandsDropdown")]
        public async Task<IActionResult> FillBrandsDropdown()
        {
            try
            {
                var userLanguages = Request.Headers["Accept-Language"].ToString();
                bool isArabic = string.IsNullOrEmpty(userLanguages) || userLanguages.Contains("ar");

                var list = await _unitOfWork.BrandsView.GetAllAsync();

                return Ok(list.Select(c => new
                {
                    c.Id,
                    Name = isArabic ? c.Name_Ar : c.Name_En
                }));
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("FillCategoriesDropdown")]
        public async Task<IActionResult> FillCategoriesDropdown()
        {
            try
            {
                var userLanguages = Request.Headers["Accept-Language"].ToString();
                bool isArabic = string.IsNullOrEmpty(userLanguages) || userLanguages.Contains("ar");

                var list = await _unitOfWork.CategoriesView.GetAllAsync();

                return Ok(list.Select(c => new
                {
                    c.Id,
                    Name = isArabic ? c.Name_Ar : c.Name_EN
                }));
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("FillPaymentStatusDropdown")]
        public async Task<IActionResult> FillPaymentStatusDropdown()
        {
            try
            {
                var userLanguages = Request.Headers["Accept-Language"].ToString();
                bool isArabic = string.IsNullOrEmpty(userLanguages) || userLanguages.Contains("ar");

                var list = await _unitOfWork.PaymentStatus.GetAllAsync();

                return Ok(list.Select(c => new
                {
                    c.Id,
                    Name = isArabic ? c.Name_Ar : c.Name_En
                }));
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }


        [HttpGet("FillPaymentMethodsDropdown")]
        public async Task<IActionResult> FillPaymentMethodsDropdown()
        {
            try
            {
                var userLanguages = Request.Headers["Accept-Language"].ToString();
                bool isArabic = string.IsNullOrEmpty(userLanguages) || userLanguages.Contains("ar");

                var list = await _unitOfWork.PaymentMethods.GetAllAsync();

                return Ok(list.Select(c => new
                {
                    c.Id,
                    Name = isArabic ? c.Name_Ar : c.Name_En
                }));
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
