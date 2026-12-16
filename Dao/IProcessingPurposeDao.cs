
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Dao
{
    public interface IProcessingPurposeDao
    {
        int AddPurpose(ProcessingPurpose purpose);

        ProcessingPurpose? GetPurposeById(int purposeID);

        List<ProcessingPurpose> GetAllPurposes();
    }
}
