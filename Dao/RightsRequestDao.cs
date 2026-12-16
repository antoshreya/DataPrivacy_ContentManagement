
using Microsoft.Data.SqlClient;
using DataPrivacyConsentManagement.Entity;
using DataPrivacyConsentManagement.Util;

namespace DataPrivacyConsentManagement.Dao
{
    public class RightsRequestDao : IRightsRequestDao
    {
        public int AddRightsRequest(RightsRequest request)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                INSERT INTO RightsRequest
                (PrincipalID, RequestType, RequestStatus, RequestedAt, DueDate)
                VALUES
                (@PrincipalID, @RequestType, @RequestStatus, @RequestedAt, @DueDate);

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PrincipalID", request.PrincipalID);
            command.Parameters.AddWithValue("@RequestType", request.RequestType);
            command.Parameters.AddWithValue("@RequestStatus", request.RequestStatus);
            command.Parameters.AddWithValue("@RequestedAt", request.RequestedAt);
            command.Parameters.AddWithValue("@DueDate", request.DueDate);

            connection.Open();

            return (int)command.ExecuteScalar()!;
        }

        public RightsRequest? GetRequestById(int requestID)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT RequestID, PrincipalID, RequestType, RequestStatus,
                       RequestedAt, DueDate, CompletedAt, RejectionReason
                FROM RightsRequest
                WHERE RequestID = @RequestID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@RequestID", requestID);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new RightsRequest(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetDateTime(4),
                    reader.GetDateTime(5),
                    reader.IsDBNull(6) ? null : reader.GetDateTime(6),
                    reader.IsDBNull(7) ? null : reader.GetString(7)
                );
            }

            return null;
        }

        public List<RightsRequest> GetRequestsByPrincipalId(int principalID)
        {
            List<RightsRequest> requests = new List<RightsRequest>();

            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT RequestID, PrincipalID, RequestType, RequestStatus,
                       RequestedAt, DueDate, CompletedAt, RejectionReason
                FROM RightsRequest
                WHERE PrincipalID = @PrincipalID
                ORDER BY RequestedAt DESC";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PrincipalID", principalID);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                requests.Add(new RightsRequest(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetDateTime(4),
                    reader.GetDateTime(5),
                    reader.IsDBNull(6) ? null : reader.GetDateTime(6),
                    reader.IsDBNull(7) ? null : reader.GetString(7)
                ));
            }

            return requests;
        }

        public List<RightsRequest> GetAllRequests()
        {
            List<RightsRequest> requests = new List<RightsRequest>();

            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                SELECT RequestID, PrincipalID, RequestType, RequestStatus,
                       RequestedAt, DueDate, CompletedAt, RejectionReason
                FROM RightsRequest
                ORDER BY RequestedAt DESC";

            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                requests.Add(new RightsRequest(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetDateTime(4),
                    reader.GetDateTime(5),
                    reader.IsDBNull(6) ? null : reader.GetDateTime(6),
                    reader.IsDBNull(7) ? null : reader.GetString(7)
                ));
            }

            return requests;
        }

        public bool UpdateRequestStatus(
            int requestID,
            string requestStatus,
            DateTime? completedAt,
            string? rejectionReason)
        {
            using SqlConnection connection = DBConnection.GetConnection();

            string query = @"
                UPDATE RightsRequest
                SET RequestStatus = @RequestStatus,
                    CompletedAt = @CompletedAt,
                    RejectionReason = @RejectionReason
                WHERE RequestID = @RequestID";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@RequestID", requestID);
            command.Parameters.AddWithValue("@RequestStatus", requestStatus);
            command.Parameters.AddWithValue(
                "@CompletedAt",
                (object?)completedAt ?? DBNull.Value);
            command.Parameters.AddWithValue(
                "@RejectionReason",
                (object?)rejectionReason ?? DBNull.Value);

            connection.Open();

            int rowsAffected = command.ExecuteNonQuery();

            return rowsAffected > 0;
        }
    }
}
