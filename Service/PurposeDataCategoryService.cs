
using DataPrivacyConsentManagement.Dao;
using DataPrivacyConsentManagement.Entity;
using DataPrivacyConsentManagement.Exception;

namespace DataPrivacyConsentManagement.Service
{
    public class PurposeDataCategoryService : IPurposeDataCategoryService
    {
        private readonly IPurposeDataCategoryDao _purposeDataCategoryDao;
        private readonly IProcessingPurposeDao _processingPurposeDao;
        private readonly IDataCategoryDao _dataCategoryDao;

        public PurposeDataCategoryService(
            IPurposeDataCategoryDao purposeDataCategoryDao,
            IProcessingPurposeDao processingPurposeDao,
            IDataCategoryDao dataCategoryDao)
        {
            _purposeDataCategoryDao = purposeDataCategoryDao;
            _processingPurposeDao = processingPurposeDao;
            _dataCategoryDao = dataCategoryDao;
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

            ProcessingPurpose? purpose =
                _processingPurposeDao.GetPurposeById(mapping.PurposeID);

            if (purpose == null)
            {
                throw new BusinessRuleViolationException(
                    "Processing purpose was not found.");
            }

            if (mapping.CategoryID <= 0)
            {
                throw new ArgumentException("Category ID must be greater than zero.");
            }

            DataCategory? category =
                _dataCategoryDao.GetCategoryById(mapping.CategoryID);

            if (category == null)
            {
                throw new BusinessRuleViolationException(
                    "Data Category was not found.");
            }

            List<PurposeDataCategory> existingMappings =
                _purposeDataCategoryDao.GetCategoriesByPurposeId(mapping.PurposeID);

            foreach (PurposeDataCategory existingMapping in existingMappings)
            {
                if (existingMapping.CategoryID == mapping.CategoryID)
                {
                    throw new BusinessRuleViolationException(
                        "This data category is already assigned to the processing purpose.");
                }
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
