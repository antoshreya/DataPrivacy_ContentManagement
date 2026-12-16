
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Dao
{
    public interface IRetentionPolicyDao
    {
        int AddRetentionPolicy(RetentionPolicy policy);

        RetentionPolicy? GetPolicyById(int policyID);

        List<RetentionPolicy> GetAllPolicies();
    }
}
