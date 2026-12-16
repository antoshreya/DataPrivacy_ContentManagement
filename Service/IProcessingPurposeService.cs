
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Service
{
    public interface IProcessingPurposeService
    {
        int AddPurpose(ProcessingPurpose purpose);

        ProcessingPurpose? GetPurposeById(int purposeID);

        List<ProcessingPurpose> GetAllPurposes();
    }
}
