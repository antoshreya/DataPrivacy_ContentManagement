using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Dao
{
    public interface IReportDao
    {
        List<ConsentRateReport> GetConsentRateByPurpose();
    }
}
