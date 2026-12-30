using companyZITS.Core;
using companyZITS.Core.IRepositories;
using companyZITS.Core.ModelDto;
using companyZITS.Core.ModelDto.AuthDTO;
using companyZITS.Core.Models;
using companyZITS.Core.ViewModels;
using companyZITS.EF.ImportantFunctions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace companyZITS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        #region Constructor
        private readonly IAuthService _authService;
        private readonly IStringLocalizer<AuthController> _localizer;
        private readonly RegisterFun _authFunctions;
        private readonly IUnitOfWork _unitOfWork;

        public AuthController(IAuthService authService, IUnitOfWork unitOfWork, IStringLocalizer<AuthController> localizer, RegisterFun authFun)
        {          
            _authService = authService;
            _localizer = localizer;
            _authFunctions = authFun;
            _unitOfWork = unitOfWork;
        }
        #endregion

        [HttpPost("IsUsernameExist")]
        public async Task<IActionResult> IsUsernameExist([FromBody] UsernameCheckDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new ApiResponse<object>(_localizer.GetString("ModelStateIsNotValid").Value, null));

                if (await _authFunctions.IsUsernameExist(dto.Username))
                    return Ok(new ApiResponse<object>(_localizer.GetString("usernameAlreadyExists").Value, true));

                return Ok(new ApiResponse<object>(_localizer.GetString("usernameNotFound").Value, false));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(_localizer.GetString("InternalServerError").Value, ex.Message));
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .Where(x => x.Value.Errors.Count > 0)
                        .Select(x => new
                        {
                            Field = x.Key,
                            Error = x.Value.Errors.Select(e => !string.IsNullOrEmpty(e.ErrorMessage) ? e.ErrorMessage : e.Exception?.Message).FirstOrDefault()
                        })
                        .ToList();

                    return BadRequest(new ApiResponse<object>(_localizer.GetString("ModelStateIsNotValid").Value, errors));
                }

                if (await _authFunctions.IsEmailExist(dto.Email))
                    return BadRequest(new ApiResponse<object>(_localizer.GetString("emailIsExists").Value, null));

                if (await _authFunctions.IsUsernameExist(dto.Username))
                    return BadRequest(new ApiResponse<object>(_localizer.GetString("usernameAlreadyExists").Value, null));

                var result = await _authService.RegisterAsync(dto);

                return Ok(new ApiResponse<object>(_localizer.GetString("registeredSuccessfully").Value, result));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(_localizer.GetString("InternalServerError").Value, ex.Message));
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new ApiResponse<object>(_localizer["ModelStateIsNotValid"].Value, null));

                var success = await _authFunctions.IsValidLogin(dto.Mobile, dto.Password);
                if (success == false)
                    return NotFound(new ApiResponse<object>(_localizer["emailOrUsernameOrPasswordIsNotCorrect"].Value, null));

                var userLanguages = Request.Headers["Accept-Language"].ToString();
                bool isArabic = string.IsNullOrEmpty(userLanguages) || userLanguages.Contains("ar");

                AuthModel login = await _authService.LogInAsync(dto, isArabic);
                return Ok(new ApiResponse<object>(_localizer["loggedInSuccessfully"].Value, login));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ApiResponse<object>(_localizer["InternalServerError"].Value, ex.Message));
            }
        }

        [HttpPost("forgetPassword")]
        public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new ApiResponse<object>(_localizer.GetString("ModelStateIsNotValid").Value, null));

                if (await _authFunctions.CheckExpiredDate(dto.Email))
                    return BadRequest(new ApiResponse<object>(_localizer.GetString("expiredDateInValid").Value, null));

                var result = await _authService.ForgetPassword(dto);
                if (result == false)
                    return BadRequest(new ApiResponse<object>(_localizer.GetString("oTPIsInvalid").Value, null));

                return Ok(new { message = _localizer.GetString("passwordChangedSuccessfully").Value });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(_localizer.GetString("InternalServerError").Value, ex.Message));
            }
        }

        [Authorize]
        [HttpPost("changePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new ApiResponse<object>(_localizer.GetString("ModelStateIsNotValid").Value, null));

                int userId = int.Parse(User.FindFirst("uid")?.Value ?? "0");

                if (!await _authFunctions.IsOldPassworedValid(dto.OldPassword, userId))
                    return BadRequest(new ApiResponse<object>(_localizer.GetString("OldPassInValid").Value, null));

                var result = await _authService.ChangePasswordService(dto, userId);
                if (!result)
                    return BadRequest(new ApiResponse<object>(_localizer.GetString("PassAndConfirmNotValid").Value, null));

                return Ok(new ApiResponse<object>(_localizer.GetString("passwordChangedSuccessfully").Value, true));

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(_localizer.GetString("InternalServerError").Value, ex.Message));
            }
        }

        [HttpPost("SendOtp")]
        public async Task<IActionResult> SendOtp([FromBody] SendEmailDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new ApiResponse<object>(_localizer.GetString("ModelStateIsNotValid").Value, null));

                if (dto.IsForRegister)
                {
                    if (await _authFunctions.IsEmailExist(dto.Email))
                        return BadRequest(new ApiResponse<object>(_localizer.GetString("emailIsExists").Value, null));
                }

                await _authService.SendOtp(dto);

                return Ok(new ApiResponse<object>(_localizer.GetString("oTPSentSuccessfully").Value, true));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(_localizer.GetString("InternalServerError").Value, ex.Message));
            }
        }


        [HttpPost("ValidateOtp")]
        public async Task<IActionResult> ValidateOtp([FromBody] ValidateOtpDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new ApiResponse<object>(_localizer.GetString("ModelStateIsNotValid").Value, null));

                if (await _authFunctions.CheckExpiredDate(dto.Email))
                    return BadRequest(new ApiResponse<object>(_localizer.GetString("expiredDateInValid").Value, null));

                var isOtpValid = await _authService.ValidateOtp(dto);
                if (isOtpValid == false)
                    return BadRequest(new ApiResponse<object>(_localizer.GetString("oTPIsInvalid").Value, null));

                return Ok(new ApiResponse<object>(_localizer.GetString("oTPIsValid").Value, true));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(_localizer.GetString("InternalServerError").Value, ex.Message));
            }
        }
 
    }
}
