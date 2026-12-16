
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Dao
{
    public interface IPurposeDataCategoryDao
    {
        int AddPurposeDataCategory(PurposeDataCategory mapping);

        List<PurposeDataCategory> GetCategoriesByPurposeId(int purposeID);

        List<PurposeDataCategory> GetAllMappings();
    }
}
