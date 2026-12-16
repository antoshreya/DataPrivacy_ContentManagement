
using DataPrivacyConsentManagement.Dao;
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Service
{
    public class DataCategoryService : IDataCategoryService
    {
        private readonly IDataCategoryDao _dataCategoryDao;

        public DataCategoryService(IDataCategoryDao dataCategoryDao)
        {
            _dataCategoryDao = dataCategoryDao;
        }

        public int AddCategory(DataCategory category)
        {
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category));
            }

            if (string.IsNullOrWhiteSpace(category.CategoryName))
            {
                throw new ArgumentException("Category name is required.");
            }

            return _dataCategoryDao.AddCategory(category);
        }

        public DataCategory? GetCategoryById(int categoryID)
        {
            if (categoryID <= 0)
            {
                throw new ArgumentException("Category ID must be greater than zero.");
            }

            return _dataCategoryDao.GetCategoryById(categoryID);
        }

        public List<DataCategory> GetAllCategories()
        {
            return _dataCategoryDao.GetAllCategories();
        }
    }
}
