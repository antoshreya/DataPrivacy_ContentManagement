
using Microsoft.Data.SqlClient;
using DataPrivacyConsentManagement.Entity;
using DataPrivacyConsentManagement.Util;

namespace DataPrivacyConsentManagement.Dao
{
    public class PurposeDataCategoryDao : IPurposeDataCategoryDao
    {
        public int AddPurposeDataCategory(PurposeDataCategory mapping)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                INSERT INTO PurposeDataCategory
                (PurposeID, CategoryID)
                VALUES
                (@PurposeID, @CategoryID);

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PurposeID", mapping.PurposeID);
            command.Parameters.AddWithValue("@CategoryID", mapping.CategoryID);

            connection.Open();

            return (int)command.ExecuteScalar()!;
        }

        public List<PurposeDataCategory> GetCategoriesByPurposeId(int purposeID)
        {
            List<PurposeDataCategory> mappings = new List<PurposeDataCategory>();

            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT PurposeCategoryID, PurposeID, CategoryID
                FROM PurposeDataCategory
                WHERE PurposeID = @PurposeID
                ORDER BY PurposeCategoryID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PurposeID", purposeID);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                mappings.Add(new PurposeDataCategory(
                    reader.GetInt32(1),
                    reader.GetInt32(2)
                ));
            }

            return mappings;
        }

        public List<PurposeDataCategory> GetAllMappings()
        {
            List<PurposeDataCategory> mappings = new List<PurposeDataCategory>();

            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT PurposeCategoryID, PurposeID, CategoryID
                FROM PurposeDataCategory
                ORDER BY PurposeCategoryID";

            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                mappings.Add(new PurposeDataCategory(
                    reader.GetInt32(1),
                    reader.GetInt32(2)
                ));
            }

            return mappings;
        }
    }
}
