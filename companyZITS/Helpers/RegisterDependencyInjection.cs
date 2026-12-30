using companySystem.EF;
using companyZITS.Api.Filters;
using companyZITS.Api.IServices;
using companyZITS.Api.Services;
using companyZITS.Core;
using companyZITS.Core.IRepositories;
using companyZITS.EF;
using companyZITS.EF.Helpers;
using companyZITS.EF.ImportantFunctions;
using companyZITS.EF.MyService;
using companyZITS.EF.Repositories;
using companyZITS.Services.IServices;
using companyZITS.Services.Services;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Localization;

namespace companyZITS.Api.Helpers
{
    public static class RegisterDependencyInjection
    {
        public static void RegisterServices(this IServiceCollection services)
        {
            #region Add Helpers Dependency Injections
            services.AddSingleton<IStringLocalizerFactory, JsonStringLocalizerFactory>();

            #endregion

            #region Add Repositories Dependency Injections
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IUnitOfWorkSystem, UnitOfWorkSystem>();
            services.AddScoped<IAuthService, AuthService>();
            #endregion

            #region Add Services Dependency Injections
            services.AddScoped<ISmsService, SmsService>();
            services.AddScoped<IImageService, ImageService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IMobileNotificationService, MobileNotificationService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<PhoneVerifyService, PhoneVerifyService>();
            services.AddScoped<ReportService, ReportService>();
            services.AddScoped<RegisterFun>();
            services.AddHttpContextAccessor();
            services.AddScoped<ContactsFunctions>();
            services.AddSingleton<IUserIdProvider, QueryStringUserIdProvider>();
            services.AddScoped<IValidationResponseFactory, ValidationResponseFactory>();
            services.AddScoped<ValidationFilter>();

            #endregion
        }
    }
}
