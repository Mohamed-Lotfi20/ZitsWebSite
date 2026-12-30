using Microsoft.AspNetCore.Http.Connections.Features;
using Microsoft.AspNetCore.SignalR;

namespace companyZITS.EF.Helpers
{
    public class QueryStringUserIdProvider : IUserIdProvider
    {
        public string GetUserId(HubConnectionContext connection)
        {
            // نحاول الحصول على HttpContext من الـ Features
            var httpContextFeature = connection.Features.Get<IHttpContextFeature>();
            var httpContext = httpContextFeature?.HttpContext;

            // نرجّع userId من الـ query string
            return httpContext?.Request?.Query["userId"];
        }
    }
}
