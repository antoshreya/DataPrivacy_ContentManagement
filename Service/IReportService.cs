using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Service
{
    public interface IReportService
    {
        List<ConsentRateReport> GetConsentRateByPurpose();
    }
}
