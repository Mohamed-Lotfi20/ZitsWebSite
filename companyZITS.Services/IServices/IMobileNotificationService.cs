namespace companyZITS.Services.IServices
{
    public interface IMobileNotificationService
    {
        public string SendNotification(string title, string message, string icon, string fcm, Dictionary<string, object> Data = null);
    }
}
