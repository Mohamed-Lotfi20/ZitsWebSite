using Newtonsoft.Json;

namespace companyZITS.Services.Helpers
{
    public static class RestHelper
    {
        public static async Task<string> CallRestService(string baseAddress, string resourcePath, HttpMethod method, HttpContent content = null)
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };
            using (HttpClient client = new HttpClient(handler))
            {
                client.BaseAddress = new Uri(baseAddress);

                HttpResponseMessage response = null;

                if (method == HttpMethod.Get)
                {
                    response = await client.GetAsync(resourcePath);
                }
                else if (method == HttpMethod.Post)
                {
                    response = await client.PostAsync(resourcePath, content);
                }
                else if (method == HttpMethod.Put)  
                {
                    response = await client.PutAsync(resourcePath, content);
                }
                else if (method == HttpMethod.Delete)
                {
                    response = await client.DeleteAsync(resourcePath);
                }

                if (response != null && response.IsSuccessStatusCode)
                {
                    string responseContent = await response.Content.ReadAsStringAsync();
                    return responseContent;
                }
                else
                {
                    return null;
                }
            }
        }


        public static async Task<List<T>> GetListAsync<T>(string baseUrl, string endpoint)
        {
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl) };
            var response = await client.GetAsync(endpoint);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<T>>(content);
        }
    }
    public class Status
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public bool Error { get; set; }
        public List<object> ValidationErrors { get; set; }
    }
    public class Data
    {
        public string Message { get; set; }
        public int Code { get; set; }
        public int RefId { get; set; }
    }
    public class SendSMSResponse
    {
        public Status Status { get; set; }
        public Data Data { get; set; }
    }

}
