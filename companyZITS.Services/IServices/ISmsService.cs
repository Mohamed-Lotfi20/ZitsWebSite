namespace companyZITS.Services.IServices
{
    public interface ISmsService
    {
        public Task<bool> SendSms(string mobileNo, string msg);
        public Task<string> SendOtp(string mobileNo, string msg, string appSignature);
        public Task<string> SendEmailAsync(string to, string title, string body);
        public Task<string> SendSmsToWattsAppBot(int NoId, string NumberPhone, string Otp, DateTime date, string message);
    }
}
