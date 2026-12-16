
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Service
{
    public interface IRetentionPolicyService
    {
        int AddRetentionPolicy(RetentionPolicy policy);

        RetentionPolicy? GetPolicyById(int policyID);

        List<RetentionPolicy> GetAllPolicies();
    }
}
