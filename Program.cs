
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

                // Create Service objects
                IDataPrincipalService principalService =
                    new DataPrincipalService(principalDao);

                IProcessingPurposeService purposeService =
                    new ProcessingPurposeService(purposeDao);

                IDataCategoryService categoryService =
                    new DataCategoryService(categoryDao);

                IPurposeDataCategoryService mappingService =
                    new PurposeDataCategoryService(mappingDao);

                IConsentRecordService consentService =
                    new ConsentRecordService(
                        consentDao,
                        purposeDao);

                IRightsRequestService rightsRequestService =
                    new RightsRequestService(
                        rightsRequestDao,
                        personalDataRecordDao,
                        retentionPolicyDao);

                IRetentionPolicyService retentionPolicyService =
                    new RetentionPolicyService(retentionPolicyDao);

                IPersonalDataRecordService personalDataRecordService =
                    new PersonalDataRecordService(
                        personalDataRecordDao,
                        retentionPolicyDao);

                // Create Main Menu
                MainMenu mainMenu = new MainMenu(principalService);

                // Start application
                mainMenu.ShowMenu();
            }
            catch (System.Exception ex)
            {
                Console.WriteLine("Application error!");
                Console.WriteLine(ex.Message);
            }
        }
    }
}
