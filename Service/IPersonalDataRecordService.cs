
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Service
{
    public interface IPersonalDataRecordService
    {
        int AddPersonalDataRecord(PersonalDataRecord record);

        PersonalDataRecord? GetRecordById(int recordID);

        List<PersonalDataRecord> GetRecordsByPrincipalId(int principalID);

        List<PersonalDataRecord> GetAllRecords();

        List<PersonalDataRecord> GetExpiredRecords();
        void EraseRecord(int recordID);
    }
}
