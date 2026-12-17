

using DataPrivacyConsentManagement.Dao;
using DataPrivacyConsentManagement.Entity;
using DataPrivacyConsentManagement.Exception;

namespace DataPrivacyConsentManagement.Service
{
    public class ConsentRecordService : IConsentRecordService
    {
        private readonly IConsentRecordDao _consentRecordDao;
        private readonly IProcessingPurposeDao _processingPurposeDao;
        private readonly IDataPrincipalDao _dataPrincipalDao;

        public ConsentRecordService(
            IConsentRecordDao consentRecordDao,
            IProcessingPurposeDao processingPurposeDao,
            IDataPrincipalDao dataPrincipalDao)
        {
            _consentRecordDao = consentRecordDao;
            _processingPurposeDao = processingPurposeDao;
            _dataPrincipalDao = dataPrincipalDao;
        }

        public int GiveConsent(ConsentRecord consent)
        {
            if (consent == null)
            {
                throw new ArgumentNullException(nameof(consent));
            }

            if (consent.PrincipalID <= 0)
            {
                throw new ArgumentException(
                    "Customer ID must be greater than zero.");
            }

            DataPrincipal? principal =
                _dataPrincipalDao.GetPrincipalById(consent.PrincipalID);

            if (principal == null)
            {
                throw new PrincipalNotFoundException(
                    "Data Principal was not found.");
            }

            if (consent.PurposeID <= 0)
            {
                throw new ArgumentException(
                    "Purpose ID must be greater than zero.");
            }

            ProcessingPurpose? purpose =
                _processingPurposeDao.GetPurposeById(consent.PurposeID);

            if (purpose == null)
            {
                throw new BusinessRuleViolationException(
                    "Processing purpose was not found.");
            }

            if (!purpose.IsActive)
            {
                throw new BusinessRuleViolationException(
                    "Cannot give consent for an inactive processing purpose.");
            }

            List<ConsentRecord> existingConsents =
                _consentRecordDao.GetConsentsByPrincipalId(consent.PrincipalID);

            foreach (ConsentRecord existingConsent in existingConsents)
            {
                bool isNotExpired = !existingConsent.ExpiresAt.HasValue ||
                                    existingConsent.ExpiresAt.Value > DateTime.Now;

                if (existingConsent.PurposeID == consent.PurposeID &&
                    existingConsent.ConsentStatus == "Active" &&
                    isNotExpired)
                {
                    throw new BusinessRuleViolationException(
                        "An active consent already exists for this principal and purpose.");
                }
            }

            consent.ConsentStatus = "Active";
            consent.GivenAt = DateTime.Now;
            consent.WithdrawnAt = null;
            consent.ExpiresAt = consent.GivenAt.AddDays(365);
            Console.WriteLine($"DEBUG - GivenAt: {consent.GivenAt}");
            Console.WriteLine($"DEBUG - ExpiresAt: {consent.ExpiresAt}");

            return _consentRecordDao.AddConsent(consent);
        }

        public ConsentRecord? GetConsentById(int consentID)
        {
            if (consentID <= 0)
            {
                throw new ArgumentException(
                    "Consent ID must be greater than zero.");
            }

            return _consentRecordDao.GetConsentById(consentID);
        }

        public List<ConsentRecord> GetConsentsByPrincipalId(int principalID)
        {
            if (principalID <= 0)
            {
                throw new ArgumentException(
                    "Customer ID must be greater than zero.");
            }

            return _consentRecordDao.GetConsentsByPrincipalId(principalID);
        }

        public void WithdrawConsent(int consentID)
        {
            if (consentID <= 0)
            {
                throw new ArgumentException(
                    "Consent ID must be greater than zero.");
            }

            ConsentRecord? consent =
                _consentRecordDao.GetConsentById(consentID);

            if (consent == null)
            {
                throw new ConsentNotFoundException(
                    "Consent record was not found.");
            }

            if (consent.ConsentStatus != "Active")
            {
                throw new BusinessRuleViolationException(
                    "Only active consent can be withdrawn.");
            }

            if (consent.ExpiresAt.HasValue &&
                consent.ExpiresAt.Value <= DateTime.Now)
            {
                throw new BusinessRuleViolationException(
                    "Cannot withdraw an expired consent.");
            }

            bool updated = _consentRecordDao.WithdrawConsent(
                consentID, DateTime.Now);

            if (!updated)
            {
                throw new BusinessRuleViolationException(
                    "Consent could not be withdrawn.");
            }
        }

        public bool IsProcessingAllowed(int principalID, int purposeID)
        {
            if (principalID <= 0 || purposeID <= 0)
            {
                throw new ArgumentException(
                    "Customer ID and purpose ID must be greater than zero.");
            }

            ProcessingPurpose? purpose =
                _processingPurposeDao.GetPurposeById(purposeID);

            if (purpose == null || !purpose.IsActive)
            {
                return false;
            }

            ConsentRecord? consent =
                _consentRecordDao.GetLatestConsent(principalID, purposeID);

            if (consent == null)
            {
                return false;
            }

            if (consent.ConsentStatus != "Active")
            {
                return false;
            }

            if (consent.ExpiresAt.HasValue &&
                consent.ExpiresAt.Value <= DateTime.Now)
            {
                return false;
            }

            return true;
        }
    }
}
