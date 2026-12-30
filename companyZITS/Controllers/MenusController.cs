using companyZITS.Core;
using companyZITS.Core.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Linq.Expressions;

namespace companyZITS.Api.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    public class MenusController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IStringLocalizer<MenusController> _localizer;
        public MenusController(IStringLocalizer<MenusController> localizer, IUnitOfWork unitOfWork)
        {
            _localizer = localizer;
            _unitOfWork = unitOfWork;

        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var lst = _unitOfWork.Menus.GetAll();
                return Ok(lst);

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(_localizer.GetString("InternalServerError").Value, ex.Message));
            }
        }
    }
}