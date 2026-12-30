using companyZITS.Core;
using companyZITS.Core.Helpers;
using companyZITS.Core.IRepositories;
using companyZITS.Core.Models;
using companyZITS.EF.Helpers;
using companyZITS.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace companyZITS.Api.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class HomeSettingsController : ControllerBase
    {
        int MenuId = 5;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<HomeSettingsController> _localizer;
        private readonly IAuthService _authService;
        private readonly IImageService _imageService;

        public HomeSettingsController(IStringLocalizer<HomeSettingsController> localizer, IUnitOfWork unitOfWork, IImageService imageService, IAuthService authService)
        {
            _localizer = localizer;
            _unitOfWork = unitOfWork;
            _imageService = imageService;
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

        [HttpGet("GetCurrentSettings")]
        public async Task<HomeSetting?> GetCurrentSettings() {
            return await _unitOfWork.HomeSettings.GetAllQuery().FirstOrDefaultAsync();
        }

        [HttpPost("SetSetting")]
        public async Task<IActionResult> SetSetting([FromBody] Dtos.HomeSettingsDTO dto)
        {

            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.insert, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                var setting = _unitOfWork.HomeSettings.GetAllQuery().FirstOrDefault();
                if (setting == null)
                {
                    // Insert New Setting Row
                    var obj = new HomeSetting()
                    {
                        LPTitle_Ar = dto.LPTitle_Ar,
                        LPTitle_En = dto.LPTitle_En,
                        LPSubTitle_Ar = dto.LPSubTitle_Ar,
                        LPSubTitle_En = dto.LPSubTitle_En,
                        ShowRecentlyArrived = dto.ShowRecentlyArrived,
                        ShowTodayOffer = dto.ShowTodayOffer,
                        ShowBestSeller = dto.ShowBestSeller,
                        ShowOurProgrammesInHome = dto.ShowOurProgrammesInHome,
                        DefaultProgrammId = dto.DefaultProgrammId,
                        ShowHowWeWorkInHome = dto.ShowHowWeWorkInHome,
                        ShowArticlesInHome = dto.ShowArticlesInHome,
                        HomeArticlesCount = dto.HomeArticlesCount,
                        ShowClientsInHome = dto.ShowClientsInHome,
                        HomeClientsCount = dto.HomeClientsCount,
                        CSTitle_Ar = dto.CSTitle_Ar,
                        CSTitle_En = dto.CSTitle_En,
                        CSSubTitle_Ar = dto.CSSubTitle_Ar,
                        CSSubTitle_En = dto.CSSubTitle_En,
                        ShowClientsReviews = dto.ShowClientsReviews,
                        RSTitle_Ar = dto.RSTitle_Ar,
                        RSTitle_En = dto.RSTitle_En,
                        RSSubTitle_Ar = dto.RSSubTitle_Ar,
                        RSSubTitle_En = dto.RSSubTitle_En,
                        FSTitle_Ar = dto.FSTitle_Ar,
                        FSTitle_En = dto.FSTitle_En,
                        FSSubTitle_Ar = dto.FSSubTitle_Ar,
                        FSSubTitle_En = dto.FSSubTitle_En,
                        TwiterLink = dto.TwiterLink,
                        LinkedInLink = dto.LinkedInLink,
                        FacebookLink = dto.FacebookLink,
                        GithubLink = dto.GithubLink,
                        TiktokLink = dto.TiktokLink,
                        InstgramLink = dto.InstgramLink,
                        WhatsappLink = dto.WhatsappLink,
                        YoutubeLink = dto.YoutubeLink,
                        Address=dto.Address,
                        Address_En=dto.Address_En,
                        OurNumbers=dto.OurNumbers,
                        InsertedDate = DateTime.Now.GetLocalDateTime(),
                        InsertedUserId = GetUserId(),
                        IsDeleted = false,
                        LastModifiedDate = null,
                        LastModifiedUserId = null,
                        LPImageTitle = dto.LPImage?.PhotoTitle,
                        LPImageDiscription = dto.LPImage?.PhotoDiscription,
                        HWWSliderImageTitle=dto.HWWSliderImage?.PhotoTitle,
                        HWWSliderImageDiscription=dto.HWWSliderImage?.PhotoDiscription,
                        LName_Ar = dto.LName_Ar,
                        LName_En = dto.LName_En,
                        LSubName_Ar = dto.LSubName_Ar,
                        LSubName_En = dto.LSubName_En,
                    };

                    if (_imageService.IsBase64(dto.LPImage?.Base64String))
                    {
                        string imgName = Guid.NewGuid().ToString();
                        obj.LPImagePath = _imageService.Upload(imgName, dto.LPImage?.Base64String, "HomeSettings");
                    }

                   var _HomeSettings= await _unitOfWork.HomeSettings.AddAsync(obj);
                    _unitOfWork.Complete();

                    if (_imageService.IsBase64(dto.HWWSliderImage?.Base64String))
                    {
                        string imgName = Guid.NewGuid().ToString();
                        obj.HWWSliderImagePath = _imageService.Upload(imgName, dto.HWWSliderImage?.Base64String, "HomeSettings");
                    }

                    await _unitOfWork.HomeSettings.AddAsync(_HomeSettings);
                    _unitOfWork.Complete();
                }
                else
                {
                    // Update Old Setting Row
                    setting.LPTitle_Ar = dto.LPTitle_Ar;
                    setting.LPTitle_En = dto.LPTitle_En;
                    setting.LPSubTitle_Ar = dto.LPSubTitle_Ar;
                    setting.LPSubTitle_En = dto.LPSubTitle_En;
                    setting.ShowRecentlyArrived = dto.ShowRecentlyArrived;
                    setting.ShowTodayOffer = dto.ShowTodayOffer;
                    setting.ShowBestSeller = dto.ShowBestSeller;
                    setting.ShowOurProgrammesInHome = dto.ShowOurProgrammesInHome;
                    setting.DefaultProgrammId = dto.DefaultProgrammId;
                    setting.ShowHowWeWorkInHome = dto.ShowHowWeWorkInHome;
                    setting.ShowArticlesInHome = dto.ShowArticlesInHome;
                    setting.HomeArticlesCount = dto.HomeArticlesCount;
                    setting.ShowClientsInHome = dto.ShowClientsInHome;
                    setting.HomeClientsCount = dto.HomeClientsCount;
                    setting.CSTitle_Ar = dto.CSTitle_Ar;
                    setting.CSTitle_En = dto.CSTitle_En;
                    setting.CSSubTitle_Ar = dto.CSSubTitle_Ar;
                    setting.CSSubTitle_En = dto.CSSubTitle_En;
                    setting.ShowClientsReviews = dto.ShowClientsReviews;
                    setting.RSTitle_Ar = dto.RSTitle_Ar;
                    setting.RSTitle_En = dto.RSTitle_En;
                    setting.RSSubTitle_Ar = dto.RSSubTitle_Ar;
                    setting.RSSubTitle_En = dto.RSSubTitle_En;
                    setting.FSTitle_Ar = dto.FSTitle_Ar;
                    setting.FSTitle_En = dto.FSTitle_En;
                    setting.FSSubTitle_Ar = dto.FSSubTitle_Ar;
                    setting.FSSubTitle_En = dto.FSSubTitle_En;
                    setting.TwiterLink = dto.TwiterLink;
                    setting.LinkedInLink = dto.LinkedInLink;
                    setting.FacebookLink = dto.FacebookLink;
                    setting.GithubLink = dto.GithubLink;
                    setting.TiktokLink = dto.TiktokLink;
                    setting.InstgramLink = dto.InstgramLink;
                    setting.WhatsappLink = dto.WhatsappLink;
                    setting.YoutubeLink = dto.YoutubeLink;
                    setting.Address = dto.Address;
                    setting.Address_En = dto.Address_En;
                    setting.OurNumbers = dto.OurNumbers;
                    setting.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                    setting.LastModifiedUserId = GetUserId();
                    setting.IsDeleted = false;
                    setting.LPImageTitle = dto.LPImage?.PhotoTitle;
                    setting.LPImageDiscription = dto.LPImage?.PhotoDiscription;
                    setting.HWWSliderImageTitle = dto.HWWSliderImage?.PhotoTitle;
                    setting.HWWSliderImageDiscription = dto.HWWSliderImage?.PhotoDiscription;
                    setting.LName_Ar = dto.LName_Ar;
                    setting.LName_En = dto.LName_En; 
                    setting.LSubName_Ar = dto.LSubName_Ar;
                    setting.LSubName_En = dto.LSubName_En;
                    _unitOfWork.HomeSettings.Update(setting);
                    _unitOfWork.Complete();
                }
                var CurrentSetting =await _unitOfWork.HomeSettings.GetAllQuery().FirstOrDefaultAsync();
                return Ok(CurrentSetting);


            }

            catch (Exception ex)
            {
                if (ex.InnerException.ToString().Contains("Cannot insert duplicate key in object"))
                    return BadRequest(new { message = _localizer.GetString("alreadyExists") });
                return BadRequest(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPut("UpdateLPImage")]
        public IActionResult UpdateLPImage( [FromBody] Dtos.PhotoDTO dto)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                int userId = GetUserId();
                var setting = _unitOfWork.HomeSettings.GetAllQuery().FirstOrDefault();
                if (setting == null)
                {
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });
                }


                setting.LPImageTitle = dto.PhotoTitle;
                setting.LPImageDiscription = dto.PhotoDiscription;
                setting.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                setting.LastModifiedUserId = userId;
                var _HomeSettings = _unitOfWork.HomeSettings.Update(setting);
                _imageService.DeleteFile(setting.LPImagePath);

                if (_imageService.IsBase64(dto.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    _HomeSettings.LPImagePath = _imageService.Upload(imgName, dto.Base64String, "HomeSettings");
                }


                var HomeSettings = _unitOfWork.HomeSettings.Update(_HomeSettings);
                _unitOfWork.Complete();


                return Ok(HomeSettings);
            }
            catch (Exception ex)
            {
                if (ex.InnerException.ToString().Contains("Cannot insert duplicate key in object"))
                    return BadRequest(new { message = _localizer.GetString("alreadyExists") });
                return BadRequest(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPut("UpdateHWWSliderImage")]
        public IActionResult UpdateHWWSliderImage([FromBody] Dtos.PhotoDTO dto)
        {
            try
            {
                if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.update, GetUserTypeId()))
                {
                    return BadRequest(new { message = _localizer.GetString("checkRole") });
                }

                int userId = GetUserId();
                var setting = _unitOfWork.HomeSettings.GetAllQuery().FirstOrDefault();
                if (setting == null)
                {
                    return NotFound(new { message = _localizer.GetString("notFoundRow") });
                }


                setting.HWWSliderImageTitle = dto.PhotoTitle;
                setting.HWWSliderImageDiscription = dto.PhotoDiscription;
                setting.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                setting.LastModifiedUserId = userId;
                var _HomeSettings = _unitOfWork.HomeSettings.Update(setting);
                _imageService.DeleteFile(setting.HWWSliderImagePath);

                if (_imageService.IsBase64(dto.Base64String))
                {
                    string imgName = Guid.NewGuid().ToString();
                    _HomeSettings.HWWSliderImagePath = _imageService.Upload(imgName, dto.Base64String, "HomeSettings");
                }


                var HomeSettings = _unitOfWork.HomeSettings.Update(_HomeSettings);
                _unitOfWork.Complete();


                return Ok(HomeSettings);
            }
            catch (Exception ex)
            {
                if (ex.InnerException.ToString().Contains("Cannot insert duplicate key in object"))
                    return BadRequest(new { message = _localizer.GetString("alreadyExists") });
                return BadRequest(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpDelete("DeleteLPImage")]
        public IActionResult DeleteLPImage()
        {
            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var setting = _unitOfWork.HomeSettings.GetAllQuery().FirstOrDefault();
            if (setting == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {

                int userId = GetUserId();

                var PhotoURL = setting.LPImagePath;
                setting.LPImagePath = null;
                setting.LastModifiedUserId = userId;
                setting.LastModifiedDate = DateTime.Now.GetLocalDateTime();

                _unitOfWork.HomeSettings.Update(setting);
                _unitOfWork.Complete();

                if (PhotoURL != null)
                    _imageService.DeleteFile(PhotoURL);


            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData") });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully") });
        }
        [Authorize]
        [HttpDelete("DeleteHWWSliderImage")]
        public IActionResult DeleteHWWSliderImage()
        {
            int userId = GetUserId();

            if (!_authService.checkIfUserHavePermission(GetUserId(), MenuId, Core.Consts.ActionTypes.delete, GetUserTypeId()))
            {
                return BadRequest(new { message = _localizer.GetString("checkRole") });
            }

            var setting = _unitOfWork.HomeSettings.GetAllQuery().FirstOrDefault();
            if (setting == null)
            {
                return NotFound(new { message = _localizer.GetString("notFoundRow") });
            }
            try
            {

                var PhotoURL = setting.HWWSliderImagePath;
                setting.HWWSliderImagePath = null;
                setting.LastModifiedUserId = userId;
                setting.LastModifiedDate = DateTime.Now.GetLocalDateTime();
                
                _unitOfWork.HomeSettings.Update(setting);
                _unitOfWork.Complete();

                if (PhotoURL != null)
                    _imageService.DeleteFile(PhotoURL);


            }
            catch (Exception ex)
            {
                return NotFound(new { message = _localizer.GetString("canNotDeleteRelatedData") });
            }
            return Ok(new { message = _localizer.GetString("deletedSuccessfully") });
        }
    }
}
