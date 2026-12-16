
using Microsoft.Extensions.Configuration;

namespace DataPrivacyConsentManagement.Util
{
    public class PropertyUtil
    {
        private static readonly IConfiguration Configuration;

        static PropertyUtil()
        {
            Configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }

        public static string GetConnectionString()
        {
            return Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Database connection string is missing.");
        }
    }
}
