
using Microsoft.Data.SqlClient;
using DataPrivacyConsentManagement.Entity;
using DataPrivacyConsentManagement.Util;

namespace DataPrivacyConsentManagement.Dao
{
    public class DataCategoryDao : IDataCategoryDao
    {
        public int AddCategory(DataCategory category)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                INSERT INTO DataCategory
                (CategoryName, Description)
                VALUES
                (@CategoryName, @Description);

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CategoryName", category.CategoryName);
            command.Parameters.AddWithValue(
                "@Description",
                (object?)category.Description ?? DBNull.Value);

            connection.Open();

            return (int)command.ExecuteScalar()!;
        }

        public DataCategory? GetCategoryById(int categoryID)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT CategoryID, CategoryName, Description
                FROM DataCategory
                WHERE CategoryID = @CategoryID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CategoryID", categoryID);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new DataCategory(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.IsDBNull(2) ? null : reader.GetString(2)
                );
            }

            return null;
        }

        public List<DataCategory> GetAllCategories()
        {
            List<DataCategory> categories = new List<DataCategory>();

            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT CategoryID, CategoryName, Description
                FROM DataCategory
                ORDER BY CategoryID";

            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                categories.Add(new DataCategory(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.IsDBNull(2) ? null : reader.GetString(2)
                ));
            }

            return categories;
        }
    }
}
