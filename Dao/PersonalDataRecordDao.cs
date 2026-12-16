
using Microsoft.Data.SqlClient;
using DataPrivacyConsentManagement.Entity;
using DataPrivacyConsentManagement.Util;

namespace DataPrivacyConsentManagement.Dao
{
    public class PersonalDataRecordDao : IPersonalDataRecordDao
    {
        public int AddPersonalDataRecord(PersonalDataRecord record)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                INSERT INTO PersonalDataRecord
                (PrincipalID, CategoryID, PolicyID, RecordDescription,
                 CreatedAt, RetentionEndDate, IsErased)
                VALUES
                (@PrincipalID, @CategoryID, @PolicyID, @RecordDescription,
                 @CreatedAt, @RetentionEndDate, @IsErased);

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PrincipalID", record.PrincipalID);
            command.Parameters.AddWithValue("@CategoryID", record.CategoryID);
            command.Parameters.AddWithValue("@PolicyID", record.PolicyID);
            command.Parameters.AddWithValue(
                "@RecordDescription",
                (object?)record.RecordDescription ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", record.CreatedAt);
            command.Parameters.AddWithValue("@RetentionEndDate", record.RetentionEndDate);
            command.Parameters.AddWithValue("@IsErased", record.IsErased);

            connection.Open();

            return (int)command.ExecuteScalar()!;
        }

        public PersonalDataRecord? GetRecordById(int recordID)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT RecordID, PrincipalID, CategoryID, PolicyID,
                       RecordDescription, CreatedAt, RetentionEndDate, IsErased
                FROM PersonalDataRecord
                WHERE RecordID = @RecordID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@RecordID", recordID);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new PersonalDataRecord(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetInt32(2),
                    reader.GetInt32(3),
                    reader.IsDBNull(4) ? null : reader.GetString(4),
                    reader.GetDateTime(5),
                    reader.GetDateTime(6),
                    reader.GetBoolean(7)
                );
            }

            return null;
        }

        public List<PersonalDataRecord> GetRecordsByPrincipalId(int principalID)
        {
            List<PersonalDataRecord> records = new List<PersonalDataRecord>();

            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT RecordID, PrincipalID, CategoryID, PolicyID,
                       RecordDescription, CreatedAt, RetentionEndDate, IsErased
                FROM PersonalDataRecord
                WHERE PrincipalID = @PrincipalID
                ORDER BY RecordID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PrincipalID", principalID);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                records.Add(new PersonalDataRecord(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetInt32(2),
                    reader.GetInt32(3),
                    reader.IsDBNull(4) ? null : reader.GetString(4),
                    reader.GetDateTime(5),
                    reader.GetDateTime(6),
                    reader.GetBoolean(7)
                ));
            }

            return records;
        }

        public List<PersonalDataRecord> GetAllRecords()
        {
            List<PersonalDataRecord> records = new List<PersonalDataRecord>();

            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT RecordID, PrincipalID, CategoryID, PolicyID,
                       RecordDescription, CreatedAt, RetentionEndDate, IsErased
                FROM PersonalDataRecord
                ORDER BY RecordID";

            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                records.Add(new PersonalDataRecord(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetInt32(2),
                    reader.GetInt32(3),
                    reader.IsDBNull(4) ? null : reader.GetString(4),
                    reader.GetDateTime(5),
                    reader.GetDateTime(6),
                    reader.GetBoolean(7)
                ));
            }

            return records;
        }

        public List<PersonalDataRecord> GetExpiredRecords()
        {
            List<PersonalDataRecord> records = new List<PersonalDataRecord>();

            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT RecordID, PrincipalID, CategoryID, PolicyID,
                       RecordDescription, CreatedAt, RetentionEndDate, IsErased
                FROM PersonalDataRecord
                WHERE RetentionEndDate < GETDATE()
                  AND IsErased = 0
                ORDER BY RetentionEndDate";

            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                records.Add(new PersonalDataRecord(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetInt32(2),
                    reader.GetInt32(3),
                    reader.IsDBNull(4) ? null : reader.GetString(4),
                    reader.GetDateTime(5),
                    reader.GetDateTime(6),
                    reader.GetBoolean(7)
                ));
            }

            return records;
        }

        public bool MarkRecordAsErased(int recordID)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
        UPDATE PersonalDataRecord
        SET IsErased = 1
        WHERE RecordID = @RecordID
          AND IsErased = 0
          AND NOT EXISTS
          (
              SELECT 1
              FROM RetentionPolicy
              WHERE RetentionPolicy.PolicyID =
                    PersonalDataRecord.PolicyID
                AND LegalRetentionRequired = 1
          )";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@RecordID", recordID);

            connection.Open();

            int rowsAffected = command.ExecuteNonQuery();

            return rowsAffected > 0;
        }

    }
}
