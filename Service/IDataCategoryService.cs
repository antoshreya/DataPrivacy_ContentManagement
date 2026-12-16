
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Service
{
    public interface IDataCategoryService
    {
        int AddCategory(DataCategory category);

        DataCategory? GetCategoryById(int categoryID);

        List<DataCategory> GetAllCategories();
    }
}
