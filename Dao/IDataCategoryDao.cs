
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Dao
{
    public interface IDataCategoryDao
    {
        int AddCategory(DataCategory category);

        DataCategory? GetCategoryById(int categoryID);

        List<DataCategory> GetAllCategories();
    }
}
