
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Dao
{
    public interface IPersonalDataRecordDao
    {
        int AddPersonalDataRecord(PersonalDataRecord record);

        PersonalDataRecord? GetRecordById(int recordID);
        bool MarkRecordAsErased(int recordID);

        List<PersonalDataRecord> GetRecordsByPrincipalId(int principalID);

        List<PersonalDataRecord> GetAllRecords();

        List<PersonalDataRecord> GetExpiredRecords();
    }
}
