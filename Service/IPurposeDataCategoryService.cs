
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Service
{
    public interface IPurposeDataCategoryService
    {
        int AddPurposeDataCategory(PurposeDataCategory mapping);

        List<PurposeDataCategory> GetCategoriesByPurposeId(int purposeID);

        List<PurposeDataCategory> GetAllMappings();
    }
}
