
using DataPrivacyConsentManagement.Dao;
using DataPrivacyConsentManagement.Entity;
using DataPrivacyConsentManagement.Exception;

namespace DataPrivacyConsentManagement.Service
{
    public class ProcessingPurposeService : IProcessingPurposeService
    {
        private readonly IProcessingPurposeDao _processingPurposeDao;

        public ProcessingPurposeService(
            IProcessingPurposeDao processingPurposeDao)
        {
            _processingPurposeDao = processingPurposeDao;
        }

        public int AddPurpose(ProcessingPurpose purpose)
        {
            if (purpose == null)
            {
                throw new ArgumentNullException(nameof(purpose));
            }

            if (string.IsNullOrWhiteSpace(purpose.PurposeName))
            {
                throw new ArgumentException(
                    "Processing purpose name is required.");
            }

            string normalizedName = purpose.PurposeName.Trim();

            List<ProcessingPurpose> existingPurposes =
                _processingPurposeDao.GetAllPurposes();

            foreach (ProcessingPurpose existingPurpose in existingPurposes)
            {
                if (string.Equals(
                    existingPurpose.PurposeName.Trim(),
                    normalizedName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new BusinessRuleViolationException(
                        "A processing purpose with this name already exists.");
                }
            }

            purpose.PurposeName = normalizedName;

            return _processingPurposeDao.AddPurpose(purpose);
        }

        public ProcessingPurpose? GetPurposeById(int purposeID)
        {
            if (purposeID <= 0)
            {
                throw new ArgumentException(
                    "Purpose ID must be greater than zero.");
            }

            return _processingPurposeDao.GetPurposeById(purposeID);
        }

        public List<ProcessingPurpose> GetAllPurposes()
        {
            return _processingPurposeDao.GetAllPurposes();
        }
    }
}
