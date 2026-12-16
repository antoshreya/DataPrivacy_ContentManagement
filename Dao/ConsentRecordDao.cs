
using Microsoft.Data.SqlClient;
using DataPrivacyConsentManagement.Entity;
using DataPrivacyConsentManagement.Util;

namespace DataPrivacyConsentManagement.Dao
{
    public class ConsentRecordDao : IConsentRecordDao
    {
        public int AddConsent(ConsentRecord consent)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                INSERT INTO ConsentRecord
                (PrincipalID, PurposeID, ConsentStatus, GivenAt, ExpiresAt)
                VALUES
                (@PrincipalID, @PurposeID, @ConsentStatus, @GivenAt, @ExpiresAt);

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PrincipalID", consent.PrincipalID);
            command.Parameters.AddWithValue("@PurposeID", consent.PurposeID);
            command.Parameters.AddWithValue("@ConsentStatus", consent.ConsentStatus);
            command.Parameters.AddWithValue("@GivenAt", consent.GivenAt);
            command.Parameters.AddWithValue(
                "@ExpiresAt",
                (object?)consent.ExpiresAt ?? DBNull.Value);

            connection.Open();

            return (int)command.ExecuteScalar()!;
        }

        public ConsentRecord? GetConsentById(int consentID)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT ConsentID, PrincipalID, PurposeID,
                       ConsentStatus, GivenAt, WithdrawnAt, ExpiresAt
                FROM ConsentRecord
                WHERE ConsentID = @ConsentID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ConsentID", consentID);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new ConsentRecord(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetInt32(2),
                    reader.GetString(3),
                    reader.GetDateTime(4),
                    reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                    reader.IsDBNull(6) ? null : reader.GetDateTime(6)
                );
            }

            return null;
        }

        public List<ConsentRecord> GetConsentsByPrincipalId(int principalID)
        {
            List<ConsentRecord> consents = new List<ConsentRecord>();

            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT ConsentID, PrincipalID, PurposeID,
                       ConsentStatus, GivenAt, WithdrawnAt, ExpiresAt
                FROM ConsentRecord
                WHERE PrincipalID = @PrincipalID
                ORDER BY GivenAt DESC";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PrincipalID", principalID);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                consents.Add(new ConsentRecord(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetInt32(2),
                    reader.GetString(3),
                    reader.GetDateTime(4),
                    reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                    reader.IsDBNull(6) ? null : reader.GetDateTime(6)
                ));
            }

            return consents;
        }

        public ConsentRecord? GetLatestConsent(int principalID, int purposeID)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT TOP 1 ConsentID, PrincipalID, PurposeID,
                       ConsentStatus, GivenAt, WithdrawnAt, ExpiresAt
                FROM ConsentRecord
                WHERE PrincipalID = @PrincipalID
                  AND PurposeID = @PurposeID
                ORDER BY GivenAt DESC, ConsentID DESC";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PrincipalID", principalID);
            command.Parameters.AddWithValue("@PurposeID", purposeID);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new ConsentRecord(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetInt32(2),
                    reader.GetString(3),
                    reader.GetDateTime(4),
                    reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                    reader.IsDBNull(6) ? null : reader.GetDateTime(6)
                );
            }

            return null;
        }

        public bool WithdrawConsent(int consentID, DateTime withdrawnAt)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                UPDATE ConsentRecord
                SET ConsentStatus = 'Withdrawn',
                    WithdrawnAt = @WithdrawnAt
                WHERE ConsentID = @ConsentID
                  AND ConsentStatus = 'Active'";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ConsentID", consentID);
            command.Parameters.AddWithValue("@WithdrawnAt", withdrawnAt);

            connection.Open();

            int rowsAffected = command.ExecuteNonQuery();

            return rowsAffected > 0;
        }
    }
}
