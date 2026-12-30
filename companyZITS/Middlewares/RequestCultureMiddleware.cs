using Microsoft.AspNetCore.Localization;
using System.Globalization;

namespace companyZITS.Api.Middlewares
{
    public class RequestCultureMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestCultureMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var currentLanguage = context.Request.Cookies[CookieRequestCultureProvider.DefaultCookieName];
            var browserLanguage = context.Request.Headers["Accept-Language"].ToString();

            string languageCode = !string.IsNullOrEmpty(browserLanguage) ? browserLanguage[..2] : "ar";

            if (string.IsNullOrEmpty(currentLanguage))
            {
                var culture = languageCode == "ar" ? "ar-EG" : "en-US";

                var requestCulture = new RequestCulture(culture, culture);
                context.Features.Set<IRequestCultureFeature>(new RequestCultureFeature(requestCulture, null));

                CultureInfo.CurrentCulture = new CultureInfo(culture);
                CultureInfo.CurrentUICulture = new CultureInfo(culture);
            }

            await _next(context);
        }
    }
}
