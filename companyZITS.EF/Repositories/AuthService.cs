using companyZITS.Core.Consts;
using companyZITS.Core.Helpers;
using companyZITS.Core.IRepositories;
using companyZITS.Core.ModelDto;
using companyZITS.Core.ModelDto.AuthDTO;
using companyZITS.Core.Models;
using companyZITS.Core.ViewModels;
using companyZITS.EF.Data;
using companyZITS.EF.Helpers;
using companyZITS.EF.MyService;
using companyZITS.Services.IServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace companyZITS.EF.Repositories
{
    public class AuthService : IAuthService
    {
        #region Constructor
        private readonly ApplicationDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly IStringLocalizer<AuthService> _localizer;
        private readonly ISmsService _smsService;

        public AuthService(ITokenService tokenService, ApplicationDbContext context, IStringLocalizer<AuthService> localizer, ISmsService smsService)
        {
            _context = context;
            _tokenService = tokenService;
            _localizer = localizer;
            _smsService = smsService;
        }
        #endregion

        public async Task<AuthModel> LogInAsync(LoginDto loginModel, bool isArabic)
        {
            var user = _context.Users.FirstOrDefault(u => (u.Email == loginModel.Mobile || u.Username == loginModel.Mobile) && u.IsDeleted != true);

            int menuId = 0;
            string? serial = null;

            #region Generate Token
            var claims = new[]
                {
                new Claim(JwtRegisteredClaimNames.Name, user.FullName),
                new Claim("uid", user.Id.ToString()),
                new Claim("userTypeId", user.UserTypeId.ToString()),
                new Claim("menuId", menuId.ToString()),
            };
            var accessToken = _tokenService.GenerateAccessToken(claims);
            var refreshToken = _tokenService.GenerateRefreshToken();
            #endregion

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.Now.GetLocalDateTime().AddDays(7);


            var firstAddress = _context.UsersAddressView.First(p => p.UserId == user.Id);

            return new AuthModel
            {
                Email = user.Email!,
                Username = user.Username!,
                FullName = user.FullName,
                UserTypeId = user.UserTypeId,
                UId = user.Id,
                IsAuthenticated = true,
                Token = accessToken,
                DefaultLang = user.DefaultLang!,
                BusinessOwner = user.BusinessOwner,
                CityId = firstAddress?.CityId,
                GovernmentId = firstAddress?.GovernmentId,
                IsAdmin = user.IsAdmin
            };
        }
 
        public bool checkIfUserHavePermission(int UserId, int MenuId, ActionTypes ActionType, int? userTypeId = 2)
        {
            var IsSuperAdmin = _context.Users.Any(p => p.Id == UserId && p.IsAdmin == true);
            
            if (IsSuperAdmin)
                return true;

            switch (ActionType)
            {
                case ActionTypes.read:
                    return _context.UserPerms.Any(p => p.UserId == UserId && p.MenuId == MenuId && p.Read == true);

                case ActionTypes.insert:
                    return _context.UserPerms.Any(p => p.UserId == UserId && p.MenuId == MenuId && p.Insert == true);

                case ActionTypes.update:
                    return _context.UserPerms.Any(p => p.UserId == UserId && p.MenuId == MenuId && p.Update == true);

                case ActionTypes.delete:
                    return _context.UserPerms.Any(p => p.UserId == UserId && p.MenuId == MenuId && p.Delete == true);

                default:
                    return false;
            }                                     
        }
     
        public async Task<RegisterVM> RegisterAsync(RegisterDto model)
        {
            #region Prepare User
            var user = new User
            {
                UserTypeId = 3,
                FullName = model.FullName,
                Username = model.Username,
                Password = Encryption.Encryptdata(Encryption.Encryptdata(model.Password)),
                Mobile = model.Mobile,
                Mobile2 = model.Mobile2,
                Email = model.Email.ToLower(),
                DefaultLang = model.DefaultLang,
                InsertDate = DateTime.Now.GetLocalDateTime(),
                PhotoURL = model.PhotoURL,
                IsDeleted = false,
                IsNotifyforWattsApp = false,
                BusinessOwner = false,
                UsersAddresses = new List<UserAddress>
                {
                    new UserAddress
                    {
                        GovernmentId = model.GovernmentId,
                        CityId = model.CityId,
                        Address = model.Address
                    }
                }
            };
            #endregion

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var userAddress = user.UsersAddresses.First();

            #region Prepare Token
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Name, user.FullName),
                new Claim("uid", user.Id.ToString()),
                new Claim("userTypeId", user.UserTypeId.ToString())
            };
            #endregion

            return new RegisterVM
            {
                Message = _localizer.GetString("registeredSuccessfully"),
                Email = user.Email,
                Fullname = user.FullName,
                Username = user.Username,
                UserTypeId = user.UserTypeId,
                DefaultLang = user.DefaultLang,
                UId = user.Id,
                AddressId = userAddress.Id,
                GovernmentId = userAddress.GovernmentId,
                CityId = userAddress.CityId,
                Token = _tokenService.GenerateAccessToken(claims)
            };
        }
   
        public async Task<bool> SendOtp(SendEmailDto model)
        {
            string otp = new Random().Next(100000, 999999).ToString();
            string encryptedOtp = Encryption.Encryptdata(otp);

            DateTime otpExpiryDate = DateTime.Now.GetLocalDateTime().AddMinutes(10);

            var existingOtpRequest = await _context.OtpRequests.FirstOrDefaultAsync(u => u.Email == model.Email);
            if (existingOtpRequest != null)
            {
                existingOtpRequest.Otp = encryptedOtp;
                existingOtpRequest.OtpExpiryDate = otpExpiryDate;
                _context.OtpRequests.Update(existingOtpRequest);
            }
            else
            {
                var otpRequest = new OtpRequest
                {
                    Email = model.Email,
                    Otp = encryptedOtp,
                    OtpExpiryDate = otpExpiryDate,
                };
                await _context.OtpRequests.AddAsync(otpRequest);
            }
            await _context.SaveChangesAsync();

            string title = "Hello , From Menuhat App!";
            string body = $"Your OTP is: {otp}\n\nThis OTP is valid for 10 minutes.";
            await _smsService.SendEmailAsync(model.Email, title, body);

            return true;
        }
   
        public async Task<bool> ValidateOtp(ValidateOtpDto dto)
        {
            var request = await _context.OtpRequests.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (Encryption.Encryptdata(dto.Otp) != request.Otp)
                return false;

            return true;
        }
   
        public async Task<bool> ChangePasswordService(ChangePasswordDto changePassword, int Id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == Id);

            if (changePassword.NewPassword != changePassword.ConfirmPass)
                return false;

            user.Password = Encryption.Encryptdata(Encryption.Encryptdata(changePassword.NewPassword));
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return true;
        }
     
        public async Task<bool> ForgetPassword(ForgetPasswordDto forgetPassword)
        {
            var OtpRequest = await _context.OtpRequests.FirstOrDefaultAsync(u => u.Email == forgetPassword.Email);

            if (!OtpRequest.Otp.Equals(Encryption.Encryptdata(forgetPassword.Otp)))
                return false;

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == forgetPassword.Email);
            user.Password = Encryption.Encryptdata(Encryption.Encryptdata(forgetPassword.NewPassword));
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}