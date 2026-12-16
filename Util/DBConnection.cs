
using Microsoft.Data.SqlClient;

namespace DataPrivacyConsentManagement.Util
{
    public class DBConnection
    {
        private static readonly string ConnectionString =
            PropertyUtil.GetConnectionString();

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
