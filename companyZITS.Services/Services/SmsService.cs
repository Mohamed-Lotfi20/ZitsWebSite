using companyZITS.Services.Helpers;
using companyZITS.Services.IServices;
using Google;
using Newtonsoft.Json;
using System.Net.Mail;
using System.Net;
using System.Text;
using DocumentFormat.OpenXml.InkML;
using Microsoft.Extensions.Configuration;

namespace companyZITS.Services.Services
{
    public class SmsService : ISmsService
    {
        private readonly string _apiKey;
        private readonly string _baseAddress;
        private readonly SmtpSettings _smtpSettings;

        public SmsService(IConfiguration configuration)
        {
            _apiKey = configuration["ExternalServices:PhoneVerificationApiKey"];
            _baseAddress = configuration["ApiSettings:SmsBaseUrl"];

            _smtpSettings = new SmtpSettings
            {
                Host = configuration["SmtpSettings:Host"] ?? "mail5011.site4now.net",
                Port = int.TryParse(configuration["SmtpSettings:Port"], out var port) ? port : 587,
                EnableSsl = bool.TryParse(configuration["SmtpSettings:EnableSsl"], out var ssl) && ssl,
                From = configuration["SmtpSettings:From"] ?? "Menuhat@mnuhat.com",
                Username = configuration["SmtpSettings:Username"] ?? "Menuhat@mnuhat.com",
                Password = configuration["SmtpSettings:Password"] ?? "Mm_01281843357",
                TimeoutMs = int.TryParse(configuration["SmtpSettings:TimeoutMs"], out var timeout) ? timeout : 30000
            };
        }

        public async Task<string> SendEmailAsync(string to, string title, string body)
        {
            try
            {
                using (var mail = new MailMessage())
                using (var smtpMail = new SmtpClient())
                {
                    mail.From = new MailAddress(_smtpSettings.From);
                    mail.To.Add(to);
                    mail.Subject = title;
                    mail.Body = body;

                    smtpMail.Host = _smtpSettings.Host;
                    smtpMail.Port = _smtpSettings.Port;
                    smtpMail.EnableSsl = _smtpSettings.EnableSsl;
                    smtpMail.UseDefaultCredentials = false;
                    smtpMail.Credentials = new NetworkCredential(_smtpSettings.Username, _smtpSettings.Password);
                    smtpMail.Timeout = _smtpSettings.TimeoutMs;

                    await smtpMail.SendMailAsync(mail);
                }

                return "تم ارسال الارقام بنجاح";
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error while sending email", ex);
            }
        }

        public async Task<bool> SendSms(string mobileNo, string msg)
        {
            string resourcePath = "/api/WB";
            var body = new SmsRequestDto
            {
                Secret = $"{_apiKey}",
                Messages = new List<SmsMessageDto>
                {
                    new SmsMessageDto
                    {
                        Phone = mobileNo,
                        Msg = msg
                    }
                }
            };

            string jsonPayload = JsonConvert.SerializeObject(body);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            string responseContent = await RestHelper.CallRestService(
                _baseAddress,
                resourcePath,
                HttpMethod.Post, content);

            if (responseContent != null)
            {
                SendSMSResponse response = JsonConvert.DeserializeObject<SendSMSResponse>(responseContent);
                return responseContent != null ? true : false;
            }
            else
            {
                return false;
            }
        }

        public static string ConvertToUnicode(string val)
        {
            string msg2 = string.Empty;
            foreach (char item in val.ToCharArray())
            {
                msg2 += convertToUnicodeChar(item).ToString();
            }
            return msg2;
        }

        public static string convertToUnicodeChar(char ch)
        {
            UnicodeEncoding class1 = new UnicodeEncoding();
            byte[] msg = class1.GetBytes(Convert.ToString(ch));

            return fourDigits(msg[1] + msg[0].ToString("X"));
        }

        public static string fourDigits(string val)
        {
            string result = string.Empty;

            switch ((val.Length))
            {
                case 1:
                    result = "000" + val;
                    break;
                case 2:
                    result = "00" + val;
                    break;
                case 3:
                    result = "0" + val;
                    break;
                case 4:
                    result = val;
                    break;
            }

            return result;
        }

        public async Task<string> SendOtp(string mobileNo, string msg, string appSignature)
        {
            try
            {
                Random random = new();
                string otp = random.Next(1000, 9999).ToString();
                bool res = await SendSms(mobileNo, $" {msg} {otp}\r\n{appSignature}");
                if (res)
                {
                    return otp;
                }
                else
                    return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<string> SendSmsToWattsAppBot(int NoId, string NumberPhone, string Otp, DateTime date, string message)
        {
            string apiKey = "";
            string resourcePath = "";

            var body = new
            {
                phone_Id = NoId,
                mobile_Number = NumberPhone,
                OTP = Otp,
                Time = date,
                Message = message
            };

            string jsonPayload = JsonConvert.SerializeObject(body);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
            string responseContent = await RestHelper.CallRestService(
                "http://wb.zahran4it.com",
                resourcePath,
                HttpMethod.Post, content);

            if (responseContent != null)
            {
                SendSMSResponse response = JsonConvert.DeserializeObject<SendSMSResponse>(responseContent);
                return response.Data.Message;
            }
            else
            {
                return "Error";
            }
        }
    }

    public class SmtpSettings
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public bool EnableSsl { get; set; }
        public string From { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int TimeoutMs { get; set; }
    }

    public class SmsRequestDto
    {
        public string Secret { get; set; }
        public List<SmsMessageDto> Messages { get; set; }
    }

    public class SmsMessageDto
    {
        public string Phone { get; set; }
        public string Msg { get; set; }
    }
}