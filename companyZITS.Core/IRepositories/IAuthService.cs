using companyZITS.Core.Consts;
using companyZITS.Core.ModelDto;
using companyZITS.Core.ModelDto.AuthDTO;
using companyZITS.Core.Models;
using companyZITS.Core.ViewModels;

namespace companyZITS.Core.IRepositories
{
    public interface IAuthService
    {
        Task<RegisterVM> RegisterAsync(RegisterDto model);
        Task<AuthModel> LogInAsync(LoginDto loginModel,bool isArabic);
        //Task<UserDeviceVM> SetNewLoginDevice(UserDevice loginModel);
        //Task<object> LogOutDevice(int deviceId);
        Task<bool> SendOtp(SendEmailDto email);    
        Task<bool> ValidateOtp(ValidateOtpDto validateOtpModel);
        Task<bool> ForgetPassword(ForgetPasswordDto forgetPassword);
        Task<bool> ChangePasswordService(ChangePasswordDto changePassword, int id);   
        //object getFullNameByPhone(string  phone, int AppId);
        bool checkIfUserHavePermission(int UserId, int MenuId, ActionTypes ActionType,int? userTypeId=2);
    }
}