namespace companyZITS.Api.Helpers
{
    public static class ConnectionHelper
    {
        public static string GetDefaultConnectionString()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory()) // Optional: AppContext.BaseDirectory
                .AddJsonFile("appsettings.json")
                .Build();

            return config.GetConnectionString("DefaultConnection");
        }
    }
}
