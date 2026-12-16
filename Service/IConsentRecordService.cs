
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Service
{
    public interface IConsentRecordService
    {
        int GiveConsent(ConsentRecord consent);

        ConsentRecord? GetConsentById(int consentID);

        List<ConsentRecord> GetConsentsByPrincipalId(int principalID);

        void WithdrawConsent(int consentID);

        bool IsProcessingAllowed(int principalID, int purposeID);
    }
}
