
using Microsoft.Data.SqlClient;
using DataPrivacyConsentManagement.Entity;
using DataPrivacyConsentManagement.Util;

namespace DataPrivacyConsentManagement.Dao
{
    public class ReportDao : IReportDao
    {
        public List<ConsentRateReport> GetConsentRateByPurpose()
        {
            List<ConsentRateReport> reportRows = new List<ConsentRateReport>();

            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT
                    PurposeName,
                    COUNT(ConsentID) AS TotalConsents,

                    SUM(CASE
                        WHEN ConsentStatus = 'Active'
                             AND (ExpiresAt IS NULL OR ExpiresAt > GETDATE())
                        THEN 1
                        ELSE 0
                    END) AS ActiveConsents,

                    ISNULL(CAST(
                        SUM(CASE
                            WHEN ConsentStatus = 'Active'
                                 AND (ExpiresAt IS NULL OR ExpiresAt > GETDATE())
                            THEN 1.0
                            ELSE 0
                        END) * 100 / NULLIF(COUNT(ConsentID), 0)
                        AS DECIMAL(5,2)
                    ), 0.00) AS ConsentRate

                FROM vw_ConsentDetails
                GROUP BY PurposeName
                ORDER BY PurposeName";

            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                reportRows.Add(new ConsentRateReport(
                    reader.GetString(0),
                    reader.GetInt32(1),
                    reader.GetInt32(2),
                    reader.IsDBNull(3) ? 0m : reader.GetDecimal(3)
                ));
            }

            return reportRows;
        }
    }
}
