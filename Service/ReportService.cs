using DataPrivacyConsentManagement.Dao;
using DataPrivacyConsentManagement.Entity;

namespace DataPrivacyConsentManagement.Service
{
    public class ReportService : IReportService
    {
        private readonly IReportDao _reportDao;

        public ReportService(IReportDao reportDao)
        {
            _reportDao = reportDao;
        }

        public List<ConsentRateReport> GetConsentRateByPurpose()
        {
            return _reportDao.GetConsentRateByPurpose();
        }
    }
}
