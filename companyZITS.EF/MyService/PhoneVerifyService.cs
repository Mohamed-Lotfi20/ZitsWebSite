using companyZITS.Core;
using companyZITS.Core.Helpers;
using companyZITS.Core.Models;
using companyZITS.EF.Data;
using companyZITS.EF.Helpers;
using companyZITS.Services.Helpers;
using companyZITS.Services.IServices;
using companyZITS.Services.Services;
using DocumentFormat.OpenXml.Drawing.Charts;
using FirebaseAdmin.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Text;
using ZXing.QrCode.Internal;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace companyZITS.EF.MyService
{
    public class PhoneVerifyService
    {
        #region Constructor
        private readonly ApplicationDbContext _context;
        private readonly IUnitOfWork _unitOfWork;
        private readonly string _apiKey;
        private readonly string _smsBaseUrl;

        public PhoneVerifyService(ApplicationDbContext context, IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _context = context;
            _unitOfWork = unitOfWork;
            _apiKey = configuration["ExternalServices:PhoneVerificationApiKey"]!;
            _smsBaseUrl = configuration["ApiSettings:SmsBaseUrl"]!;

        }
        #endregion

        #region Public Functions

        private string EncryptString(string Text)
        {
            return Encryption.Encryptdata(Text);
        }
        private string GenerateOtpCode()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString(); // OTP 6 أرقام
        }
        #endregion

        public async Task<bool> SendOTP(SendNumberPhoneModel model, int userId, bool isArabic)
        {
            try
            {
                string otp = GenerateOtpCode();
                string encryptedOtp = EncryptString(otp);

                DateTime otpExpiryDate = DateTime.Now.GetLocalDateTime();

                #region Check If Phone Already Exist Before, And Update It
                var existingOtpRequest = _context.PhoneVerifications.FirstOrDefault(p => p.Phone == model.Phone && p.UserId == userId && p.IsVerified != true);

                if (existingOtpRequest != null)
                {
                    existingOtpRequest.LastCodeSent = encryptedOtp;
                    existingOtpRequest.LastCodeSentDate = otpExpiryDate;
                    _context.PhoneVerifications.Update(existingOtpRequest);
                }
                #endregion

                #region Insert Phone If It Not Exist Before
                else
                {
                    var otpRequest = new PhoneVerification
                    {
                        UserId = userId,
                        Phone = model.Phone,
                        LastCodeSent = encryptedOtp,
                        LastCodeSentDate = DateTime.Now.GetLocalDateTime(),
                        IsVerified = false
                    };
                    _context.PhoneVerifications.Add(otpRequest);
                }
                #endregion

                var sendResult = await RecievePhoneVerification(model, otp, isArabic);
                if (sendResult == "Error")
                {
                    return false;
                }

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<string> RecievePhoneVerification(SendNumberPhoneModel model, string otp, bool isArabic)
        {
            try
            {
                string msg = $"Welcome To Zahran4It \n\nYour Code : {otp}";

                var body = new
                {
                    Secret = _apiKey,
                    Messages = new[]
                        {
                            new
                            {
                                Phone = model.Phone,
                                Msg = msg
                            }
                        }
                };

                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(_smsBaseUrl);

                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));



                    string json = JsonConvert.SerializeObject(body);

                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync("/api/sms/send", content);

                    string responseContent = await response.Content.ReadAsStringAsync();
                    response.EnsureSuccessStatusCode();

                    SmsResponse result = JsonConvert.DeserializeObject<SmsResponse>(responseContent);


                    if (result != null && result.success)
                    {
                        return "200Ok";
                    }

                    return "Error";
                }
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
        public class SmsResponse
        {
            public bool success { get; set; }
            public string resultStatus { get; set; }
            public string errorCode { get; set; }
        }
        public async Task<bool> VerifiedMobile(CheckVerified model, int userId)
        {
            DateTime otpExpiryDate = DateTime.Now.GetLocalDateTime().AddMinutes(-5);
            string encryptedOtp = EncryptString(model.otp);

            var otpRequest = await _context.PhoneVerifications.FirstOrDefaultAsync(u => u.Phone == model.Phone && u.UserId == userId &&
                                                                                        u.LastCodeSent == encryptedOtp &&
                                                                                        u.LastCodeSentDate >= otpExpiryDate);
            if (otpRequest == null) return false;

            var user = await _context.Users.FindAsync(userId);

            otpRequest.IsVerified = true;
            otpRequest.VerifiedDate = DateTime.Now.GetLocalDateTime();
          
            if (user != null)
            {
                user.Mobile = model.Phone;
                _context.Users.Update(user);
            }
            _context.PhoneVerifications.Update(otpRequest);
            await _context.SaveChangesAsync();

            return true;
        }

    }
}
