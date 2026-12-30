using companyZITS.Services.IServices;
using System.Net;
using System.Text;
using Newtonsoft.Json;

namespace companyZITS.Services.Services
{
    public class MobileNotificationService : IMobileNotificationService
    {
        public string SendNotification(string title, string message, string icon, string fcm, Dictionary<string, object> Data = null)
        {
            try
            {
                var requestUri = "https://fcm.googleapis.com/fcm/send";
                WebRequest webRequest = WebRequest.Create(requestUri);
                webRequest.Method = "POST";
                webRequest.Headers.Add(string.Format("Authorization: key=AAAAfEciSkQ:APA91bFFje2rHmSqQV1dOqjbZ_HNI6NJ3dODIVLL2kCYQDYKSW-eNh7-GoaVPeUIVdYTn_mWltUHSy-RjPEQXoPhyfDVd0Rv0mOdEmU9BYumE7YRBc1qQnbZuHHz3DVCbvogqMl7-_8t"));
                webRequest.ContentType = "application/json";
                var data = new
                {
                    to = fcm,
                    notification = new
                    {
                        title,
                        body = message,
                        icon,
                        sound = "Default",
                        priority = "high"
                    },
                    data = Data
                };

                var json = JsonConvert.SerializeObject(data);
                byte[] byteArray = Encoding.UTF8.GetBytes(json);
                webRequest.ContentLength = byteArray.Length;
                using Stream dataStream = webRequest.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);

                using WebResponse webResponse = webRequest.GetResponse();
                using Stream dataStreamResponse = webResponse.GetResponseStream();
                using StreamReader tReader = new StreamReader(dataStreamResponse);
                string sResponseFromServer = tReader.ReadToEnd();
                return sResponseFromServer;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
