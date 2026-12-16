
namespace DataPrivacyConsentManagement.Entity
{
    public class ConsentRecord
    {
        private int _consentID;
        private int _principalID;
        private int _purposeID;
        private string _consentStatus = string.Empty;
        private DateTime _givenAt;
        private DateTime? _withdrawnAt;
        private DateTime? _expiresAt;

        public int ConsentID
        {
            get { return _consentID; }
            set { _consentID = value; }
        }

        public int PrincipalID
        {
            get { return _principalID; }
            set { _principalID = value; }
        }

        public int PurposeID
        {
            get { return _purposeID; }
            set { _purposeID = value; }
        }

        public string ConsentStatus
        {
            get { return _consentStatus; }
            set { _consentStatus = value; }
        }

        public DateTime GivenAt
        {
            get { return _givenAt; }
            set { _givenAt = value; }
        }

        public DateTime? WithdrawnAt
        {
            get { return _withdrawnAt; }
            set { _withdrawnAt = value; }
        }

        public DateTime? ExpiresAt
        {
            get { return _expiresAt; }
            set { _expiresAt = value; }
        }

        public ConsentRecord()
        {
        }

        public ConsentRecord(
            int consentID,
            int principalID,
            int purposeID,
            string consentStatus,
            DateTime givenAt,
            DateTime? withdrawnAt,
            DateTime? expiresAt)
        {
            _consentID = consentID;
            _principalID = principalID;
            _purposeID = purposeID;
            _consentStatus = consentStatus;
            _givenAt = givenAt;
            _withdrawnAt = withdrawnAt;
            _expiresAt = expiresAt;
        }
    }
}
