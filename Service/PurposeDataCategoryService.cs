
using DataPrivacyConsentManagement.Dao;
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Service
{
    public class PurposeDataCategoryService : IPurposeDataCategoryService
    {
        private readonly IPurposeDataCategoryDao _purposeDataCategoryDao;

        public PurposeDataCategoryService(
            IPurposeDataCategoryDao purposeDataCategoryDao)
        {
            _purposeDataCategoryDao = purposeDataCategoryDao;
        }

        public int AddPurposeDataCategory(PurposeDataCategory mapping)
        {
            if (mapping == null)
            {
                throw new ArgumentNullException(nameof(mapping));
            }

            if (mapping.PurposeID <= 0)
            {
                throw new ArgumentException("Purpose ID must be greater than zero.");
            }

            if (mapping.CategoryID <= 0)
            {
                throw new ArgumentException("Category ID must be greater than zero.");
            }

            return _purposeDataCategoryDao.AddPurposeDataCategory(mapping);
        }

        public List<PurposeDataCategory> GetCategoriesByPurposeId(int purposeID)
        {
            if (purposeID <= 0)
            {
                throw new ArgumentException("Purpose ID must be greater than zero.");
            }

            return _purposeDataCategoryDao.GetCategoriesByPurposeId(purposeID);
        }

        public List<PurposeDataCategory> GetAllMappings()
        {
            return _purposeDataCategoryDao.GetAllMappings();
        }
    }
}
