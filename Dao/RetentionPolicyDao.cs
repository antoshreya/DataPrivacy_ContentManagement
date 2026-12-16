
using Microsoft.Data.SqlClient;
using DataPrivacyConsentManagement.Entity;
using DataPrivacyConsentManagement.Util;

namespace DataPrivacyConsentManagement.Dao
{
    public class RetentionPolicyDao : IRetentionPolicyDao
    {
        public int AddRetentionPolicy(RetentionPolicy policy)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                INSERT INTO RetentionPolicy
                (PolicyName, RetentionPeriodDays, LegalRetentionRequired, Description)
                VALUES
                (@PolicyName, @RetentionPeriodDays, @LegalRetentionRequired, @Description);

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PolicyName", policy.PolicyName);
            command.Parameters.AddWithValue(
                "@RetentionPeriodDays", policy.RetentionPeriodDays);
            command.Parameters.AddWithValue(
                "@LegalRetentionRequired", policy.LegalRetentionRequired);
            command.Parameters.AddWithValue(
                "@Description",
                (object?)policy.Description ?? DBNull.Value);

            connection.Open();

            return (int)command.ExecuteScalar()!;
        }

        public RetentionPolicy? GetPolicyById(int policyID)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT PolicyID, PolicyName, RetentionPeriodDays,
                       LegalRetentionRequired, Description
                FROM RetentionPolicy
                WHERE PolicyID = @PolicyID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PolicyID", policyID);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new RetentionPolicy(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetInt32(2),
                    reader.GetBoolean(3),
                    reader.IsDBNull(4) ? null : reader.GetString(4)
                );
            }

            return null;
        }

        public List<RetentionPolicy> GetAllPolicies()
        {
            List<RetentionPolicy> policies = new List<RetentionPolicy>();

            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT PolicyID, PolicyName, RetentionPeriodDays,
                       LegalRetentionRequired, Description
                FROM RetentionPolicy
                ORDER BY PolicyID";

            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                policies.Add(new RetentionPolicy(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetInt32(2),
                    reader.GetBoolean(3),
                    reader.IsDBNull(4) ? null : reader.GetString(4)
                ));
            }

            return policies;
        }
    }
}
