namespace DataPrivacyConsentManagement.Entity
{
    public class ConsentRateReport
    {
        private string _purposeName = string.Empty;
        private int _totalConsents;
        private int _activeConsents;
        private decimal _consentRate;

        public string PurposeName
        {
            get { return _purposeName; }
            set { _purposeName = value; }
        }

        public int TotalConsents
        {
            get { return _totalConsents; }
            set { _totalConsents = value; }
        }

        public int ActiveConsents
        {
            get { return _activeConsents; }
            set { _activeConsents = value; }
        }

        public decimal ConsentRate
        {
            get { return _consentRate; }
            set { _consentRate = value; }
        }

        public ConsentRateReport()
        {
        }

        public ConsentRateReport(
            string purposeName,
            int totalConsents,
            int activeConsents,
            decimal consentRate)
        {
            _purposeName = purposeName;
            _totalConsents = totalConsents;
            _activeConsents = activeConsents;
            _consentRate = consentRate;
        }
    }
}
