
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Dao
{
    public interface IConsentRecordDao
    {
        int AddConsent(ConsentRecord consent);

        ConsentRecord? GetConsentById(int consentID);

        List<ConsentRecord> GetConsentsByPrincipalId(int principalID);

        ConsentRecord? GetLatestConsent(int principalID, int purposeID);

        bool WithdrawConsent(int consentID, DateTime withdrawnAt);
    }
}
