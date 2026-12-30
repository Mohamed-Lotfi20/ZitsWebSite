using companyZITS.Api.Hubs;
using companyZITS.Api.Middlewares;
using companyZITS.EF.Helpers;
using Serilog;
using Swashbuckle.AspNetCore.SwaggerUI;
using Microsoft.Extensions.FileProviders;


namespace companyZITS.Api.Helpers
{
    public static class WebApplicationExtension
    {
        public static WebApplication ConfigurePipeline(this WebApplication app)
        {
            //if (app.Environment.IsDevelopment())
            //{
            //    app.UseSwagger();
            //    app.UseSwaggerUI(c =>
            //    {
            //        c.DocExpansion(DocExpansion.None);
            //    });
            //}
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.DocExpansion(DocExpansion.None);
            });

            app.UseDeveloperExceptionPage();

            app.UseCors("AllowAll");
            app.UseSerilogRequestLogging();
            app.UseHttpsRedirection();

            var supportedCultures = new[] { "en-US", "ar-EG" };
            var localizationOptions = new RequestLocalizationOptions()
                .AddSupportedCultures(supportedCultures)
                .SetDefaultCulture(supportedCultures[1]);

            app.UseRequestLocalization(localizationOptions);
            app.UseMiddleware<RequestCultureMiddleware>();

            app.UseStaticFiles();

            var uploadedFilesPath = Path.Combine(Directory.GetCurrentDirectory(), "UploadedFiles");
            if (!Directory.Exists(uploadedFilesPath))
            {
                Directory.CreateDirectory(uploadedFilesPath);
            }

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(uploadedFilesPath),
                RequestPath = "/UploadedFiles"
            });

            app.UseAuthorization();

            app.MapControllers();
            app.MapHub<SignalRHelpr>("/SignalRHelpr");
            app.MapHub<DeliveryOrdersHub>("/hubs/delivery-orders");

            return app;
        }
    }
}
