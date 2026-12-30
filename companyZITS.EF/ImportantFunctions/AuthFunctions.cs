using companyZITS.Core;
using companyZITS.Core.Helpers;
using companyZITS.Core.IRepositories;
using companyZITS.Core.Models;
using companyZITS.Core.ViewModels;
using companyZITS.EF.Data;
using companyZITS.EF.Helpers;
using companyZITS.EF.MyService;
using companyZITS.EF.Repositories;
using companyZITS.Services.IServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace companyZITS.EF.ImportantFunctions
{
    public class RegisterFun
    {
        #region Constructor
        private readonly ApplicationDbContext _context;

        public RegisterFun(ApplicationDbContext context)
        {
            _context = context;
        }
        #endregion

        public async Task<bool> IsEmailExist(string Email)
        {
            return await _context.Users.AnyAsync(u => u.Email == Email && u.IsDeleted != true);
        }
        public async Task<bool> IsValidLogin(string identifier, string password)
        {
            var encryptedPassword = Encryption.Encryptdata(Encryption.Encryptdata(password));

            return await _context.Users
                .AnyAsync(u => (u.Email == identifier || u.Username == identifier)
                               && u.Password == encryptedPassword
                               && u.IsDeleted != true);
        }
        public async Task<bool> IsUsernameExist(string username)
        {
            return await _context.Users.AnyAsync(u => u.Username == username && u.IsDeleted != true);
        }
        public async Task<bool> IsKeyCodeInValid(string KeyCode)
        {
            bool isValidKeyCode = await _context.HomeSettings.AnyAsync(u => u.KeyCode == KeyCode);

            if (!isValidKeyCode && KeyCode != null)
                return true;
            return false;
        }
        public async Task<bool> CheckExpiredDate(string Email)
        {
            var now = DateTime.Now.GetLocalDateTime();
            return await _context.OtpRequests.AnyAsync(u => u.Email == Email && u.OtpExpiryDate < now);
        }
        public async Task<bool> IsOldPassworedValid(string PassDto, int userId)
        {
            var PassDto2 = Encryption.Encryptdata(Encryption.Encryptdata(PassDto));
            var result = _context.Users.Any(u => u.Id == userId &&  u.Password == PassDto2);
            return result;
        }
        public bool IsPasswordCorrect(User user, string plainPassword)
        {
            var encrypted = Encryption.Encryptdata(Encryption.Encryptdata(plainPassword));
            return user.Password == encrypted;
        }
    }
}
