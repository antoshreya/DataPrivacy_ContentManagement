
using Microsoft.Data.SqlClient;
using DataPrivacyConsentManagement.Entity;
using DataPrivacyConsentManagement.Util;

namespace DataPrivacyConsentManagement.Dao
{
    public class ProcessingPurposeDao : IProcessingPurposeDao
    {
        public int AddPurpose(ProcessingPurpose purpose)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                INSERT INTO ProcessingPurpose
                (PurposeName, Description, IsActive)
                VALUES
                (@PurposeName, @Description, @IsActive);

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PurposeName", purpose.PurposeName);
            command.Parameters.AddWithValue(
                "@Description",
                (object?)purpose.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsActive", purpose.IsActive);

            connection.Open();

            return (int)command.ExecuteScalar()!;
        }

        public ProcessingPurpose? GetPurposeById(int purposeID)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT PurposeID, PurposeName, Description, IsActive
                FROM ProcessingPurpose
                WHERE PurposeID = @PurposeID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PurposeID", purposeID);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new ProcessingPurpose(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.IsDBNull(2) ? null : reader.GetString(2),
                    reader.GetBoolean(3)
                );
            }

            return null;
        }

        public List<ProcessingPurpose> GetAllPurposes()
        {
            List<ProcessingPurpose> purposes = new List<ProcessingPurpose>();

            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT PurposeID, PurposeName, Description, IsActive
                FROM ProcessingPurpose
                ORDER BY PurposeID";

            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                purposes.Add(new ProcessingPurpose(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.IsDBNull(2) ? null : reader.GetString(2),
                    reader.GetBoolean(3)
                ));
            }

            return purposes;
        }
    }
}
