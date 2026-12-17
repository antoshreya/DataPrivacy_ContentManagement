
using DataPrivacyConsentManagement.Dao;
using DataPrivacyConsentManagement.Entity;
using DataPrivacyConsentManagement.Exception;

namespace DataPrivacyConsentManagement.Service
{
    public class PersonalDataRecordService : IPersonalDataRecordService
    {
        private readonly IPersonalDataRecordDao _personalDataRecordDao;
        private readonly IRetentionPolicyDao _retentionPolicyDao;
        private readonly IDataPrincipalDao _dataPrincipalDao;
        private readonly IDataCategoryDao _dataCategoryDao;

        public PersonalDataRecordService(
            IPersonalDataRecordDao personalDataRecordDao,
            IRetentionPolicyDao retentionPolicyDao,
            IDataPrincipalDao dataPrincipalDao,
            IDataCategoryDao dataCategoryDao)
        {
            _personalDataRecordDao = personalDataRecordDao;
            _retentionPolicyDao = retentionPolicyDao;
            _dataPrincipalDao = dataPrincipalDao;
            _dataCategoryDao = dataCategoryDao;
        }

        public int AddPersonalDataRecord(PersonalDataRecord record)
        {
            if (record == null)
            {
                throw new ArgumentNullException(nameof(record));
            }

            if (record.PrincipalID <= 0)
            {
                throw new ArgumentException(
                    "Customer ID must be greater than zero.");
            }

            DataPrincipal? principal =
                _dataPrincipalDao.GetPrincipalById(record.PrincipalID);

            if (principal == null)
            {
                throw new PrincipalNotFoundException(
                    "Data Principal was not found.");
            }

            if (record.CategoryID <= 0)
            {
                throw new ArgumentException(
                    "Category ID must be greater than zero.");
            }

            DataCategory? category =
                _dataCategoryDao.GetCategoryById(record.CategoryID);

            if (category == null)
            {
                throw new BusinessRuleViolationException(
                    "Data Category was not found.");
            }

            if (record.PolicyID <= 0)
            {
                throw new ArgumentException(
                    "Retention policy ID must be greater than zero.");
            }

            RetentionPolicy? policy =
                _retentionPolicyDao.GetPolicyById(record.PolicyID);

            if (policy == null)
            {
                throw new BusinessRuleViolationException(
                    "Retention policy was not found.");
            }

            if (policy.RetentionPeriodDays <= 0)
            {
                throw new BusinessRuleViolationException(
                    "Retention period must be greater than zero.");
            }

            if (record.CreatedAt == default)
            {
                record.CreatedAt = DateTime.Now;
            }

            record.RetentionEndDate =
                record.CreatedAt.AddDays(policy.RetentionPeriodDays);

            return _personalDataRecordDao.AddPersonalDataRecord(record);
        }

        public PersonalDataRecord? GetRecordById(int recordID)
        {
            if (recordID <= 0)
            {
                throw new ArgumentException(
                    "Record ID must be greater than zero.");
            }

            return _personalDataRecordDao.GetRecordById(recordID);
        }

        public List<PersonalDataRecord> GetRecordsByPrincipalId(int principalID)
        {
            if (principalID <= 0)
            {
                throw new ArgumentException(
                    "Customer ID must be greater than zero.");
            }

            return _personalDataRecordDao.GetRecordsByPrincipalId(principalID);
        }

        public List<PersonalDataRecord> GetAllRecords()
        {
            return _personalDataRecordDao.GetAllRecords();
        }

        public List<PersonalDataRecord> GetExpiredRecords()
        {
            return _personalDataRecordDao.GetExpiredRecords();
        }

        public void EraseRecord(int recordID)
        {
            if (recordID <= 0)
            {
                throw new ArgumentException(
                    "Record ID must be greater than zero.");
            }

            PersonalDataRecord? record =
                _personalDataRecordDao.GetRecordById(recordID);

            if (record == null)
            {
                throw new BusinessRuleViolationException(
                    "Personal data record was not found.");
            }

            if (record.IsErased)
            {
                throw new BusinessRuleViolationException(
                    "This record has already been erased.");
            }

            RetentionPolicy? policy =
                _retentionPolicyDao.GetPolicyById(record.PolicyID);

            if (policy == null)
            {
                throw new BusinessRuleViolationException(
                    "Retention policy was not found.");
            }

            if (policy.LegalRetentionRequired)
            {
                throw new BusinessRuleViolationException(
                    "Erasure rejected because legal retention is required.");
            }

            bool erased =
                _personalDataRecordDao.MarkRecordAsErased(recordID);

            if (!erased)
            {
                throw new BusinessRuleViolationException(
                    "Personal data record could not be erased.");
            }
        }
    }
}
