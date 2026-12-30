using companyZITS.Core;
using companyZITS.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

using companyZITS.EF.MyService;
using companyZITS.EF.Helpers;
using companyZITS.Services.IServices;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using companyZITS.Core.ViewModels;

namespace companyZITS.Api.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    public class PhoneVerificationsController : ControllerBase
    {
        #region Constructor
        private readonly IUnitOfWork _unitOfWork;
        private readonly PhoneVerifyService _phoneVerifyService;
        private readonly ISmsService sms;
        private readonly IStringLocalizer<PhoneVerificationsController> _localizer;
        public PhoneVerificationsController(IStringLocalizer<PhoneVerificationsController> localizer, IUnitOfWork unitOfWork, PhoneVerifyService phoneVerifyService, ISmsService sms)
        {
            _localizer = localizer;
            _unitOfWork = unitOfWork;
            _phoneVerifyService = phoneVerifyService;
            this.sms = sms;
        }
        #endregion
        private int GetUserId()
        {
            return int.Parse(User.FindFirst("uid")?.Value ?? "0");
        }
        
        #region MyRegion

        #region Get Current User Id
        //private int GetUserId()
        //{
        //    return int.Parse(User.FindFirst("uid")?.Value ?? "0");
        //}
        #endregion

        #region Get Whatts App Bot Number
        //[HttpGet("GetWhatsAppBotNo")]
        //public ActionResult<string> GetWhatsAppBotNo()
        //{
        //    var settings = _unitOfWork.MenuhatSettings.GetAll().FirstOrDefault();
        //    var whatsappNumber = settings?.WhatsAppBotNo ?? "There No Number";
        //    return Ok(new { result = whatsappNumber });
        //}
        #endregion

        #region Get All Verified Numer For User
        //[HttpGet("GetAllNumerForUser/{appId}")]
        //public async Task<IActionResult> GetAllVerifiedNumerForUser(int appId)
        //{
        //    try
        //    {
        //        var lst = _unitOfWork.PhoneVerifications.FindAll(c => c.UserId == GetUserId() && c.AppId == appId && c.IsVerified == true).Select(c => c.Phone).ToList();

        //        return Ok(new { result = lst, totalCount = lst.Count() });

        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}
        #endregion
        #endregion

        [HttpGet("GetAllNumbersForUser")]
        public async Task<IActionResult> GetAllVerifiedNumbersForUser()
        {
            try
            {
                var lst = await _unitOfWork.PhoneVerifications
                    .FindAllQueryable(c => c.UserId == GetUserId() && c.IsVerified).Select(c => c.Phone).ToListAsync();

                return Ok(new { result = lst, totalCount = lst.Count });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(ex.Message, _localizer.GetString("InternalServerError").Value));
            }
        }
        [Authorize]
        [HttpPost("RecievePhoneVerification")]
        public async Task<IActionResult> RecievePhoneVerification([FromBody] SendNumberPhoneModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                int userId = GetUserId();

                var isVerified = await _unitOfWork.PhoneVerifications.FindAsync(p => p.Phone == model.Phone && p.IsVerified == true);
                if (isVerified != null)
                {
                    if (isVerified.UserId == GetUserId())
                    {
                        return BadRequest(new { message = _localizer["phoneAlreadyVerified"].Value });
                    }
                }

                var userLanguages = Request.Headers["Accept-Language"].ToString();
                bool isArabic = string.IsNullOrEmpty(userLanguages) || userLanguages.Contains("ar");

                var isOtpSent = await _phoneVerifyService.SendOTP(model, userId, isArabic);
                if (!isOtpSent)
                {
                    return BadRequest(new { message = _localizer["sendingOtpError"].Value });
                }

                return Ok(new { message = _localizer["oTPSentSuccessfully"].Value });
            }
            catch(Exception ex) 
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(ex.Message, _localizer.GetString("InternalServerError").Value));
            }

        }
        [Authorize]
        [HttpPost("CheckVerified")]
        public async Task<IActionResult> CheckVerified([FromBody] CheckVerified model)
        {
            try 
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                int userId = GetUserId();

                var result = await _phoneVerifyService.VerifiedMobile(model, userId);

                if (!result)
                    return BadRequest(new { message = _localizer.GetString("phoneNumberHasNotVerified").Value });

                return Ok(new { message = _localizer.GetString("phoneNumberVerifiedSuccessfully").Value });
            }
            catch(Exception ex) 
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<object>(ex.Message, _localizer.GetString("InternalServerError").Value));

            }
          
        }
       
    }
}