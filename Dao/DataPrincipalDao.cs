
using Microsoft.Data.SqlClient;
using DataPrivacyConsentManagement.Entity;
using DataPrivacyConsentManagement.Util;

namespace DataPrivacyConsentManagement.Dao
{
    public class DataPrincipalDao : IDataPrincipalDao
    {
        public int AddPrincipal(DataPrincipal principal)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                INSERT INTO DataPrincipal
                (FullName, Email, PhoneNumber)
                VALUES
                (@FullName, @Email, @PhoneNumber);

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@FullName", principal.FullName);
            command.Parameters.AddWithValue("@Email", principal.Email);
            command.Parameters.AddWithValue(
                "@PhoneNumber",
                (object?)principal.PhoneNumber ?? DBNull.Value);

            connection.Open();

            return (int)command.ExecuteScalar()!;
        }

        public DataPrincipal? GetPrincipalById(int principalID)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT PrincipalID, FullName, Email, PhoneNumber, CreatedAt
                FROM DataPrincipal
                WHERE PrincipalID = @PrincipalID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PrincipalID", principalID);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new DataPrincipal(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.IsDBNull(3) ? null : reader.GetString(3),
                    reader.GetDateTime(4)
                );
            }

            return null;
        }

        public List<DataPrincipal> GetAllPrincipals()
        {
            List<DataPrincipal> principals = new List<DataPrincipal>();

            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT PrincipalID, FullName, Email, PhoneNumber, CreatedAt
                FROM DataPrincipal
                ORDER BY PrincipalID";

            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                principals.Add(new DataPrincipal(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.IsDBNull(3) ? null : reader.GetString(3),
                    reader.GetDateTime(4)
                ));
            }

            return principals;
        }
    }
}
