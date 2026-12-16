
using DataPrivacyConsentManagement.Dao;
using DataPrivacyConsentManagement.Entity;
using DataPrivacyConsentManagement.Exception;

namespace DataPrivacyConsentManagement.Service
{
    public class RetentionPolicyService : IRetentionPolicyService
    {
        private readonly IRetentionPolicyDao _retentionPolicyDao;

        public RetentionPolicyService(IRetentionPolicyDao retentionPolicyDao)
        {
            _retentionPolicyDao = retentionPolicyDao;
        }

        public int AddRetentionPolicy(RetentionPolicy policy)
        {
            if (policy == null)
            {
                throw new ArgumentNullException(nameof(policy));
            }

            if (string.IsNullOrWhiteSpace(policy.PolicyName))
            {
                throw new ArgumentException(
                    "Retention policy name is required.");
            }

            if (policy.RetentionPeriodDays <= 0)
            {
                throw new BusinessRuleViolationException(
                    "Retention period must be greater than zero.");
            }

            return _retentionPolicyDao.AddRetentionPolicy(policy);
        }

        public RetentionPolicy? GetPolicyById(int policyID)
        {
            if (policyID <= 0)
            {
                throw new ArgumentException(
                    "Policy ID must be greater than zero.");
            }

            return _retentionPolicyDao.GetPolicyById(policyID);
        }

        public List<RetentionPolicy> GetAllPolicies()
        {
            return _retentionPolicyDao.GetAllPolicies();
        }
    }
}
