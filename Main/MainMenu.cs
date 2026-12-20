
using DataPrivacyConsentManagement.Entity;
using DataPrivacyConsentManagement.Exception;
using DataPrivacyConsentManagement.Service;
using DataPrivacyConsentManagement.Util;

namespace DataPrivacyConsentManagement.Main
{
    public class MainMenu
    {
        private readonly IDataPrincipalService _principalService;
        private readonly IProcessingPurposeService _purposeService;
        private readonly IDataCategoryService _categoryService;
        private readonly IPurposeDataCategoryService _mappingService;
        private readonly IConsentRecordService _consentService;
        private readonly IRightsRequestService _rightsRequestService;
        private readonly IRetentionPolicyService _retentionPolicyService;
        private readonly IPersonalDataRecordService _personalDataRecordService;
        private readonly IReportService? _reportService;
        private readonly bool _isInteractive;

        public MainMenu(
            IDataPrincipalService principalService,
            IProcessingPurposeService purposeService,
            IDataCategoryService categoryService,
            IPurposeDataCategoryService mappingService,
            IConsentRecordService consentService,
            IRightsRequestService rightsRequestService,
            IRetentionPolicyService retentionPolicyService,
            IPersonalDataRecordService personalDataRecordService)
            : this(
                principalService,
                purposeService,
                categoryService,
                mappingService,
                consentService,
                rightsRequestService,
                retentionPolicyService,
                personalDataRecordService,
                null,
                true)
        {
        }

        public MainMenu(
            IDataPrincipalService principalService,
            IProcessingPurposeService purposeService,
            IDataCategoryService categoryService,
            IPurposeDataCategoryService mappingService,
            IConsentRecordService consentService,
            IRightsRequestService rightsRequestService,
            IRetentionPolicyService retentionPolicyService,
            IPersonalDataRecordService personalDataRecordService,
            bool isInteractive)
            : this(
                principalService,
                purposeService,
                categoryService,
                mappingService,
                consentService,
                rightsRequestService,
                retentionPolicyService,
                personalDataRecordService,
                null,
                isInteractive)
        {
        }

        public MainMenu(
            IDataPrincipalService principalService,
            IProcessingPurposeService purposeService,
            IDataCategoryService categoryService,
            IPurposeDataCategoryService mappingService,
            IConsentRecordService consentService,
            IRightsRequestService rightsRequestService,
            IRetentionPolicyService retentionPolicyService,
            IPersonalDataRecordService personalDataRecordService,
            IReportService reportService)
            : this(
                principalService,
                purposeService,
                categoryService,
                mappingService,
                consentService,
                rightsRequestService,
                retentionPolicyService,
                personalDataRecordService,
                reportService,
                true)
        {
        }

        public MainMenu(
            IDataPrincipalService principalService,
            IProcessingPurposeService purposeService,
            IDataCategoryService categoryService,
            IPurposeDataCategoryService mappingService,
            IConsentRecordService consentService,
            IRightsRequestService rightsRequestService,
            IRetentionPolicyService retentionPolicyService,
            IPersonalDataRecordService personalDataRecordService,
            IReportService? reportService,
            bool isInteractive)
        {
            _principalService = principalService;
            _purposeService = purposeService;
            _categoryService = categoryService;
            _mappingService = mappingService;
            _consentService = consentService;
            _rightsRequestService = rightsRequestService;
            _retentionPolicyService = retentionPolicyService;
            _personalDataRecordService = personalDataRecordService;
            _reportService = reportService;
            _isInteractive = isInteractive;
        }

        public void ShowMenu()
        {
            int choice;

            do
            {
                ClearScreen();

                ConsoleColorUtil.WriteSeparator("========================================");
                ConsoleColorUtil.WriteHeading(" DATA PRIVACY AND CONSENT MANAGEMENT");
                ConsoleColorUtil.WriteSeparator("========================================");

                ConsoleColorUtil.WriteInfo("1. Data Principal Management");
                ConsoleColorUtil.WriteInfo("2. Processing Purpose Management");
                ConsoleColorUtil.WriteInfo("3. Data Category Management");
                ConsoleColorUtil.WriteInfo("4. Purpose and Category Mapping");
                ConsoleColorUtil.WriteInfo("5. Consent Management");
                ConsoleColorUtil.WriteInfo("6. Rights Request Management");
                ConsoleColorUtil.WriteInfo("7. Retention Policy Management");
                ConsoleColorUtil.WriteInfo("8. Personal Data Record Management");
                ConsoleColorUtil.WriteInfo("9. Privacy Reports");
                ConsoleColorUtil.WriteInfo("10. Exit");

                ConsoleColorUtil.WritePrompt("\nEnter your choice: ");

                string? input = Console.ReadLine();
                if (input == null)
                {
                    return;
                }

                if (!int.TryParse(input, out choice))
                {
                    ConsoleColorUtil.WriteError("Invalid input.");
                    WaitForKeyPress();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        DataPrincipalMenu();
                        break;

                    case 2:
                        ProcessingPurposeMenu();
                        break;

                    case 3:
                        DataCategoryMenu();
                        break;

                    case 4:
                        PurposeCategoryMappingMenu();
                        break;

                    case 5:
                        ConsentManagementMenu();
                        break;

                    case 6:
                        RightsRequestMenu();
                        break;

                    case 7:
                        RetentionPolicyMenu();
                        break;

                    case 8:
                        PersonalDataRecordMenu();
                        break;

                    case 9:
                        PrivacyReportsMenu();
                        break;

                    case 10:
                        ConsoleColorUtil.WriteSuccess("Thank you for using the application!");
                        break;

                    default:
                        ConsoleColorUtil.WriteError("Invalid choice.");
                        break;
                }

                if (choice != 10)
                {
                    ConsoleColorUtil.WriteWarning("\nPress any key to continue...");
                    WaitForKeyPress();
                }

            } while (choice != 10);
        }

        private void DataPrincipalMenu()
        {
            int choice;

            do
            {
                ClearScreen();

                ConsoleColorUtil.WriteSeparator("========================================");
                ConsoleColorUtil.WriteHeading(" DATA PRINCIPAL MANAGEMENT");
                ConsoleColorUtil.WriteSeparator("========================================");

                ConsoleColorUtil.WriteInfo("1. Add Data Principal");
                ConsoleColorUtil.WriteInfo("2. View Principal by ID");
                ConsoleColorUtil.WriteInfo("3. View All Principals");
                ConsoleColorUtil.WriteInfo("4. Back to Main Menu");

                ConsoleColorUtil.WritePrompt("\nEnter your choice: ");

                string? input = Console.ReadLine();
                if (input == null)
                {
                    return;
                }

                if (!int.TryParse(input, out choice))
                {
                    ConsoleColorUtil.WriteError("Invalid input.");
                    WaitForKeyPress();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddPrincipal();
                        break;

                    case 2:
                        ViewPrincipalById();
                        break;

                    case 3:
                        ViewAllPrincipals();
                        break;

                    case 4:
                        break;

                    default:
                        ConsoleColorUtil.WriteError("Invalid choice.");
                        break;
                }

                if (choice != 4)
                {
                    ConsoleColorUtil.WriteWarning("\nPress any key to continue...");
                    WaitForKeyPress();
                }

            } while (choice != 4);
        }

        private void AddPrincipal()
        {
            ConsoleColorUtil.WriteHeading("\nEnter principal details:");

            ConsoleColorUtil.WritePrompt("Full Name: ");
            string fullName = Console.ReadLine() ?? "";

            ConsoleColorUtil.WritePrompt("Email: ");
            string email = Console.ReadLine() ?? "";

            ConsoleColorUtil.WritePrompt("Phone Number: ");
            string phoneNumber = Console.ReadLine() ?? "";

            try
            {
                DataPrincipal principal = new DataPrincipal
                {
                    FullName = fullName,
                    Email = email,
                    PhoneNumber = phoneNumber
                };

                int principalID = _principalService.RegisterPrincipal(principal);

                ConsoleColorUtil.WriteSuccess(
                    $"Principal registered successfully. ID: {principalID}");
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to register principal.", ex);
            }
        }


        private void ViewPrincipalById()
        {
            try
            {
                // First display all available principals
                List<DataPrincipal> principals =
                    _principalService.GetAllPrincipals();

                if (principals.Count == 0)
                {
                    ConsoleColorUtil.WriteWarning("\nNo principals found.");
                    return;
                }

                ConsoleColorUtil.WriteHeading("\nAvailable Data Principals");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");

                foreach (DataPrincipal principal in principals)
                {
                    ConsoleColorUtil.WriteInfo(
                        $"ID: {principal.PrincipalID} | Name: {principal.FullName}");
                }

                ConsoleColorUtil.WriteSeparator("----------------------------------------");

                // Ask the user to select an ID
                ConsoleColorUtil.WritePrompt("\nEnter Principal ID to view details: ");

                if (!int.TryParse(Console.ReadLine(), out int principalID))
                {
                    ConsoleColorUtil.WriteError("Invalid Principal ID.");
                    return;
                }

                DataPrincipal? selectedPrincipal =
                    _principalService.GetPrincipalById(principalID);

                if (selectedPrincipal == null)
                {
                    ConsoleColorUtil.WriteError("Principal not found.");
                    return;
                }

                ConsoleColorUtil.WriteHeading("\nPrincipal Details");
                ConsoleColorUtil.WriteSeparator("-------------------------");
                ConsoleColorUtil.WriteInfo("ID: " + selectedPrincipal.PrincipalID);
                ConsoleColorUtil.WriteInfo("Name: " + selectedPrincipal.FullName);
                ConsoleColorUtil.WriteInfo("Email: " + selectedPrincipal.Email);
                ConsoleColorUtil.WriteInfo("Phone: " + selectedPrincipal.PhoneNumber);
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to retrieve principal details.", ex);
            }
        }


        private void ViewAllPrincipals()
        {
            try
            {
                List<DataPrincipal> principals =
                    _principalService.GetAllPrincipals();

                if (principals.Count == 0)
                {
                    ConsoleColorUtil.WriteWarning("\nNo principals found.");
                    return;
                }

                ConsoleColorUtil.WriteHeading("\nRegistered Data Principals");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");

                foreach (DataPrincipal principal in principals)
                {
                    ConsoleColorUtil.WriteInfo("ID: " + principal.PrincipalID);
                    ConsoleColorUtil.WriteInfo("Name: " + principal.FullName);
                    ConsoleColorUtil.WriteInfo("Email: " + principal.Email);
                    ConsoleColorUtil.WriteInfo("Phone: " + principal.PhoneNumber);
                    ConsoleColorUtil.WriteSeparator("----------------------------------------");
                }
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to retrieve principals.", ex);
            }
        }

        private void ProcessingPurposeMenu()
        {
            int choice;

            do
            {
                ClearScreen();

                ConsoleColorUtil.WriteSeparator("========================================");
                ConsoleColorUtil.WriteHeading(" PROCESSING PURPOSE MANAGEMENT");
                ConsoleColorUtil.WriteSeparator("========================================");

                ConsoleColorUtil.WriteInfo("1. Add Processing Purpose");
                ConsoleColorUtil.WriteInfo("2. View Processing Purpose by ID");
                ConsoleColorUtil.WriteInfo("3. View All Processing Purposes");
                ConsoleColorUtil.WriteInfo("4. Back to Main Menu");

                ConsoleColorUtil.WritePrompt("\nEnter your choice: ");

                string? input = Console.ReadLine();
                if (input == null)
                {
                    return;
                }

                if (!int.TryParse(input, out choice))
                {
                    ConsoleColorUtil.WriteError("Invalid input.");
                    WaitForKeyPress();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddPurpose();
                        break;

                    case 2:
                        ViewPurposeById();
                        break;

                    case 3:
                        ViewAllPurposes();
                        break;

                    case 4:
                        break;

                    default:
                        ConsoleColorUtil.WriteError("Invalid choice.");
                        break;
                }

                if (choice != 4)
                {
                    ConsoleColorUtil.WriteWarning("\nPress any key to continue...");
                    WaitForKeyPress();
                }

            } while (choice != 4);
        }

        private void AddPurpose()
        {
            ConsoleColorUtil.WriteHeading("\nEnter processing purpose details:");

            ConsoleColorUtil.WritePrompt("Purpose Name: ");
            string purposeName = Console.ReadLine() ?? "";

            ConsoleColorUtil.WritePrompt("Description (optional): ");
            string? descriptionInput = Console.ReadLine();
            string? description = string.IsNullOrWhiteSpace(descriptionInput)
                ? null
                : descriptionInput.Trim();

            ConsoleColorUtil.WritePrompt("Is Active? (Y/N, default Y): ");
            string activeInput = (Console.ReadLine() ?? "").Trim().ToLower();

            bool isActive = true;
            if (activeInput == "n" || activeInput == "no")
            {
                isActive = false;
            }
            else if (!string.IsNullOrEmpty(activeInput) &&
                     activeInput != "y" &&
                     activeInput != "yes")
            {
                ConsoleColorUtil.WriteError("Invalid input. Please enter Y or N.");
                return;
            }

            try
            {
                ProcessingPurpose purpose = new ProcessingPurpose
                {
                    PurposeName = purposeName,
                    Description = description,
                    IsActive = isActive
                };

                int purposeID = _purposeService.AddPurpose(purpose);

                ConsoleColorUtil.WriteSuccess(
                    $"Processing purpose added successfully. ID: {purposeID}");
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to add processing purpose.", ex);
            }
        }

        private void ViewPurposeById()
        {
            try
            {
                if (!ShowAvailablePurposes())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Purpose ID to view details: ");

                if (!int.TryParse(Console.ReadLine(), out int purposeID))
                {
                    ConsoleColorUtil.WriteError("Invalid Purpose ID.");
                    return;
                }

                ProcessingPurpose? selectedPurpose =
                    _purposeService.GetPurposeById(purposeID);

                if (selectedPurpose == null)
                {
                    ConsoleColorUtil.WriteError("Processing purpose not found.");
                    return;
                }

                ConsoleColorUtil.WriteHeading("\nProcessing Purpose Details");
                ConsoleColorUtil.WriteSeparator("-------------------------");
                ConsoleColorUtil.WriteInfo("ID: " + selectedPurpose.PurposeID);
                ConsoleColorUtil.WriteInfo("Name: " + selectedPurpose.PurposeName);
                ConsoleColorUtil.WriteInfo("Description: " + (selectedPurpose.Description ?? "N/A"));
                ConsoleColorUtil.WriteInfo("Active: " + (selectedPurpose.IsActive ? "Yes" : "No"));
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to retrieve processing purpose details.", ex);
            }
        }

        private void ViewAllPurposes()
        {
            try
            {
                List<ProcessingPurpose> purposes =
                    _purposeService.GetAllPurposes();

                if (purposes.Count == 0)
                {
                    ConsoleColorUtil.WriteWarning("\nNo processing purposes found.");
                    return;
                }

                ConsoleColorUtil.WriteHeading("\nRegistered Processing Purposes");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");

                foreach (ProcessingPurpose purpose in purposes)
                {
                    ConsoleColorUtil.WriteInfo("ID: " + purpose.PurposeID);
                    ConsoleColorUtil.WriteInfo("Name: " + purpose.PurposeName);
                    ConsoleColorUtil.WriteInfo("Description: " + (purpose.Description ?? "N/A"));
                    ConsoleColorUtil.WriteInfo("Active: " + (purpose.IsActive ? "Yes" : "No"));
                    ConsoleColorUtil.WriteSeparator("----------------------------------------");
                }
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to retrieve processing purposes.", ex);
            }
        }

        private void DataCategoryMenu()
        {
            int choice;

            do
            {
                ClearScreen();

                ConsoleColorUtil.WriteSeparator("========================================");
                ConsoleColorUtil.WriteHeading(" DATA CATEGORY MANAGEMENT");
                ConsoleColorUtil.WriteSeparator("========================================");

                ConsoleColorUtil.WriteInfo("1. Add Data Category");
                ConsoleColorUtil.WriteInfo("2. View Data Category by ID");
                ConsoleColorUtil.WriteInfo("3. View All Data Categories");
                ConsoleColorUtil.WriteInfo("4. Back to Main Menu");

                ConsoleColorUtil.WritePrompt("\nEnter your choice: ");

                string? input = Console.ReadLine();
                if (input == null)
                {
                    return;
                }

                if (!int.TryParse(input, out choice))
                {
                    ConsoleColorUtil.WriteError("Invalid input.");
                    WaitForKeyPress();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddCategory();
                        break;

                    case 2:
                        ViewCategoryById();
                        break;

                    case 3:
                        ViewAllCategories();
                        break;

                    case 4:
                        break;

                    default:
                        ConsoleColorUtil.WriteError("Invalid choice.");
                        break;
                }

                if (choice != 4)
                {
                    ConsoleColorUtil.WriteWarning("\nPress any key to continue...");
                    WaitForKeyPress();
                }

            } while (choice != 4);
        }

        private void AddCategory()
        {
            ConsoleColorUtil.WriteHeading("\nEnter data category details:");

            ConsoleColorUtil.WritePrompt("Category Name: ");
            string categoryName = Console.ReadLine() ?? "";

            ConsoleColorUtil.WritePrompt("Description (optional): ");
            string? descriptionInput = Console.ReadLine();
            string? description = string.IsNullOrWhiteSpace(descriptionInput)
                ? null
                : descriptionInput.Trim();

            try
            {
                DataCategory category = new DataCategory
                {
                    CategoryName = categoryName,
                    Description = description
                };

                int categoryID = _categoryService.AddCategory(category);

                ConsoleColorUtil.WriteSuccess(
                    $"Data category added successfully. ID: {categoryID}");
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to add data category.", ex);
            }
        }

        private void ViewCategoryById()
        {
            try
            {
                if (!ShowAvailableCategories())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Category ID to view details: ");

                if (!int.TryParse(Console.ReadLine(), out int categoryID))
                {
                    ConsoleColorUtil.WriteError("Invalid Category ID.");
                    return;
                }

                DataCategory? selectedCategory =
                    _categoryService.GetCategoryById(categoryID);

                if (selectedCategory == null)
                {
                    ConsoleColorUtil.WriteError("Data category not found.");
                    return;
                }

                ConsoleColorUtil.WriteHeading("\nData Category Details");
                ConsoleColorUtil.WriteSeparator("-------------------------");
                ConsoleColorUtil.WriteInfo("ID: " + selectedCategory.CategoryID);
                ConsoleColorUtil.WriteInfo("Name: " + selectedCategory.CategoryName);
                ConsoleColorUtil.WriteInfo("Description: " + (selectedCategory.Description ?? "N/A"));
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to retrieve data category details.", ex);
            }
        }

        private void ViewAllCategories()
        {
            try
            {
                List<DataCategory> categories =
                    _categoryService.GetAllCategories();

                if (categories.Count == 0)
                {
                    ConsoleColorUtil.WriteWarning("\nNo data categories found.");
                    return;
                }

                ConsoleColorUtil.WriteHeading("\nRegistered Data Categories");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");

                foreach (DataCategory category in categories)
                {
                    ConsoleColorUtil.WriteInfo("ID: " + category.CategoryID);
                    ConsoleColorUtil.WriteInfo("Name: " + category.CategoryName);
                    ConsoleColorUtil.WriteInfo("Description: " + (category.Description ?? "N/A"));
                    ConsoleColorUtil.WriteSeparator("----------------------------------------");
                }
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to retrieve data categories.", ex);
            }
        }

        private void PurposeCategoryMappingMenu()
        {
            int choice;

            do
            {
                ClearScreen();

                ConsoleColorUtil.WriteSeparator("========================================");
                ConsoleColorUtil.WriteHeading(" PURPOSE AND CATEGORY MAPPING");
                ConsoleColorUtil.WriteSeparator("========================================");

                ConsoleColorUtil.WriteInfo("1. Assign Category to Processing Purpose");
                ConsoleColorUtil.WriteInfo("2. View Categories Mapped to a Purpose");
                ConsoleColorUtil.WriteInfo("3. View All Purpose-Category Mappings");
                ConsoleColorUtil.WriteInfo("4. Back to Main Menu");

                ConsoleColorUtil.WritePrompt("\nEnter your choice: ");

                string? input = Console.ReadLine();
                if (input == null)
                {
                    return;
                }

                if (!int.TryParse(input, out choice))
                {
                    ConsoleColorUtil.WriteError("Invalid input.");
                    WaitForKeyPress();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AssignCategoryToPurpose();
                        break;

                    case 2:
                        ViewCategoriesByPurposeId();
                        break;

                    case 3:
                        ViewAllMappings();
                        break;

                    case 4:
                        break;

                    default:
                        ConsoleColorUtil.WriteError("Invalid choice.");
                        break;
                }

                if (choice != 4)
                {
                    ConsoleColorUtil.WriteWarning("\nPress any key to continue...");
                    WaitForKeyPress();
                }

            } while (choice != 4);
        }

        private void AssignCategoryToPurpose()
        {
            try
            {
                if (!ShowAvailablePurposes())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Purpose ID: ");

                if (!int.TryParse(Console.ReadLine(), out int purposeID))
                {
                    ConsoleColorUtil.WriteError("Invalid Purpose ID.");
                    return;
                }

                if (_purposeService.GetPurposeById(purposeID) == null)
                {
                    ConsoleColorUtil.WriteError("Processing purpose not found.");
                    return;
                }

                if (!ShowAvailableCategories())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Category ID: ");

                if (!int.TryParse(Console.ReadLine(), out int categoryID))
                {
                    ConsoleColorUtil.WriteError("Invalid Category ID.");
                    return;
                }

                if (_categoryService.GetCategoryById(categoryID) == null)
                {
                    ConsoleColorUtil.WriteError("Data category not found.");
                    return;
                }

                PurposeDataCategory mapping = new PurposeDataCategory(
                    purposeID,
                    categoryID);

                int mappingID = _mappingService.AddPurposeDataCategory(mapping);

                ConsoleColorUtil.WriteSuccess(
                    $"Category assigned to processing purpose successfully. Mapping ID: {mappingID}");
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to assign category to processing purpose.", ex);
            }
        }

        private void ViewCategoriesByPurposeId()
        {
            try
            {
                if (!ShowAvailablePurposes())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Purpose ID to view mapped categories: ");

                if (!int.TryParse(Console.ReadLine(), out int purposeID))
                {
                    ConsoleColorUtil.WriteError("Invalid Purpose ID.");
                    return;
                }

                ProcessingPurpose? purpose =
                    _purposeService.GetPurposeById(purposeID);

                if (purpose == null)
                {
                    ConsoleColorUtil.WriteError("Processing purpose not found.");
                    return;
                }

                List<PurposeDataCategory> mappings =
                    _mappingService.GetCategoriesByPurposeId(purposeID);

                if (mappings.Count == 0)
                {
                    ConsoleColorUtil.WriteWarning(
                        $"\nNo categories are mapped to '{purpose.PurposeName}'.");
                    return;
                }

                Dictionary<int, string> categoryNames =
                    _categoryService.GetAllCategories()
                        .ToDictionary(c => c.CategoryID, c => c.CategoryName);

                ConsoleColorUtil.WriteHeading(
                    $"\nMapped Categories for Purpose: {purpose.PurposeName} (ID: {purpose.PurposeID})");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");

                foreach (PurposeDataCategory mapping in mappings)
                {
                    string categoryName = categoryNames.TryGetValue(
                        mapping.CategoryID, out string? name)
                        ? name
                        : "Unknown";

                    ConsoleColorUtil.WriteInfo(
                        $"Category ID: {mapping.CategoryID} | Category Name: {categoryName}");
                }
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to retrieve mapped categories.", ex);
            }
        }

        private void ViewAllMappings()
        {
            try
            {
                List<PurposeDataCategory> mappings =
                    _mappingService.GetAllMappings();

                if (mappings.Count == 0)
                {
                    ConsoleColorUtil.WriteWarning("\nNo purpose-category mappings found.");
                    return;
                }

                Dictionary<int, string> purposeNames =
                    _purposeService.GetAllPurposes()
                        .ToDictionary(p => p.PurposeID, p => p.PurposeName);

                Dictionary<int, string> categoryNames =
                    _categoryService.GetAllCategories()
                        .ToDictionary(c => c.CategoryID, c => c.CategoryName);

                ConsoleColorUtil.WriteHeading("\nAll Purpose-Category Mappings");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");

                foreach (PurposeDataCategory mapping in mappings)
                {
                    string purposeName = purposeNames.TryGetValue(
                        mapping.PurposeID, out string? pName)
                        ? pName
                        : "Unknown";

                    string categoryName = categoryNames.TryGetValue(
                        mapping.CategoryID, out string? cName)
                        ? cName
                        : "Unknown";

                    ConsoleColorUtil.WriteInfo(
                        $"Purpose ID: {mapping.PurposeID} ({purposeName}) -> Category ID: {mapping.CategoryID} ({categoryName})");
                }
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to retrieve purpose-category mappings.", ex);
            }
        }

        private bool ShowAvailablePurposes()
        {
            List<ProcessingPurpose> purposes =
                _purposeService.GetAllPurposes();

            if (purposes.Count == 0)
            {
                ConsoleColorUtil.WriteWarning("\nNo processing purposes found.");
                return false;
            }

            ConsoleColorUtil.WriteHeading("\nAvailable Processing Purposes");
            ConsoleColorUtil.WriteSeparator("----------------------------------------");

            foreach (ProcessingPurpose purpose in purposes)
            {
                ConsoleColorUtil.WriteInfo(
                    $"ID: {purpose.PurposeID} | Name: {purpose.PurposeName} | Active: {(purpose.IsActive ? "Yes" : "No")}");
            }

            ConsoleColorUtil.WriteSeparator("----------------------------------------");
            return true;
        }

        private bool ShowAvailableCategories()
        {
            List<DataCategory> categories =
                _categoryService.GetAllCategories();

            if (categories.Count == 0)
            {
                ConsoleColorUtil.WriteWarning("\nNo data categories found.");
                return false;
            }

            ConsoleColorUtil.WriteHeading("\nAvailable Data Categories");
            ConsoleColorUtil.WriteSeparator("----------------------------------------");

            foreach (DataCategory category in categories)
            {
                ConsoleColorUtil.WriteInfo(
                    $"ID: {category.CategoryID} | Name: {category.CategoryName}");
            }

            ConsoleColorUtil.WriteSeparator("----------------------------------------");
            return true;
        }

        private void ConsentManagementMenu()
        {
            int choice;

            do
            {
                ClearScreen();

                ConsoleColorUtil.WriteSeparator("========================================");
                ConsoleColorUtil.WriteHeading(" CONSENT MANAGEMENT");
                ConsoleColorUtil.WriteSeparator("========================================");

                ConsoleColorUtil.WriteInfo("1. Give Consent");
                ConsoleColorUtil.WriteInfo("2. View Consent by ID");
                ConsoleColorUtil.WriteInfo("3. View Consents by Principal");
                ConsoleColorUtil.WriteInfo("4. Withdraw Consent");
                ConsoleColorUtil.WriteInfo("5. Check Processing Permission");
                ConsoleColorUtil.WriteInfo("6. Back to Main Menu");

                ConsoleColorUtil.WritePrompt("\nEnter your choice: ");

                string? input = Console.ReadLine();
                if (input == null)
                {
                    return;
                }

                if (!int.TryParse(input, out choice))
                {
                    ConsoleColorUtil.WriteError("Invalid input.");
                    WaitForKeyPress();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        GiveConsent();
                        break;

                    case 2:
                        ViewConsentById();
                        break;

                    case 3:
                        ViewConsentsByPrincipal();
                        break;

                    case 4:
                        WithdrawConsent();
                        break;

                    case 5:
                        CheckProcessingPermission();
                        break;

                    case 6:
                        break;

                    default:
                        ConsoleColorUtil.WriteError("Invalid choice.");
                        break;
                }

                if (choice != 6)
                {
                    ConsoleColorUtil.WriteWarning("\nPress any key to continue...");
                    WaitForKeyPress();
                }

            } while (choice != 6);
        }

       
private void GiveConsent()
        {
            try
            {
                if (!ShowAvailablePrincipals())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Principal ID: ");

                if (!int.TryParse(Console.ReadLine(), out int principalID))
                {
                    ConsoleColorUtil.WriteError("Invalid Principal ID.");
                    return;
                }

                if (_principalService.GetPrincipalById(principalID) == null)
                {
                    ConsoleColorUtil.WriteError("Principal not found.");
                    return;
                }

                if (!ShowAvailablePurposes())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Purpose ID: ");

                if (!int.TryParse(Console.ReadLine(), out int purposeID))
                {
                    ConsoleColorUtil.WriteError("Invalid Purpose ID.");
                    return;
                }

                ConsentRecord consent = new ConsentRecord
                {
                    PrincipalID = principalID,
                    PurposeID = purposeID
                };

                int consentID = _consentService.GiveConsent(consent);

                ConsoleColorUtil.WriteSuccess(
                    $"Consent recorded successfully. Consent ID: {consentID}");
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to record consent.", ex);
            }
        }

        private void ViewConsentById()
        {
            try
            {
                if (!ShowAvailableConsents())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Consent ID to view details: ");

                if (!int.TryParse(Console.ReadLine(), out int consentID))
                {
                    ConsoleColorUtil.WriteError("Invalid Consent ID.");
                    return;
                }

                ConsentRecord? consent =
                    _consentService.GetConsentById(consentID);

                if (consent == null)
                {
                    ConsoleColorUtil.WriteError("Consent record not found.");
                    return;
                }

                DataPrincipal? principal =
                    _principalService.GetPrincipalById(consent.PrincipalID);
                ProcessingPurpose? purpose =
                    _purposeService.GetPurposeById(consent.PurposeID);

                ConsoleColorUtil.WriteHeading("\nConsent Details");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");
                PrintConsentDetails(
                    consent,
                    principal?.FullName ?? "Unknown",
                    purpose?.PurposeName ?? "Unknown");
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to retrieve consent details.", ex);
            }
        }

        private void ViewConsentsByPrincipal()
        {
            try
            {
                if (!ShowAvailablePrincipals())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Principal ID to view consents: ");

                if (!int.TryParse(Console.ReadLine(), out int principalID))
                {
                    ConsoleColorUtil.WriteError("Invalid Principal ID.");
                    return;
                }

                DataPrincipal? principal =
                    _principalService.GetPrincipalById(principalID);

                if (principal == null)
                {
                    ConsoleColorUtil.WriteError("Principal not found.");
                    return;
                }

                List<ConsentRecord> consents =
                    _consentService.GetConsentsByPrincipalId(principalID);

                if (consents.Count == 0)
                {
                    ConsoleColorUtil.WriteWarning(
                        $"\nNo consent records found for {principal.FullName}.");
                    return;
                }

                Dictionary<int, string> purposeNames =
                    _purposeService.GetAllPurposes()
                        .ToDictionary(p => p.PurposeID, p => p.PurposeName);

                ConsoleColorUtil.WriteHeading(
                    $"\nConsent Records for {principal.FullName} (ID: {principal.PrincipalID})");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");

                foreach (ConsentRecord consent in consents)
                {
                    string purposeName = purposeNames.TryGetValue(
                        consent.PurposeID, out string? pName)
                        ? pName
                        : "Unknown";

                    PrintConsentDetails(consent, principal.FullName, purposeName);
                    ConsoleColorUtil.WriteSeparator("----------------------------------------");
                }
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to retrieve consent records.", ex);
            }
        }

        private void WithdrawConsent()
        {
            try
            {
                if (!ShowAvailableConsents())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Consent ID to withdraw: ");

                if (!int.TryParse(Console.ReadLine(), out int consentID))
                {
                    ConsoleColorUtil.WriteError("Invalid Consent ID.");
                    return;
                }

                ConsentRecord? consent =
                    _consentService.GetConsentById(consentID);

                if (consent == null)
                {
                    ConsoleColorUtil.WriteError("Consent record not found.");
                    return;
                }

                DataPrincipal? principal =
                    _principalService.GetPrincipalById(consent.PrincipalID);
                ProcessingPurpose? purpose =
                    _purposeService.GetPurposeById(consent.PurposeID);

                ConsoleColorUtil.WriteHeading("\nSelected Consent Record");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");
                PrintConsentDetails(
                    consent,
                    principal?.FullName ?? "Unknown",
                    purpose?.PurposeName ?? "Unknown");

                ConsoleColorUtil.WritePrompt("\nConfirm withdrawal of this consent? (Y/N): ");
                string confirm = (Console.ReadLine() ?? "").Trim().ToLower();

                if (confirm != "y" && confirm != "yes")
                {
                    ConsoleColorUtil.WriteWarning("Consent withdrawal cancelled.");
                    return;
                }

                _consentService.WithdrawConsent(consentID);

                ConsoleColorUtil.WriteSuccess("Consent withdrawn successfully.");
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to withdraw consent.", ex);
            }
        }

        private void CheckProcessingPermission()
        {
            try
            {
                if (!ShowAvailablePrincipals())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Principal ID: ");

                if (!int.TryParse(Console.ReadLine(), out int principalID))
                {
                    ConsoleColorUtil.WriteError("Invalid Principal ID.");
                    return;
                }

                if (_principalService.GetPrincipalById(principalID) == null)
                {
                    ConsoleColorUtil.WriteError("Principal not found.");
                    return;
                }

                if (!ShowAvailablePurposes())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Purpose ID: ");

                if (!int.TryParse(Console.ReadLine(), out int purposeID))
                {
                    ConsoleColorUtil.WriteError("Invalid Purpose ID.");
                    return;
                }

                bool isAllowed =
                    _consentService.IsProcessingAllowed(principalID, purposeID);

                Console.WriteLine();
                if (isAllowed)
                {
                    ConsoleColorUtil.WriteSuccess(
                        "Processing Permission: ALLOWED (Purpose is active and valid consent is active and not expired).");
                }
                else
                {
                    ConsoleColorUtil.WriteError(
                        "Processing Permission: DENIED (Purpose is inactive, or no valid active non-expired consent exists).");
                }
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to verify processing permission.", ex);
            }
        }

        private bool ShowAvailablePrincipals()
        {
            List<DataPrincipal> principals =
                _principalService.GetAllPrincipals();

            if (principals.Count == 0)
            {
                ConsoleColorUtil.WriteWarning("\nNo principals found.");
                return false;
            }

            ConsoleColorUtil.WriteHeading("\nAvailable Data Principals");
            ConsoleColorUtil.WriteSeparator("----------------------------------------");

            foreach (DataPrincipal principal in principals)
            {
                ConsoleColorUtil.WriteInfo(
                    $"ID: {principal.PrincipalID} | Name: {principal.FullName}");
            }

            ConsoleColorUtil.WriteSeparator("----------------------------------------");
            return true;
        }

        private bool ShowAvailableConsents()
        {
            List<DataPrincipal> principals =
                _principalService.GetAllPrincipals();

            if (principals.Count == 0)
            {
                ConsoleColorUtil.WriteWarning("\nNo consent records found.");
                return false;
            }

            Dictionary<int, string> purposeNames =
                _purposeService.GetAllPurposes()
                    .ToDictionary(p => p.PurposeID, p => p.PurposeName);

            List<(ConsentRecord Consent, string PrincipalName)> allConsents =
                new List<(ConsentRecord, string)>();

            foreach (DataPrincipal principal in principals)
            {
                List<ConsentRecord> principalConsents =
                    _consentService.GetConsentsByPrincipalId(principal.PrincipalID);

                foreach (ConsentRecord consent in principalConsents)
                {
                    allConsents.Add((consent, principal.FullName));
                }
            }

            if (allConsents.Count == 0)
            {
                ConsoleColorUtil.WriteWarning("\nNo consent records found.");
                return false;
            }

            ConsoleColorUtil.WriteHeading("\nAvailable Consent Records");
            ConsoleColorUtil.WriteSeparator("----------------------------------------");

            foreach ((ConsentRecord consent, string principalName) in allConsents
                .OrderBy(c => c.Consent.ConsentID))
            {
                string purposeName = purposeNames.TryGetValue(
                    consent.PurposeID, out string? pName)
                    ? pName
                    : "Unknown";

                ConsoleColorUtil.WriteInfo(
                    $"ID: {consent.ConsentID} | Principal: {principalName} (ID: {consent.PrincipalID}) | Purpose: {purposeName} (ID: {consent.PurposeID}) | Status: {consent.ConsentStatus}");
            }

            ConsoleColorUtil.WriteSeparator("----------------------------------------");
            return true;
        }

        private static void PrintConsentDetails(
            ConsentRecord consent,
            string principalName,
            string purposeName)
        {
            ConsoleColorUtil.WriteInfo("Consent ID: " + consent.ConsentID);
            ConsoleColorUtil.WriteInfo($"Principal: {principalName} (ID: {consent.PrincipalID})");
            ConsoleColorUtil.WriteInfo($"Purpose: {purposeName} (ID: {consent.PurposeID})");

            if (consent.ConsentStatus == "Active")
            {
                ConsoleColorUtil.WriteSuccess("Status: " + consent.ConsentStatus);
            }
            else
            {
                ConsoleColorUtil.WriteError("Status: " + consent.ConsentStatus);
            }

            ConsoleColorUtil.WriteInfo("Given At: " + consent.GivenAt.ToString("yyyy-MM-dd HH:mm:ss"));
            ConsoleColorUtil.WriteInfo("Withdrawn At: " +
                (consent.WithdrawnAt.HasValue
                    ? consent.WithdrawnAt.Value.ToString("yyyy-MM-dd HH:mm:ss")
                    : "N/A"));
            ConsoleColorUtil.WriteInfo("Expires At: " +
                (consent.ExpiresAt.HasValue
                    ? consent.ExpiresAt.Value.ToString("yyyy-MM-dd HH:mm:ss")
                    : "No Expiry"));
        }

        private void RetentionPolicyMenu()
        {
            int choice;

            do
            {
                ClearScreen();

                ConsoleColorUtil.WriteSeparator("========================================");
                ConsoleColorUtil.WriteHeading(" RETENTION POLICY MANAGEMENT");
                ConsoleColorUtil.WriteSeparator("========================================");

                ConsoleColorUtil.WriteInfo("1. Add Retention Policy");
                ConsoleColorUtil.WriteInfo("2. View Retention Policy by ID");
                ConsoleColorUtil.WriteInfo("3. View All Retention Policies");
                ConsoleColorUtil.WriteInfo("4. Back to Main Menu");

                ConsoleColorUtil.WritePrompt("\nEnter your choice: ");

                string? input = Console.ReadLine();
                if (input == null)
                {
                    return;
                }

                if (!int.TryParse(input, out choice))
                {
                    ConsoleColorUtil.WriteError("Invalid input.");
                    WaitForKeyPress();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddRetentionPolicy();
                        break;

                    case 2:
                        ViewRetentionPolicyById();
                        break;

                    case 3:
                        ViewAllRetentionPolicies();
                        break;

                    case 4:
                        break;

                    default:
                        ConsoleColorUtil.WriteError("Invalid choice.");
                        break;
                }

                if (choice != 4)
                {
                    ConsoleColorUtil.WriteWarning("\nPress any key to continue...");
                    WaitForKeyPress();
                }

            } while (choice != 4);
        }

        private void AddRetentionPolicy()
        {
            ConsoleColorUtil.WriteHeading("\nEnter retention policy details:");

            ConsoleColorUtil.WritePrompt("Policy Name: ");
            string policyName = Console.ReadLine() ?? "";

            ConsoleColorUtil.WritePrompt("Retention Period (Days): ");
            if (!int.TryParse(Console.ReadLine(), out int retentionPeriodDays))
            {
                ConsoleColorUtil.WriteError("Invalid retention period.");
                return;
            }

            ConsoleColorUtil.WritePrompt("Legal Retention Required? (Y/N): ");
            string legalInput = (Console.ReadLine() ?? "").Trim().ToLower();

            bool legalRetentionRequired;
            if (legalInput == "y" || legalInput == "yes")
            {
                legalRetentionRequired = true;
            }
            else if (legalInput == "n" || legalInput == "no")
            {
                legalRetentionRequired = false;
            }
            else
            {
                ConsoleColorUtil.WriteError("Invalid input. Please enter Y or N.");
                return;
            }

            ConsoleColorUtil.WritePrompt("Description (optional): ");
            string? descriptionInput = Console.ReadLine();
            string? description = string.IsNullOrWhiteSpace(descriptionInput)
                ? null
                : descriptionInput.Trim();

            try
            {
                RetentionPolicy policy = new RetentionPolicy
                {
                    PolicyName = policyName,
                    RetentionPeriodDays = retentionPeriodDays,
                    LegalRetentionRequired = legalRetentionRequired,
                    Description = description
                };

                int policyID = _retentionPolicyService.AddRetentionPolicy(policy);

                ConsoleColorUtil.WriteSuccess(
                    $"Retention policy added successfully. Policy ID: {policyID}");
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to add retention policy.", ex);
            }
        }

        private void ViewRetentionPolicyById()
        {
            try
            {
                if (!ShowAvailableRetentionPolicies())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Policy ID to view details: ");

                if (!int.TryParse(Console.ReadLine(), out int policyID))
                {
                    ConsoleColorUtil.WriteError("Invalid Policy ID.");
                    return;
                }

                RetentionPolicy? selectedPolicy =
                    _retentionPolicyService.GetPolicyById(policyID);

                if (selectedPolicy == null)
                {
                    ConsoleColorUtil.WriteError("Retention policy not found.");
                    return;
                }

                ConsoleColorUtil.WriteHeading("\nRetention Policy Details");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");
                PrintRetentionPolicyDetails(selectedPolicy);
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to retrieve retention policy details.", ex);
            }
        }

        private void ViewAllRetentionPolicies()
        {
            try
            {
                List<RetentionPolicy> policies =
                    _retentionPolicyService.GetAllPolicies();

                if (policies.Count == 0)
                {
                    ConsoleColorUtil.WriteWarning("\nNo retention policies found.");
                    return;
                }

                ConsoleColorUtil.WriteHeading("\nRegistered Retention Policies");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");

                foreach (RetentionPolicy policy in policies)
                {
                    PrintRetentionPolicyDetails(policy);
                    ConsoleColorUtil.WriteSeparator("----------------------------------------");
                }
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to retrieve retention policies.", ex);
            }
        }

        private void PersonalDataRecordMenu()
        {
            int choice;

            do
            {
                ClearScreen();

                ConsoleColorUtil.WriteSeparator("========================================");
                ConsoleColorUtil.WriteHeading(" PERSONAL DATA RECORD MANAGEMENT");
                ConsoleColorUtil.WriteSeparator("========================================");

                ConsoleColorUtil.WriteInfo("1. Add Personal Data Record");
                ConsoleColorUtil.WriteInfo("2. View Personal Data Record by ID");
                ConsoleColorUtil.WriteInfo("3. View Records by Principal");
                ConsoleColorUtil.WriteInfo("4. View All Personal Data Records");
                ConsoleColorUtil.WriteInfo("5. View Expired Records");
                ConsoleColorUtil.WriteInfo("6. Erase Personal Data Record");
                ConsoleColorUtil.WriteInfo("7. Back to Main Menu");

                ConsoleColorUtil.WritePrompt("\nEnter your choice: ");

                string? input = Console.ReadLine();
                if (input == null)
                {
                    return;
                }

                if (!int.TryParse(input, out choice))
                {
                    ConsoleColorUtil.WriteError("Invalid input.");
                    WaitForKeyPress();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddPersonalDataRecord();
                        break;

                    case 2:
                        ViewPersonalDataRecordById();
                        break;

                    case 3:
                        ViewPersonalDataRecordsByPrincipal();
                        break;

                    case 4:
                        ViewAllPersonalDataRecords();
                        break;

                    case 5:
                        ViewExpiredPersonalDataRecords();
                        break;

                    case 6:
                        ErasePersonalDataRecord();
                        break;

                    case 7:
                        break;

                    default:
                        ConsoleColorUtil.WriteError("Invalid choice.");
                        break;
                }

                if (choice != 7)
                {
                    ConsoleColorUtil.WriteWarning("\nPress any key to continue...");
                    WaitForKeyPress();
                }

            } while (choice != 7);
        }

        private void AddPersonalDataRecord()
        {
            try
            {
                if (!ShowAvailablePrincipals())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Principal ID: ");

                if (!int.TryParse(Console.ReadLine(), out int principalID))
                {
                    ConsoleColorUtil.WriteError("Invalid Principal ID.");
                    return;
                }

                if (_principalService.GetPrincipalById(principalID) == null)
                {
                    ConsoleColorUtil.WriteError("Principal not found.");
                    return;
                }

                if (!ShowAvailableCategories())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Category ID: ");

                if (!int.TryParse(Console.ReadLine(), out int categoryID))
                {
                    ConsoleColorUtil.WriteError("Invalid Category ID.");
                    return;
                }

                if (_categoryService.GetCategoryById(categoryID) == null)
                {
                    ConsoleColorUtil.WriteError("Data category not found.");
                    return;
                }

                if (!ShowAvailableRetentionPolicies())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Policy ID: ");

                if (!int.TryParse(Console.ReadLine(), out int policyID))
                {
                    ConsoleColorUtil.WriteError("Invalid Policy ID.");
                    return;
                }

                ConsoleColorUtil.WritePrompt("Record Description (optional): ");
                string? descriptionInput = Console.ReadLine();
                string? description = string.IsNullOrWhiteSpace(descriptionInput)
                    ? null
                    : descriptionInput.Trim();

                PersonalDataRecord record = new PersonalDataRecord
                {
                    PrincipalID = principalID,
                    CategoryID = categoryID,
                    PolicyID = policyID,
                    RecordDescription = description,
                    IsErased = false
                };

                int recordID =
                    _personalDataRecordService.AddPersonalDataRecord(record);

                PersonalDataRecord? createdRecord =
                    _personalDataRecordService.GetRecordById(recordID);

                ConsoleColorUtil.WriteSuccess(
                    $"Personal data record added successfully. Record ID: {recordID}");

                if (createdRecord != null)
                {
                    ConsoleColorUtil.WriteInfo(
                        "Retention End Date: " +
                        createdRecord.RetentionEndDate.ToString("yyyy-MM-dd HH:mm:ss"));
                }
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to add personal data record.", ex);
            }
        }

        private void ViewPersonalDataRecordById()
        {
            try
            {
                if (!ShowAvailablePersonalDataRecords())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Record ID to view details: ");

                if (!int.TryParse(Console.ReadLine(), out int recordID))
                {
                    ConsoleColorUtil.WriteError("Invalid Record ID.");
                    return;
                }

                PersonalDataRecord? record =
                    _personalDataRecordService.GetRecordById(recordID);

                if (record == null)
                {
                    ConsoleColorUtil.WriteError("Personal data record not found.");
                    return;
                }

                ConsoleColorUtil.WriteHeading("\nPersonal Data Record Details");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");
                DisplayPersonalDataRecordList(new List<PersonalDataRecord> { record });
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to retrieve personal data record details.", ex);
            }
        }

        private void ViewPersonalDataRecordsByPrincipal()
        {
            try
            {
                if (!ShowAvailablePrincipals())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Principal ID to view records: ");

                if (!int.TryParse(Console.ReadLine(), out int principalID))
                {
                    ConsoleColorUtil.WriteError("Invalid Principal ID.");
                    return;
                }

                DataPrincipal? principal =
                    _principalService.GetPrincipalById(principalID);

                if (principal == null)
                {
                    ConsoleColorUtil.WriteError("Principal not found.");
                    return;
                }

                List<PersonalDataRecord> records =
                    _personalDataRecordService.GetRecordsByPrincipalId(principalID);

                if (records.Count == 0)
                {
                    ConsoleColorUtil.WriteWarning(
                        $"\nNo personal data records found for {principal.FullName}.");
                    return;
                }

                ConsoleColorUtil.WriteHeading(
                    $"\nPersonal Data Records for {principal.FullName} (ID: {principal.PrincipalID})");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");
                DisplayPersonalDataRecordList(records);
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to retrieve personal data records.", ex);
            }
        }

        private void ViewAllPersonalDataRecords()
        {
            try
            {
                List<PersonalDataRecord> records =
                    _personalDataRecordService.GetAllRecords();

                if (records.Count == 0)
                {
                    ConsoleColorUtil.WriteWarning("\nNo personal data records found.");
                    return;
                }

                ConsoleColorUtil.WriteHeading("\nAll Personal Data Records");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");
                DisplayPersonalDataRecordList(records);
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to retrieve personal data records.", ex);
            }
        }

        private void ViewExpiredPersonalDataRecords()
        {
            try
            {
                List<PersonalDataRecord> expiredRecords =
                    _personalDataRecordService.GetExpiredRecords();

                if (expiredRecords.Count == 0)
                {
                    ConsoleColorUtil.WriteWarning("\nNo expired personal data records found.");
                    return;
                }

                ConsoleColorUtil.WriteHeading("\nExpired Personal Data Records");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");
                DisplayPersonalDataRecordList(expiredRecords);
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to retrieve expired personal data records.", ex);
            }
        }

        private void ErasePersonalDataRecord()
        {
            try
            {
                if (!ShowAvailablePersonalDataRecords())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Record ID to erase: ");

                if (!int.TryParse(Console.ReadLine(), out int recordID))
                {
                    ConsoleColorUtil.WriteError("Invalid Record ID.");
                    return;
                }

                PersonalDataRecord? record =
                    _personalDataRecordService.GetRecordById(recordID);

                if (record == null)
                {
                    ConsoleColorUtil.WriteError("Personal data record not found.");
                    return;
                }

                ConsoleColorUtil.WriteHeading("\nSelected Personal Data Record");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");
                DisplayPersonalDataRecordList(new List<PersonalDataRecord> { record });

                ConsoleColorUtil.WritePrompt("\nConfirm erasure of this personal data record? (Y/N): ");
                string confirm = (Console.ReadLine() ?? "").Trim().ToLower();

                if (confirm != "y" && confirm != "yes")
                {
                    ConsoleColorUtil.WriteWarning("Record erasure cancelled.");
                    return;
                }

                _personalDataRecordService.EraseRecord(recordID);

                ConsoleColorUtil.WriteSuccess("Personal data record erased successfully.");
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to erase personal data record.", ex);
            }
        }

        private bool ShowAvailableRetentionPolicies()
        {
            List<RetentionPolicy> policies =
                _retentionPolicyService.GetAllPolicies();

            if (policies.Count == 0)
            {
                ConsoleColorUtil.WriteWarning("\nNo retention policies found.");
                return false;
            }

            ConsoleColorUtil.WriteHeading("\nAvailable Retention Policies");
            ConsoleColorUtil.WriteSeparator("----------------------------------------");

            foreach (RetentionPolicy policy in policies)
            {
                ConsoleColorUtil.WriteInfo(
                    $"ID: {policy.PolicyID} | Name: {policy.PolicyName} | Days: {policy.RetentionPeriodDays} | Legal Retention: {(policy.LegalRetentionRequired ? "Yes" : "No")}");
            }

            ConsoleColorUtil.WriteSeparator("----------------------------------------");
            return true;
        }

        private bool ShowAvailablePersonalDataRecords()
        {
            List<PersonalDataRecord> records =
                _personalDataRecordService.GetAllRecords();

            if (records.Count == 0)
            {
                ConsoleColorUtil.WriteWarning("\nNo personal data records found.");
                return false;
            }

            Dictionary<int, string> principalNames =
                _principalService.GetAllPrincipals()
                    .ToDictionary(p => p.PrincipalID, p => p.FullName);

            Dictionary<int, string> categoryNames =
                _categoryService.GetAllCategories()
                    .ToDictionary(c => c.CategoryID, c => c.CategoryName);

            Dictionary<int, string> policyNames =
                _retentionPolicyService.GetAllPolicies()
                    .ToDictionary(p => p.PolicyID, p => p.PolicyName);

            ConsoleColorUtil.WriteHeading("\nAvailable Personal Data Records");
            ConsoleColorUtil.WriteSeparator("----------------------------------------");

            foreach (PersonalDataRecord record in records)
            {
                string principalName = principalNames.TryGetValue(
                    record.PrincipalID, out string? pName)
                    ? pName
                    : "Unknown";

                string categoryName = categoryNames.TryGetValue(
                    record.CategoryID, out string? cName)
                    ? cName
                    : "Unknown";

                string policyName = policyNames.TryGetValue(
                    record.PolicyID, out string? polName)
                    ? polName
                    : "Unknown";

                ConsoleColorUtil.WriteInfo(
                    $"ID: {record.RecordID} | Principal: {principalName} | Category: {categoryName} | Policy: {policyName} | Erased: {(record.IsErased ? "Yes" : "No")}");
            }

            ConsoleColorUtil.WriteSeparator("----------------------------------------");
            return true;
        }

        private void DisplayPersonalDataRecordList(List<PersonalDataRecord> records)
        {
            Dictionary<int, string> principalNames =
                _principalService.GetAllPrincipals()
                    .ToDictionary(p => p.PrincipalID, p => p.FullName);

            Dictionary<int, string> categoryNames =
                _categoryService.GetAllCategories()
                    .ToDictionary(c => c.CategoryID, c => c.CategoryName);

            Dictionary<int, RetentionPolicy> policies =
                _retentionPolicyService.GetAllPolicies()
                    .ToDictionary(p => p.PolicyID, p => p);

            foreach (PersonalDataRecord record in records)
            {
                string principalName = principalNames.TryGetValue(
                    record.PrincipalID, out string? pName)
                    ? pName
                    : "Unknown";

                string categoryName = categoryNames.TryGetValue(
                    record.CategoryID, out string? cName)
                    ? cName
                    : "Unknown";

                policies.TryGetValue(record.PolicyID, out RetentionPolicy? policy);

                PrintPersonalDataRecordDetails(
                    record,
                    principalName,
                    categoryName,
                    policy?.PolicyName ?? "Unknown",
                    policy?.LegalRetentionRequired ?? false);

                ConsoleColorUtil.WriteSeparator("----------------------------------------");
            }
        }

        private static void PrintRetentionPolicyDetails(RetentionPolicy policy)
        {
            ConsoleColorUtil.WriteInfo("Policy ID: " + policy.PolicyID);
            ConsoleColorUtil.WriteInfo("Policy Name: " + policy.PolicyName);
            ConsoleColorUtil.WriteInfo("Retention Period (Days): " + policy.RetentionPeriodDays);
            if (policy.LegalRetentionRequired)
            {
                ConsoleColorUtil.WriteWarning("Legal Retention Required: Yes");
            }
            else
            {
                ConsoleColorUtil.WriteInfo("Legal Retention Required: No");
            }
            ConsoleColorUtil.WriteInfo("Description: " + (policy.Description ?? "N/A"));
        }

        private static void PrintPersonalDataRecordDetails(
            PersonalDataRecord record,
            string principalName,
            string categoryName,
            string policyName,
            bool legalRetentionRequired)
        {
            ConsoleColorUtil.WriteInfo("Record ID: " + record.RecordID);
            ConsoleColorUtil.WriteInfo($"Principal: {principalName} (ID: {record.PrincipalID})");
            ConsoleColorUtil.WriteInfo($"Category: {categoryName} (ID: {record.CategoryID})");
            ConsoleColorUtil.WriteInfo($"Retention Policy: {policyName} (ID: {record.PolicyID})");
            if (legalRetentionRequired)
            {
                ConsoleColorUtil.WriteWarning("Legal Retention Required: Yes");
            }
            else
            {
                ConsoleColorUtil.WriteInfo("Legal Retention Required: No");
            }
            ConsoleColorUtil.WriteInfo("Description: " + (record.RecordDescription ?? "N/A"));
            ConsoleColorUtil.WriteInfo("Created At: " +
                record.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));
            ConsoleColorUtil.WriteInfo("Retention End Date: " +
                record.RetentionEndDate.ToString("yyyy-MM-dd HH:mm:ss"));
            ConsoleColorUtil.WriteInfo("Is Erased: " + (record.IsErased ? "Yes" : "No"));
        }

        private void RightsRequestMenu()
        {
            int choice;

            do
            {
                ClearScreen();

                ConsoleColorUtil.WriteSeparator("========================================");
                ConsoleColorUtil.WriteHeading(" RIGHTS REQUEST MANAGEMENT");
                ConsoleColorUtil.WriteSeparator("========================================");

                ConsoleColorUtil.WriteInfo("1. Submit Rights Request");
                ConsoleColorUtil.WriteInfo("2. View Rights Request by ID");
                ConsoleColorUtil.WriteInfo("3. View Requests by Principal");
                ConsoleColorUtil.WriteInfo("4. View All Rights Requests");
                ConsoleColorUtil.WriteInfo("5. Update Request Status");
                ConsoleColorUtil.WriteInfo("6. Process Overdue Requests");
                ConsoleColorUtil.WriteInfo("7. Process Erasure Request");
                ConsoleColorUtil.WriteInfo("8. Back to Main Menu");

                ConsoleColorUtil.WritePrompt("\nEnter your choice: ");

                string? input = Console.ReadLine();
                if (input == null)
                {
                    return;
                }

                if (!int.TryParse(input, out choice))
                {
                    ConsoleColorUtil.WriteError("Invalid input.");
                    WaitForKeyPress();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        SubmitRightsRequest();
                        break;

                    case 2:
                        ViewRightsRequestById();
                        break;

                    case 3:
                        ViewRightsRequestsByPrincipal();
                        break;

                    case 4:
                        ViewAllRightsRequests();
                        break;

                    case 5:
                        UpdateRightsRequestStatus();
                        break;

                    case 6:
                        ProcessOverdueRequests();
                        break;

                    case 7:
                        ProcessErasureRequest();
                        break;

                    case 8:
                        break;

                    default:
                        ConsoleColorUtil.WriteError("Invalid choice.");
                        break;
                }

                if (choice != 8)
                {
                    ConsoleColorUtil.WriteWarning("\nPress any key to continue...");
                    WaitForKeyPress();
                }

            } while (choice != 8);
        }

        private void SubmitRightsRequest()
        {
            try
            {
                if (!ShowAvailablePrincipals())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Principal ID: ");

                if (!int.TryParse(Console.ReadLine(), out int principalID))
                {
                    ConsoleColorUtil.WriteError("Invalid Principal ID.");
                    return;
                }

                if (_principalService.GetPrincipalById(principalID) == null)
                {
                    ConsoleColorUtil.WriteError("Principal not found.");
                    return;
                }

                ConsoleColorUtil.WritePrompt("Enter Request Type (Access or Erasure): ");
                string requestType = (Console.ReadLine() ?? "").Trim();

                int requestID =
                    _rightsRequestService.SubmitRequest(principalID, requestType);

                RightsRequest? createdRequest =
                    _rightsRequestService.GetRequestById(requestID);

                ConsoleColorUtil.WriteSuccess(
                    $"Rights request submitted successfully. Request ID: {requestID}");

                if (createdRequest != null)
                {
                    ConsoleColorUtil.WriteInfo(
                        "Requested Date: " +
                        createdRequest.RequestedAt.ToString("yyyy-MM-dd HH:mm:ss"));
                    ConsoleColorUtil.WriteInfo(
                        "Due Date: " +
                        createdRequest.DueDate.ToString("yyyy-MM-dd HH:mm:ss"));
                }
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to submit rights request.", ex);
            }
        }

        private void ViewRightsRequestById()
        {
            try
            {
                if (!ShowAvailableRightsRequests())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Request ID to view details: ");

                if (!int.TryParse(Console.ReadLine(), out int requestID))
                {
                    ConsoleColorUtil.WriteError("Invalid Request ID.");
                    return;
                }

                RightsRequest? request =
                    _rightsRequestService.GetRequestById(requestID);

                if (request == null)
                {
                    ConsoleColorUtil.WriteError("Rights request not found.");
                    return;
                }

                ConsoleColorUtil.WriteHeading("\nRights Request Details");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");
                DisplayRightsRequestList(new List<RightsRequest> { request });
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to retrieve rights request details.", ex);
            }
        }

        private void ViewRightsRequestsByPrincipal()
        {
            try
            {
                if (!ShowAvailablePrincipals())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Principal ID to view requests: ");

                if (!int.TryParse(Console.ReadLine(), out int principalID))
                {
                    ConsoleColorUtil.WriteError("Invalid Principal ID.");
                    return;
                }

                DataPrincipal? principal =
                    _principalService.GetPrincipalById(principalID);

                if (principal == null)
                {
                    ConsoleColorUtil.WriteError("Principal not found.");
                    return;
                }

                List<RightsRequest> requests =
                    _rightsRequestService.GetRequestsByPrincipalId(principalID);

                if (requests.Count == 0)
                {
                    ConsoleColorUtil.WriteWarning(
                        $"\nNo rights requests found for {principal.FullName}.");
                    return;
                }

                ConsoleColorUtil.WriteHeading(
                    $"\nRights Requests for {principal.FullName} (ID: {principal.PrincipalID})");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");
                DisplayRightsRequestList(requests);
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to retrieve rights requests.", ex);
            }
        }

        private void ViewAllRightsRequests()
        {
            try
            {
                List<RightsRequest> requests =
                    _rightsRequestService.GetAllRequests();

                if (requests.Count == 0)
                {
                    ConsoleColorUtil.WriteWarning("\nNo rights requests found.");
                    return;
                }

                ConsoleColorUtil.WriteHeading("\nAll Rights Requests");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");
                DisplayRightsRequestList(requests);
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to retrieve rights requests.", ex);
            }
        }

        private void UpdateRightsRequestStatus()
        {
            try
            {
                if (!ShowAvailableRightsRequests())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Request ID to update status: ");

                if (!int.TryParse(Console.ReadLine(), out int requestID))
                {
                    ConsoleColorUtil.WriteError("Invalid Request ID.");
                    return;
                }

                RightsRequest? request =
                    _rightsRequestService.GetRequestById(requestID);

                if (request == null)
                {
                    ConsoleColorUtil.WriteError("Rights request not found.");
                    return;
                }

                ConsoleColorUtil.WriteHeading("\nSelected Rights Request");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");
                DisplayRightsRequestList(new List<RightsRequest> { request });

                ConsoleColorUtil.WriteWarning(
                    "\nValid statuses: Received, InProgress, Completed, Rejected, Escalated");
                ConsoleColorUtil.WritePrompt("Enter new status: ");
                string newStatus = (Console.ReadLine() ?? "").Trim();

                if (string.Equals(newStatus, "Rejected", StringComparison.OrdinalIgnoreCase))
                {
                    ConsoleColorUtil.WritePrompt("Enter Rejection Reason: ");
                    string rejectionReason = (Console.ReadLine() ?? "").Trim();

                    if (string.IsNullOrWhiteSpace(rejectionReason))
                    {
                        ConsoleColorUtil.WriteError("Rejection reason is required.");
                        return;
                    }

                    _rightsRequestService.UpdateRequestStatus(
                        requestID,
                        newStatus,
                        rejectionReason);
                }
                else
                {
                    _rightsRequestService.UpdateRequestStatus(requestID, newStatus);
                }

                ConsoleColorUtil.WriteSuccess("Request status updated successfully.");
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to update request status.", ex);
            }
        }

        private void ProcessOverdueRequests()
        {
            try
            {
                _rightsRequestService.ProcessOverdueRequests();

                ConsoleColorUtil.WriteSuccess("\nOverdue requests processed successfully.");

                List<RightsRequest> requests =
                    _rightsRequestService.GetAllRequests();

                if (requests.Count == 0)
                {
                    ConsoleColorUtil.WriteWarning("No rights requests found.");
                    return;
                }

                ConsoleColorUtil.WriteHeading("\nCurrent Rights Request Statuses");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");
                DisplayRightsRequestList(requests);
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to process overdue requests.", ex);
            }
        }

        private void ProcessErasureRequest()
        {
            try
            {
                if (!ShowAvailableRightsRequests())
                {
                    return;
                }

                ConsoleColorUtil.WritePrompt("\nEnter Request ID to process erasure: ");

                if (!int.TryParse(Console.ReadLine(), out int requestID))
                {
                    ConsoleColorUtil.WriteError("Invalid Request ID.");
                    return;
                }

                RightsRequest? request =
                    _rightsRequestService.GetRequestById(requestID);

                if (request == null)
                {
                    ConsoleColorUtil.WriteError("Rights request not found.");
                    return;
                }

                ConsoleColorUtil.WriteHeading("\nSelected Rights Request");
                ConsoleColorUtil.WriteSeparator("----------------------------------------");
                DisplayRightsRequestList(new List<RightsRequest> { request });

                ConsoleColorUtil.WritePrompt("\nConfirm processing this erasure request? (Y/N): ");
                string confirm = (Console.ReadLine() ?? "").Trim().ToLower();

                if (confirm != "y" && confirm != "yes")
                {
                    ConsoleColorUtil.WriteWarning("Erasure request processing cancelled.");
                    return;
                }

                _rightsRequestService.ProcessErasureRequest(requestID);

                RightsRequest? updatedRequest =
                    _rightsRequestService.GetRequestById(requestID);

                Console.WriteLine();
                if (updatedRequest?.RequestStatus == "Completed")
                {
                    ConsoleColorUtil.WriteSuccess(
                        "Erasure request COMPLETED. Eligible personal data records have been erased.");
                }
                else if (updatedRequest?.RequestStatus == "Rejected")
                {
                    ConsoleColorUtil.WriteError(
                        "Erasure request REJECTED due to legal retention requirements.");
                    ConsoleColorUtil.WriteError(
                        "Reason: " + (updatedRequest.RejectionReason ?? "N/A"));
                }
                else
                {
                    ConsoleColorUtil.WriteSuccess("Erasure request processed.");
                }
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to process erasure request.", ex);
            }
        }

        private bool ShowAvailableRightsRequests()
        {
            List<RightsRequest> requests =
                _rightsRequestService.GetAllRequests();

            if (requests.Count == 0)
            {
                ConsoleColorUtil.WriteWarning("\nNo rights requests found.");
                return false;
            }

            Dictionary<int, string> principalNames =
                _principalService.GetAllPrincipals()
                    .ToDictionary(p => p.PrincipalID, p => p.FullName);

            ConsoleColorUtil.WriteHeading("\nAvailable Rights Requests");
            ConsoleColorUtil.WriteSeparator("----------------------------------------");

            foreach (RightsRequest request in requests)
            {
                string principalName = principalNames.TryGetValue(
                    request.PrincipalID, out string? pName)
                    ? pName
                    : "Unknown";

                ConsoleColorUtil.WriteInfo(
                    $"ID: {request.RequestID} | Principal: {principalName} (ID: {request.PrincipalID}) | Type: {request.RequestType} | Status: {request.RequestStatus}");
            }

            ConsoleColorUtil.WriteSeparator("----------------------------------------");
            return true;
        }

        private void DisplayRightsRequestList(List<RightsRequest> requests)
        {
            Dictionary<int, string> principalNames =
                _principalService.GetAllPrincipals()
                    .ToDictionary(p => p.PrincipalID, p => p.FullName);

            foreach (RightsRequest request in requests)
            {
                string principalName = principalNames.TryGetValue(
                    request.PrincipalID, out string? pName)
                    ? pName
                    : "Unknown";

                PrintRightsRequestDetails(request, principalName);
                ConsoleColorUtil.WriteSeparator("----------------------------------------");
            }
        }

        private static void PrintRightsRequestDetails(
            RightsRequest request,
            string principalName)
        {
            ConsoleColorUtil.WriteInfo("Request ID: " + request.RequestID);
            ConsoleColorUtil.WriteInfo($"Principal: {principalName} (ID: {request.PrincipalID})");
            ConsoleColorUtil.WriteInfo("Request Type: " + request.RequestType);

            if (request.RequestStatus == "Completed")
            {
                ConsoleColorUtil.WriteSuccess("Request Status: " + request.RequestStatus);
            }
            else if (request.RequestStatus == "Rejected")
            {
                ConsoleColorUtil.WriteError("Request Status: " + request.RequestStatus);
            }
            else if (request.RequestStatus == "Escalated")
            {
                ConsoleColorUtil.WriteWarning("Request Status: " + request.RequestStatus);
            }
            else
            {
                ConsoleColorUtil.WriteInfo("Request Status: " + request.RequestStatus);
            }

            ConsoleColorUtil.WriteInfo("Requested At: " +
                request.RequestedAt.ToString("yyyy-MM-dd HH:mm:ss"));
            ConsoleColorUtil.WriteInfo("Due Date: " +
                request.DueDate.ToString("yyyy-MM-dd HH:mm:ss"));
            ConsoleColorUtil.WriteInfo("Completed At: " +
                (request.CompletedAt.HasValue
                    ? request.CompletedAt.Value.ToString("yyyy-MM-dd HH:mm:ss")
                    : "N/A"));

            if (!string.IsNullOrWhiteSpace(request.RejectionReason))
            {
                ConsoleColorUtil.WriteError("Rejection Reason: " + request.RejectionReason);
            }
            else
            {
                ConsoleColorUtil.WriteInfo("Rejection Reason: N/A");
            }
        }

        private void PrivacyReportsMenu()
        {
            int choice;

            do
            {
                ClearScreen();

                ConsoleColorUtil.WriteSeparator("========================================");
                ConsoleColorUtil.WriteHeading(" PRIVACY REPORTS");
                ConsoleColorUtil.WriteSeparator("========================================");

                ConsoleColorUtil.WriteInfo("1. Consent Rate by Processing Purpose");
                ConsoleColorUtil.WriteInfo("2. Back to Main Menu");

                ConsoleColorUtil.WritePrompt("\nEnter your choice: ");

                string? input = Console.ReadLine();
                if (input == null)
                {
                    return;
                }

                if (!int.TryParse(input, out choice))
                {
                    ConsoleColorUtil.WriteError("Invalid input.");
                    WaitForKeyPress();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        ViewConsentRateByPurpose();
                        break;

                    case 2:
                        break;

                    default:
                        ConsoleColorUtil.WriteError("Invalid choice.");
                        break;
                }

                if (choice != 2)
                {
                    ConsoleColorUtil.WriteWarning("\nPress any key to continue...");
                    WaitForKeyPress();
                }

            } while (choice != 2);
        }

        private void ViewConsentRateByPurpose()
        {
            try
            {
                if (_reportService == null)
                {
                    ConsoleColorUtil.WriteError("Reporting service is not available.");
                    return;
                }

                List<ConsentRateReport> reportRows =
                    _reportService.GetConsentRateByPurpose();

                if (reportRows.Count == 0)
                {
                    ConsoleColorUtil.WriteWarning("\nNo processing purposes found for the report.");
                    return;
                }

                ConsoleColorUtil.WriteHeading("\nConsent Rate by Processing Purpose");
                ConsoleColorUtil.WriteSeparator("----------------------------------------------------------------------");
                ConsoleColorUtil.WriteInfo(
                    $"{"Purpose Name",-28} {"Total Consents",14} {"Active Consents",15} {"Consent Rate",12}");
                ConsoleColorUtil.WriteSeparator("----------------------------------------------------------------------");

                foreach (ConsentRateReport row in reportRows)
                {
                    ConsoleColorUtil.WriteInfo(
                        $"{row.PurposeName,-28} {row.TotalConsents,14} {row.ActiveConsents,15} {row.ConsentRate,11:0.00}%");
                }

                ConsoleColorUtil.WriteSeparator("----------------------------------------------------------------------");
                ConsoleColorUtil.WriteSuccess("Report generated successfully.");
            }
            catch (System.Exception ex)
            {
                DisplayError("Unable to generate consent rate report.", ex);
            }
        }

        private static void DisplayError(string contextMessage, System.Exception ex)
        {
            if (!string.IsNullOrWhiteSpace(contextMessage))
            {
                ConsoleColorUtil.WriteError(contextMessage);
            }

            if (ex is DataPrivacyException || ex is ArgumentException)
            {
                ConsoleColorUtil.WriteError(ex.Message);
            }
            else if (ex is TypeInitializationException)
            {
                ConsoleColorUtil.WriteError(
                    "Database configuration error. Please check appsettings.json and connection settings.");
            }
            else
            {
                ConsoleColorUtil.WriteError(
                    "A database or system error occurred. Please check that SQL Server is running and try again.");
            }
        }

        private void ClearScreen()
        {
            if (_isInteractive && !Console.IsOutputRedirected)
            {
                try
                {
                    Console.Clear();
                }
                catch (IOException)
                {
                }
            }
        }

        private void WaitForKeyPress()
        {
            if (_isInteractive && !Console.IsInputRedirected)
            {
                try
                {
                    Console.ReadKey();
                }
                catch (InvalidOperationException)
                {
                }
            }
        }
    }
}
