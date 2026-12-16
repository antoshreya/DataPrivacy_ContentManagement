
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Service
{
    public interface IRightsRequestService
    {
        int SubmitRequest(int principalID, string requestType);

        RightsRequest? GetRequestById(int requestID);

        List<RightsRequest> GetRequestsByPrincipalId(int principalID);

        List<RightsRequest> GetAllRequests();

        void UpdateRequestStatus(int requestID, string requestStatus);

        void ProcessOverdueRequests();

        void ProcessErasureRequest(int requestID);
    }
}
