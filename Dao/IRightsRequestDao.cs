
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Dao
{
    public interface IRightsRequestDao
    {
        int AddRightsRequest(RightsRequest request);

        RightsRequest? GetRequestById(int requestID);

        List<RightsRequest> GetRequestsByPrincipalId(int principalID);

        List<RightsRequest> GetAllRequests();

        bool UpdateRequestStatus(
            int requestID,
            string requestStatus,
            DateTime? completedAt,
            string? rejectionReason);
    }
}
