
namespace DataPrivacyConsentManagement.Entity
{
    public class RetentionPolicy
    {
        private int _policyID;
        private string _policyName = string.Empty;
        private int _retentionPeriodDays;
        private bool _legalRetentionRequired;
        private string? _description;

        public int PolicyID
        {
            get { return _policyID; }
            set { _policyID = value; }
        }

        public string PolicyName
        {
            get { return _policyName; }
            set { _policyName = value; }
        }

        public int RetentionPeriodDays
        {
            get { return _retentionPeriodDays; }
            set { _retentionPeriodDays = value; }
        }

        public bool LegalRetentionRequired
        {
            get { return _legalRetentionRequired; }
            set { _legalRetentionRequired = value; }
        }

        public string? Description
        {
            get { return _description; }
            set { _description = value; }
        }

        public RetentionPolicy()
        {
        }

        public RetentionPolicy(
            int policyID,
            string policyName,
            int retentionPeriodDays,
            bool legalRetentionRequired,
            string? description)
        {
            _policyID = policyID;
            _policyName = policyName;
            _retentionPeriodDays = retentionPeriodDays;
            _legalRetentionRequired = legalRetentionRequired;
            _description = description;
        }
    }
}
