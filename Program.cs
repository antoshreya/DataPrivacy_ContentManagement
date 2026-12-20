
using DataPrivacyConsentManagement.Dao;
using DataPrivacyConsentManagement.Service;
using DataPrivacyConsentManagement.Main;

namespace DataPrivacyConsentManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Create DAO objects
                IDataPrincipalDao principalDao =
                    new DataPrincipalDao();

                IProcessingPurposeDao purposeDao =
                    new ProcessingPurposeDao();

                IDataCategoryDao categoryDao =
                    new DataCategoryDao();

                IPurposeDataCategoryDao mappingDao =
                    new PurposeDataCategoryDao();

                IConsentRecordDao consentDao =
                    new ConsentRecordDao();

                IRightsRequestDao rightsRequestDao =
                    new RightsRequestDao();

                IRetentionPolicyDao retentionPolicyDao =
                    new RetentionPolicyDao();

                IPersonalDataRecordDao personalDataRecordDao =
                    new PersonalDataRecordDao();

                IReportDao reportDao =
                    new ReportDao();

                // Create Service objects
                IDataPrincipalService principalService =
                    new DataPrincipalService(principalDao);

                IProcessingPurposeService purposeService =
                    new ProcessingPurposeService(purposeDao);

                IDataCategoryService categoryService =
                    new DataCategoryService(categoryDao);

                IPurposeDataCategoryService mappingService =
                    new PurposeDataCategoryService(
                        mappingDao,
                        purposeDao,
                        categoryDao);

                IConsentRecordService consentService =
                    new ConsentRecordService(
                        consentDao,
                        purposeDao,
                        principalDao);

                IRightsRequestService rightsRequestService =
                    new RightsRequestService(
                        rightsRequestDao,
                        personalDataRecordDao,
                        retentionPolicyDao,
                        principalDao);

                IRetentionPolicyService retentionPolicyService =
                    new RetentionPolicyService(retentionPolicyDao);

                IPersonalDataRecordService personalDataRecordService =
                    new PersonalDataRecordService(
                        personalDataRecordDao,
                        retentionPolicyDao,
                        principalDao,
                        categoryDao);

                IReportService reportService =
                    new ReportService(reportDao);

                // Create Main Menu
                MainMenu mainMenu = new MainMenu(
                    principalService,
                    purposeService,
                    categoryService,
                    mappingService,
                    consentService,
                    rightsRequestService,
                    retentionPolicyService,
                    personalDataRecordService,
                    reportService);

                // Start application
                mainMenu.ShowMenu();
            }
            catch (System.Exception)
            {
                DataPrivacyConsentManagement.Util.ConsoleColorUtil.WriteError(
                    "Application could not start because of a configuration or system error. Please check the application settings.");
            }
        }
    }
}
