
using DataPrivacyConsentManagement.Entity;
using DataPrivacyConsentManagement.Exception;
using DataPrivacyConsentManagement.Service;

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

        public MainMenu(
            IDataPrincipalService principalService,
            IProcessingPurposeService purposeService,
            IDataCategoryService categoryService,
            IPurposeDataCategoryService mappingService,
            IConsentRecordService consentService,
            IRightsRequestService rightsRequestService,
            IRetentionPolicyService retentionPolicyService,
            IPersonalDataRecordService personalDataRecordService)
        {
            _principalService = principalService;
            _purposeService = purposeService;
            _categoryService = categoryService;
            _mappingService = mappingService;
            _consentService = consentService;
            _rightsRequestService = rightsRequestService;
            _retentionPolicyService = retentionPolicyService;
            _personalDataRecordService = personalDataRecordService;
        }

        public void ShowMenu()
        {
            int choice;

            do
            {
                ClearScreen();

                Console.WriteLine("========================================");
                Console.WriteLine(" DATA PRIVACY AND CONSENT MANAGEMENT");
                Console.WriteLine("========================================");

                Console.WriteLine("1. Data Principal Management");
                Console.WriteLine("2. Processing Purpose Management");
                Console.WriteLine("3. Data Category Management");
                Console.WriteLine("4. Purpose and Category Mapping");
                Console.WriteLine("5. Consent Management");
                Console.WriteLine("6. Rights Request Management");
                Console.WriteLine("7. Retention Policy Management");
                Console.WriteLine("8. Personal Data Record Management");
                Console.WriteLine("9. Exit");

                Console.Write("\nEnter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input.");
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
                        Console.WriteLine("Thank you for using the application!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

                if (choice != 9)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    WaitForKeyPress();
                }

            } while (choice != 9);
        }

        private void DataPrincipalMenu()
        {
            int choice;

            do
            {
                ClearScreen();

                Console.WriteLine("========================================");
                Console.WriteLine(" DATA PRINCIPAL MANAGEMENT");
                Console.WriteLine("========================================");

                Console.WriteLine("1. Add Data Principal");
                Console.WriteLine("2. View Principal by ID");
                Console.WriteLine("3. View All Principals");
                Console.WriteLine("4. Back to Main Menu");

                Console.Write("\nEnter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input.");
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
                        Console.WriteLine("Invalid choice.");
                        break;
                }

                if (choice != 4)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    WaitForKeyPress();
                }

            } while (choice != 4);
        }

        private void AddPrincipal()
        {
            Console.WriteLine("\nEnter principal details:");

            Console.Write("Full Name: ");
            string fullName = Console.ReadLine() ?? "";

            Console.Write("Email: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Phone Number: ");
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

                Console.WriteLine(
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
                    Console.WriteLine("\nNo principals found.");
                    return;
                }

                Console.WriteLine("\nAvailable Data Principals");
                Console.WriteLine("----------------------------------------");

                foreach (DataPrincipal principal in principals)
                {
                    Console.WriteLine(
                        $"ID: {principal.PrincipalID} | Name: {principal.FullName}");
                }

                Console.WriteLine("----------------------------------------");

                // Ask the user to select an ID
                Console.Write("\nEnter Principal ID to view details: ");

                if (!int.TryParse(Console.ReadLine(), out int principalID))
                {
                    Console.WriteLine("Invalid Principal ID.");
                    return;
                }

                DataPrincipal? selectedPrincipal =
                    _principalService.GetPrincipalById(principalID);

                if (selectedPrincipal == null)
                {
                    Console.WriteLine("Principal not found.");
                    return;
                }

                Console.WriteLine("\nPrincipal Details");
                Console.WriteLine("-------------------------");
                Console.WriteLine("ID: " + selectedPrincipal.PrincipalID);
                Console.WriteLine("Name: " + selectedPrincipal.FullName);
                Console.WriteLine("Email: " + selectedPrincipal.Email);
                Console.WriteLine("Phone: " + selectedPrincipal.PhoneNumber);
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
                    Console.WriteLine("\nNo principals found.");
                    return;
                }

                Console.WriteLine("\nRegistered Data Principals");
                Console.WriteLine("----------------------------------------");

                foreach (DataPrincipal principal in principals)
                {
                    Console.WriteLine("ID: " + principal.PrincipalID);
                    Console.WriteLine("Name: " + principal.FullName);
                    Console.WriteLine("Email: " + principal.Email);
                    Console.WriteLine("Phone: " + principal.PhoneNumber);
                    Console.WriteLine("----------------------------------------");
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

                Console.WriteLine("========================================");
                Console.WriteLine(" PROCESSING PURPOSE MANAGEMENT");
                Console.WriteLine("========================================");

                Console.WriteLine("1. Add Processing Purpose");
                Console.WriteLine("2. View Processing Purpose by ID");
                Console.WriteLine("3. View All Processing Purposes");
                Console.WriteLine("4. Back to Main Menu");

                Console.Write("\nEnter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input.");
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
                        Console.WriteLine("Invalid choice.");
                        break;
                }

                if (choice != 4)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    WaitForKeyPress();
                }

            } while (choice != 4);
        }

        private void AddPurpose()
        {
            Console.WriteLine("\nEnter processing purpose details:");

            Console.Write("Purpose Name: ");
            string purposeName = Console.ReadLine() ?? "";

            Console.Write("Description (optional): ");
            string? descriptionInput = Console.ReadLine();
            string? description = string.IsNullOrWhiteSpace(descriptionInput)
                ? null
                : descriptionInput.Trim();

            Console.Write("Is Active? (Y/N, default Y): ");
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
                Console.WriteLine("Invalid input. Please enter Y or N.");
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

                Console.WriteLine(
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

                Console.Write("\nEnter Purpose ID to view details: ");

                if (!int.TryParse(Console.ReadLine(), out int purposeID))
                {
                    Console.WriteLine("Invalid Purpose ID.");
                    return;
                }

                ProcessingPurpose? selectedPurpose =
                    _purposeService.GetPurposeById(purposeID);

                if (selectedPurpose == null)
                {
                    Console.WriteLine("Processing purpose not found.");
                    return;
                }

                Console.WriteLine("\nProcessing Purpose Details");
                Console.WriteLine("-------------------------");
                Console.WriteLine("ID: " + selectedPurpose.PurposeID);
                Console.WriteLine("Name: " + selectedPurpose.PurposeName);
                Console.WriteLine("Description: " + (selectedPurpose.Description ?? "N/A"));
                Console.WriteLine("Active: " + (selectedPurpose.IsActive ? "Yes" : "No"));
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
                    Console.WriteLine("\nNo processing purposes found.");
                    return;
                }

                Console.WriteLine("\nRegistered Processing Purposes");
                Console.WriteLine("----------------------------------------");

                foreach (ProcessingPurpose purpose in purposes)
                {
                    Console.WriteLine("ID: " + purpose.PurposeID);
                    Console.WriteLine("Name: " + purpose.PurposeName);
                    Console.WriteLine("Description: " + (purpose.Description ?? "N/A"));
                    Console.WriteLine("Active: " + (purpose.IsActive ? "Yes" : "No"));
                    Console.WriteLine("----------------------------------------");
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

                Console.WriteLine("========================================");
                Console.WriteLine(" DATA CATEGORY MANAGEMENT");
                Console.WriteLine("========================================");

                Console.WriteLine("1. Add Data Category");
                Console.WriteLine("2. View Data Category by ID");
                Console.WriteLine("3. View All Data Categories");
                Console.WriteLine("4. Back to Main Menu");

                Console.Write("\nEnter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input.");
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
                        Console.WriteLine("Invalid choice.");
                        break;
                }

                if (choice != 4)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    WaitForKeyPress();
                }

            } while (choice != 4);
        }

        private void AddCategory()
        {
            Console.WriteLine("\nEnter data category details:");

            Console.Write("Category Name: ");
            string categoryName = Console.ReadLine() ?? "";

            Console.Write("Description (optional): ");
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

                Console.WriteLine(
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

                Console.Write("\nEnter Category ID to view details: ");

                if (!int.TryParse(Console.ReadLine(), out int categoryID))
                {
                    Console.WriteLine("Invalid Category ID.");
                    return;
                }

                DataCategory? selectedCategory =
                    _categoryService.GetCategoryById(categoryID);

                if (selectedCategory == null)
                {
                    Console.WriteLine("Data category not found.");
                    return;
                }

                Console.WriteLine("\nData Category Details");
                Console.WriteLine("-------------------------");
                Console.WriteLine("ID: " + selectedCategory.CategoryID);
                Console.WriteLine("Name: " + selectedCategory.CategoryName);
                Console.WriteLine("Description: " + (selectedCategory.Description ?? "N/A"));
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
                    Console.WriteLine("\nNo data categories found.");
                    return;
                }

                Console.WriteLine("\nRegistered Data Categories");
                Console.WriteLine("----------------------------------------");

                foreach (DataCategory category in categories)
                {
                    Console.WriteLine("ID: " + category.CategoryID);
                    Console.WriteLine("Name: " + category.CategoryName);
                    Console.WriteLine("Description: " + (category.Description ?? "N/A"));
                    Console.WriteLine("----------------------------------------");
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

                Console.WriteLine("========================================");
                Console.WriteLine(" PURPOSE AND CATEGORY MAPPING");
                Console.WriteLine("========================================");

                Console.WriteLine("1. Assign Category to Processing Purpose");
                Console.WriteLine("2. View Categories Mapped to a Purpose");
                Console.WriteLine("3. View All Purpose-Category Mappings");
                Console.WriteLine("4. Back to Main Menu");

                Console.Write("\nEnter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input.");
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
                        Console.WriteLine("Invalid choice.");
                        break;
                }

                if (choice != 4)
                {
                    Console.WriteLine("\nPress any key to continue...");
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

                Console.Write("\nEnter Purpose ID: ");

                if (!int.TryParse(Console.ReadLine(), out int purposeID))
                {
                    Console.WriteLine("Invalid Purpose ID.");
                    return;
                }

                if (_purposeService.GetPurposeById(purposeID) == null)
                {
                    Console.WriteLine("Processing purpose not found.");
                    return;
                }

                if (!ShowAvailableCategories())
                {
                    return;
                }

                Console.Write("\nEnter Category ID: ");

                if (!int.TryParse(Console.ReadLine(), out int categoryID))
                {
                    Console.WriteLine("Invalid Category ID.");
                    return;
                }

                if (_categoryService.GetCategoryById(categoryID) == null)
                {
                    Console.WriteLine("Data category not found.");
                    return;
                }

                PurposeDataCategory mapping = new PurposeDataCategory(
                    purposeID,
                    categoryID);

                int mappingID = _mappingService.AddPurposeDataCategory(mapping);

                Console.WriteLine(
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

                Console.Write("\nEnter Purpose ID to view mapped categories: ");

                if (!int.TryParse(Console.ReadLine(), out int purposeID))
                {
                    Console.WriteLine("Invalid Purpose ID.");
                    return;
                }

                ProcessingPurpose? purpose =
                    _purposeService.GetPurposeById(purposeID);

                if (purpose == null)
                {
                    Console.WriteLine("Processing purpose not found.");
                    return;
                }

                List<PurposeDataCategory> mappings =
                    _mappingService.GetCategoriesByPurposeId(purposeID);

                if (mappings.Count == 0)
                {
                    Console.WriteLine(
                        $"\nNo categories are mapped to '{purpose.PurposeName}'.");
                    return;
                }

                Dictionary<int, string> categoryNames =
                    _categoryService.GetAllCategories()
                        .ToDictionary(c => c.CategoryID, c => c.CategoryName);

                Console.WriteLine(
                    $"\nMapped Categories for Purpose: {purpose.PurposeName} (ID: {purpose.PurposeID})");
                Console.WriteLine("----------------------------------------");

                foreach (PurposeDataCategory mapping in mappings)
                {
                    string categoryName = categoryNames.TryGetValue(
                        mapping.CategoryID, out string? name)
                        ? name
                        : "Unknown";

                    Console.WriteLine(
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
                    Console.WriteLine("\nNo purpose-category mappings found.");
                    return;
                }

                Dictionary<int, string> purposeNames =
                    _purposeService.GetAllPurposes()
                        .ToDictionary(p => p.PurposeID, p => p.PurposeName);

                Dictionary<int, string> categoryNames =
                    _categoryService.GetAllCategories()
                        .ToDictionary(c => c.CategoryID, c => c.CategoryName);

                Console.WriteLine("\nAll Purpose-Category Mappings");
                Console.WriteLine("----------------------------------------");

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

                    Console.WriteLine(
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
                Console.WriteLine("\nNo processing purposes found.");
                return false;
            }

            Console.WriteLine("\nAvailable Processing Purposes");
            Console.WriteLine("----------------------------------------");

            foreach (ProcessingPurpose purpose in purposes)
            {
                Console.WriteLine(
                    $"ID: {purpose.PurposeID} | Name: {purpose.PurposeName} | Active: {(purpose.IsActive ? "Yes" : "No")}");
            }

            Console.WriteLine("----------------------------------------");
            return true;
        }

        private bool ShowAvailableCategories()
        {
            List<DataCategory> categories =
                _categoryService.GetAllCategories();

            if (categories.Count == 0)
            {
                Console.WriteLine("\nNo data categories found.");
                return false;
            }

            Console.WriteLine("\nAvailable Data Categories");
            Console.WriteLine("----------------------------------------");

            foreach (DataCategory category in categories)
            {
                Console.WriteLine(
                    $"ID: {category.CategoryID} | Name: {category.CategoryName}");
            }

            Console.WriteLine("----------------------------------------");
            return true;
        }

        private void ConsentManagementMenu()
        {
            int choice;

            do
            {
                ClearScreen();

                Console.WriteLine("========================================");
                Console.WriteLine(" CONSENT MANAGEMENT");
                Console.WriteLine("========================================");

                Console.WriteLine("1. Give Consent");
                Console.WriteLine("2. View Consent by ID");
                Console.WriteLine("3. View Consents by Principal");
                Console.WriteLine("4. Withdraw Consent");
                Console.WriteLine("5. Check Processing Permission");
                Console.WriteLine("6. Back to Main Menu");

                Console.Write("\nEnter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input.");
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
                        Console.WriteLine("Invalid choice.");
                        break;
                }

                if (choice != 6)
                {
                    Console.WriteLine("\nPress any key to continue...");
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

                Console.Write("\nEnter Principal ID: ");

                if (!int.TryParse(Console.ReadLine(), out int principalID))
                {
                    Console.WriteLine("Invalid Principal ID.");
                    return;
                }

                if (_principalService.GetPrincipalById(principalID) == null)
                {
                    Console.WriteLine("Principal not found.");
                    return;
                }

                if (!ShowAvailablePurposes())
                {
                    return;
                }

                Console.Write("\nEnter Purpose ID: ");

                if (!int.TryParse(Console.ReadLine(), out int purposeID))
                {
                    Console.WriteLine("Invalid Purpose ID.");
                    return;
                }

                ConsentRecord consent = new ConsentRecord
                {
                    PrincipalID = principalID,
                    PurposeID = purposeID
                };

                int consentID = _consentService.GiveConsent(consent);

                Console.WriteLine(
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

                Console.Write("\nEnter Consent ID to view details: ");

                if (!int.TryParse(Console.ReadLine(), out int consentID))
                {
                    Console.WriteLine("Invalid Consent ID.");
                    return;
                }

                ConsentRecord? consent =
                    _consentService.GetConsentById(consentID);

                if (consent == null)
                {
                    Console.WriteLine("Consent record not found.");
                    return;
                }

                DataPrincipal? principal =
                    _principalService.GetPrincipalById(consent.PrincipalID);
                ProcessingPurpose? purpose =
                    _purposeService.GetPurposeById(consent.PurposeID);

                Console.WriteLine("\nConsent Details");
                Console.WriteLine("----------------------------------------");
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

                Console.Write("\nEnter Principal ID to view consents: ");

                if (!int.TryParse(Console.ReadLine(), out int principalID))
                {
                    Console.WriteLine("Invalid Principal ID.");
                    return;
                }

                DataPrincipal? principal =
                    _principalService.GetPrincipalById(principalID);

                if (principal == null)
                {
                    Console.WriteLine("Principal not found.");
                    return;
                }

                List<ConsentRecord> consents =
                    _consentService.GetConsentsByPrincipalId(principalID);

                if (consents.Count == 0)
                {
                    Console.WriteLine(
                        $"\nNo consent records found for {principal.FullName}.");
                    return;
                }

                Dictionary<int, string> purposeNames =
                    _purposeService.GetAllPurposes()
                        .ToDictionary(p => p.PurposeID, p => p.PurposeName);

                Console.WriteLine(
                    $"\nConsent Records for {principal.FullName} (ID: {principal.PrincipalID})");
                Console.WriteLine("----------------------------------------");

                foreach (ConsentRecord consent in consents)
                {
                    string purposeName = purposeNames.TryGetValue(
                        consent.PurposeID, out string? pName)
                        ? pName
                        : "Unknown";

                    PrintConsentDetails(consent, principal.FullName, purposeName);
                    Console.WriteLine("----------------------------------------");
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

                Console.Write("\nEnter Consent ID to withdraw: ");

                if (!int.TryParse(Console.ReadLine(), out int consentID))
                {
                    Console.WriteLine("Invalid Consent ID.");
                    return;
                }

                ConsentRecord? consent =
                    _consentService.GetConsentById(consentID);

                if (consent == null)
                {
                    Console.WriteLine("Consent record not found.");
                    return;
                }

                DataPrincipal? principal =
                    _principalService.GetPrincipalById(consent.PrincipalID);
                ProcessingPurpose? purpose =
                    _purposeService.GetPurposeById(consent.PurposeID);

                Console.WriteLine("\nSelected Consent Record");
                Console.WriteLine("----------------------------------------");
                PrintConsentDetails(
                    consent,
                    principal?.FullName ?? "Unknown",
                    purpose?.PurposeName ?? "Unknown");

                Console.Write("\nConfirm withdrawal of this consent? (Y/N): ");
                string confirm = (Console.ReadLine() ?? "").Trim().ToLower();

                if (confirm != "y" && confirm != "yes")
                {
                    Console.WriteLine("Consent withdrawal cancelled.");
                    return;
                }

                _consentService.WithdrawConsent(consentID);

                Console.WriteLine("Consent withdrawn successfully.");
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

                Console.Write("\nEnter Principal ID: ");

                if (!int.TryParse(Console.ReadLine(), out int principalID))
                {
                    Console.WriteLine("Invalid Principal ID.");
                    return;
                }

                if (_principalService.GetPrincipalById(principalID) == null)
                {
                    Console.WriteLine("Principal not found.");
                    return;
                }

                if (!ShowAvailablePurposes())
                {
                    return;
                }

                Console.Write("\nEnter Purpose ID: ");

                if (!int.TryParse(Console.ReadLine(), out int purposeID))
                {
                    Console.WriteLine("Invalid Purpose ID.");
                    return;
                }

                bool isAllowed =
                    _consentService.IsProcessingAllowed(principalID, purposeID);

                Console.WriteLine();
                if (isAllowed)
                {
                    Console.WriteLine(
                        "Processing Permission: ALLOWED (Purpose is active and valid consent is active and not expired).");
                }
                else
                {
                    Console.WriteLine(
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
                Console.WriteLine("\nNo principals found.");
                return false;
            }

            Console.WriteLine("\nAvailable Data Principals");
            Console.WriteLine("----------------------------------------");

            foreach (DataPrincipal principal in principals)
            {
                Console.WriteLine(
                    $"ID: {principal.PrincipalID} | Name: {principal.FullName}");
            }

            Console.WriteLine("----------------------------------------");
            return true;
        }

        private bool ShowAvailableConsents()
        {
            List<DataPrincipal> principals =
                _principalService.GetAllPrincipals();

            if (principals.Count == 0)
            {
                Console.WriteLine("\nNo consent records found.");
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
                Console.WriteLine("\nNo consent records found.");
                return false;
            }

            Console.WriteLine("\nAvailable Consent Records");
            Console.WriteLine("----------------------------------------");

            foreach ((ConsentRecord consent, string principalName) in allConsents
                .OrderBy(c => c.Consent.ConsentID))
            {
                string purposeName = purposeNames.TryGetValue(
                    consent.PurposeID, out string? pName)
                    ? pName
                    : "Unknown";

                Console.WriteLine(
                    $"ID: {consent.ConsentID} | Principal: {principalName} (ID: {consent.PrincipalID}) | Purpose: {purposeName} (ID: {consent.PurposeID}) | Status: {consent.ConsentStatus}");
            }

            Console.WriteLine("----------------------------------------");
            return true;
        }

        private static void PrintConsentDetails(
            ConsentRecord consent,
            string principalName,
            string purposeName)
        {
            Console.WriteLine("Consent ID: " + consent.ConsentID);
            Console.WriteLine($"Principal: {principalName} (ID: {consent.PrincipalID})");
            Console.WriteLine($"Purpose: {purposeName} (ID: {consent.PurposeID})");
            Console.WriteLine("Status: " + consent.ConsentStatus);
            Console.WriteLine("Given At: " + consent.GivenAt.ToString("yyyy-MM-dd HH:mm:ss"));
            Console.WriteLine("Withdrawn At: " +
                (consent.WithdrawnAt.HasValue
                    ? consent.WithdrawnAt.Value.ToString("yyyy-MM-dd HH:mm:ss")
                    : "N/A"));
            Console.WriteLine("Expires At: " +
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

                Console.WriteLine("========================================");
                Console.WriteLine(" RETENTION POLICY MANAGEMENT");
                Console.WriteLine("========================================");

                Console.WriteLine("1. Add Retention Policy");
                Console.WriteLine("2. View Retention Policy by ID");
                Console.WriteLine("3. View All Retention Policies");
                Console.WriteLine("4. Back to Main Menu");

                Console.Write("\nEnter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input.");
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
                        Console.WriteLine("Invalid choice.");
                        break;
                }

                if (choice != 4)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    WaitForKeyPress();
                }

            } while (choice != 4);
        }

        private void AddRetentionPolicy()
        {
            Console.WriteLine("\nEnter retention policy details:");

            Console.Write("Policy Name: ");
            string policyName = Console.ReadLine() ?? "";

            Console.Write("Retention Period (Days): ");
            if (!int.TryParse(Console.ReadLine(), out int retentionPeriodDays))
            {
                Console.WriteLine("Invalid retention period.");
                return;
            }

            Console.Write("Legal Retention Required? (Y/N): ");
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
                Console.WriteLine("Invalid input. Please enter Y or N.");
                return;
            }

            Console.Write("Description (optional): ");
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

                Console.WriteLine(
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

                Console.Write("\nEnter Policy ID to view details: ");

                if (!int.TryParse(Console.ReadLine(), out int policyID))
                {
                    Console.WriteLine("Invalid Policy ID.");
                    return;
                }

                RetentionPolicy? selectedPolicy =
                    _retentionPolicyService.GetPolicyById(policyID);

                if (selectedPolicy == null)
                {
                    Console.WriteLine("Retention policy not found.");
                    return;
                }

                Console.WriteLine("\nRetention Policy Details");
                Console.WriteLine("----------------------------------------");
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
                    Console.WriteLine("\nNo retention policies found.");
                    return;
                }

                Console.WriteLine("\nRegistered Retention Policies");
                Console.WriteLine("----------------------------------------");

                foreach (RetentionPolicy policy in policies)
                {
                    PrintRetentionPolicyDetails(policy);
                    Console.WriteLine("----------------------------------------");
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

                Console.WriteLine("========================================");
                Console.WriteLine(" PERSONAL DATA RECORD MANAGEMENT");
                Console.WriteLine("========================================");

                Console.WriteLine("1. Add Personal Data Record");
                Console.WriteLine("2. View Personal Data Record by ID");
                Console.WriteLine("3. View Records by Principal");
                Console.WriteLine("4. View All Personal Data Records");
                Console.WriteLine("5. View Expired Records");
                Console.WriteLine("6. Erase Personal Data Record");
                Console.WriteLine("7. Back to Main Menu");

                Console.Write("\nEnter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input.");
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
                        Console.WriteLine("Invalid choice.");
                        break;
                }

                if (choice != 7)
                {
                    Console.WriteLine("\nPress any key to continue...");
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

                Console.Write("\nEnter Principal ID: ");

                if (!int.TryParse(Console.ReadLine(), out int principalID))
                {
                    Console.WriteLine("Invalid Principal ID.");
                    return;
                }

                if (_principalService.GetPrincipalById(principalID) == null)
                {
                    Console.WriteLine("Principal not found.");
                    return;
                }

                if (!ShowAvailableCategories())
                {
                    return;
                }

                Console.Write("\nEnter Category ID: ");

                if (!int.TryParse(Console.ReadLine(), out int categoryID))
                {
                    Console.WriteLine("Invalid Category ID.");
                    return;
                }

                if (_categoryService.GetCategoryById(categoryID) == null)
                {
                    Console.WriteLine("Data category not found.");
                    return;
                }

                if (!ShowAvailableRetentionPolicies())
                {
                    return;
                }

                Console.Write("\nEnter Policy ID: ");

                if (!int.TryParse(Console.ReadLine(), out int policyID))
                {
                    Console.WriteLine("Invalid Policy ID.");
                    return;
                }

                Console.Write("Record Description (optional): ");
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

                Console.WriteLine(
                    $"Personal data record added successfully. Record ID: {recordID}");

                if (createdRecord != null)
                {
                    Console.WriteLine(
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

                Console.Write("\nEnter Record ID to view details: ");

                if (!int.TryParse(Console.ReadLine(), out int recordID))
                {
                    Console.WriteLine("Invalid Record ID.");
                    return;
                }

                PersonalDataRecord? record =
                    _personalDataRecordService.GetRecordById(recordID);

                if (record == null)
                {
                    Console.WriteLine("Personal data record not found.");
                    return;
                }

                Console.WriteLine("\nPersonal Data Record Details");
                Console.WriteLine("----------------------------------------");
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

                Console.Write("\nEnter Principal ID to view records: ");

                if (!int.TryParse(Console.ReadLine(), out int principalID))
                {
                    Console.WriteLine("Invalid Principal ID.");
                    return;
                }

                DataPrincipal? principal =
                    _principalService.GetPrincipalById(principalID);

                if (principal == null)
                {
                    Console.WriteLine("Principal not found.");
                    return;
                }

                List<PersonalDataRecord> records =
                    _personalDataRecordService.GetRecordsByPrincipalId(principalID);

                if (records.Count == 0)
                {
                    Console.WriteLine(
                        $"\nNo personal data records found for {principal.FullName}.");
                    return;
                }

                Console.WriteLine(
                    $"\nPersonal Data Records for {principal.FullName} (ID: {principal.PrincipalID})");
                Console.WriteLine("----------------------------------------");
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
                    Console.WriteLine("\nNo personal data records found.");
                    return;
                }

                Console.WriteLine("\nAll Personal Data Records");
                Console.WriteLine("----------------------------------------");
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
                    Console.WriteLine("\nNo expired personal data records found.");
                    return;
                }

                Console.WriteLine("\nExpired Personal Data Records");
                Console.WriteLine("----------------------------------------");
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

                Console.Write("\nEnter Record ID to erase: ");

                if (!int.TryParse(Console.ReadLine(), out int recordID))
                {
                    Console.WriteLine("Invalid Record ID.");
                    return;
                }

                PersonalDataRecord? record =
                    _personalDataRecordService.GetRecordById(recordID);

                if (record == null)
                {
                    Console.WriteLine("Personal data record not found.");
                    return;
                }

                Console.WriteLine("\nSelected Personal Data Record");
                Console.WriteLine("----------------------------------------");
                DisplayPersonalDataRecordList(new List<PersonalDataRecord> { record });

                Console.Write("\nConfirm erasure of this personal data record? (Y/N): ");
                string confirm = (Console.ReadLine() ?? "").Trim().ToLower();

                if (confirm != "y" && confirm != "yes")
                {
                    Console.WriteLine("Record erasure cancelled.");
                    return;
                }

                _personalDataRecordService.EraseRecord(recordID);

                Console.WriteLine("Personal data record erased successfully.");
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
                Console.WriteLine("\nNo retention policies found.");
                return false;
            }

            Console.WriteLine("\nAvailable Retention Policies");
            Console.WriteLine("----------------------------------------");

            foreach (RetentionPolicy policy in policies)
            {
                Console.WriteLine(
                    $"ID: {policy.PolicyID} | Name: {policy.PolicyName} | Days: {policy.RetentionPeriodDays} | Legal Retention: {(policy.LegalRetentionRequired ? "Yes" : "No")}");
            }

            Console.WriteLine("----------------------------------------");
            return true;
        }

        private bool ShowAvailablePersonalDataRecords()
        {
            List<PersonalDataRecord> records =
                _personalDataRecordService.GetAllRecords();

            if (records.Count == 0)
            {
                Console.WriteLine("\nNo personal data records found.");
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

            Console.WriteLine("\nAvailable Personal Data Records");
            Console.WriteLine("----------------------------------------");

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

                Console.WriteLine(
                    $"ID: {record.RecordID} | Principal: {principalName} | Category: {categoryName} | Policy: {policyName} | Erased: {(record.IsErased ? "Yes" : "No")}");
            }

            Console.WriteLine("----------------------------------------");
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

                Console.WriteLine("----------------------------------------");
            }
        }

        private static void PrintRetentionPolicyDetails(RetentionPolicy policy)
        {
            Console.WriteLine("Policy ID: " + policy.PolicyID);
            Console.WriteLine("Policy Name: " + policy.PolicyName);
            Console.WriteLine("Retention Period (Days): " + policy.RetentionPeriodDays);
            Console.WriteLine("Legal Retention Required: " +
                (policy.LegalRetentionRequired ? "Yes" : "No"));
            Console.WriteLine("Description: " + (policy.Description ?? "N/A"));
        }

        private static void PrintPersonalDataRecordDetails(
            PersonalDataRecord record,
            string principalName,
            string categoryName,
            string policyName,
            bool legalRetentionRequired)
        {
            Console.WriteLine("Record ID: " + record.RecordID);
            Console.WriteLine($"Principal: {principalName} (ID: {record.PrincipalID})");
            Console.WriteLine($"Category: {categoryName} (ID: {record.CategoryID})");
            Console.WriteLine($"Retention Policy: {policyName} (ID: {record.PolicyID})");
            Console.WriteLine("Legal Retention Required: " +
                (legalRetentionRequired ? "Yes" : "No"));
            Console.WriteLine("Description: " + (record.RecordDescription ?? "N/A"));
            Console.WriteLine("Created At: " +
                record.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));
            Console.WriteLine("Retention End Date: " +
                record.RetentionEndDate.ToString("yyyy-MM-dd HH:mm:ss"));
            Console.WriteLine("Is Erased: " + (record.IsErased ? "Yes" : "No"));
        }

        private void RightsRequestMenu()
        {
            int choice;

            do
            {
                ClearScreen();

                Console.WriteLine("========================================");
                Console.WriteLine(" RIGHTS REQUEST MANAGEMENT");
                Console.WriteLine("========================================");

                Console.WriteLine("1. Submit Rights Request");
                Console.WriteLine("2. View Rights Request by ID");
                Console.WriteLine("3. View Requests by Principal");
                Console.WriteLine("4. View All Rights Requests");
                Console.WriteLine("5. Update Request Status");
                Console.WriteLine("6. Process Overdue Requests");
                Console.WriteLine("7. Process Erasure Request");
                Console.WriteLine("8. Back to Main Menu");

                Console.Write("\nEnter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input.");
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
                        Console.WriteLine("Invalid choice.");
                        break;
                }

                if (choice != 8)
                {
                    Console.WriteLine("\nPress any key to continue...");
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

                Console.Write("\nEnter Principal ID: ");

                if (!int.TryParse(Console.ReadLine(), out int principalID))
                {
                    Console.WriteLine("Invalid Principal ID.");
                    return;
                }

                if (_principalService.GetPrincipalById(principalID) == null)
                {
                    Console.WriteLine("Principal not found.");
                    return;
                }

                Console.Write("Enter Request Type (Access or Erasure): ");
                string requestType = (Console.ReadLine() ?? "").Trim();

                int requestID =
                    _rightsRequestService.SubmitRequest(principalID, requestType);

                RightsRequest? createdRequest =
                    _rightsRequestService.GetRequestById(requestID);

                Console.WriteLine(
                    $"Rights request submitted successfully. Request ID: {requestID}");

                if (createdRequest != null)
                {
                    Console.WriteLine(
                        "Requested Date: " +
                        createdRequest.RequestedAt.ToString("yyyy-MM-dd HH:mm:ss"));
                    Console.WriteLine(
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

                Console.Write("\nEnter Request ID to view details: ");

                if (!int.TryParse(Console.ReadLine(), out int requestID))
                {
                    Console.WriteLine("Invalid Request ID.");
                    return;
                }

                RightsRequest? request =
                    _rightsRequestService.GetRequestById(requestID);

                if (request == null)
                {
                    Console.WriteLine("Rights request not found.");
                    return;
                }

                Console.WriteLine("\nRights Request Details");
                Console.WriteLine("----------------------------------------");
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

                Console.Write("\nEnter Principal ID to view requests: ");

                if (!int.TryParse(Console.ReadLine(), out int principalID))
                {
                    Console.WriteLine("Invalid Principal ID.");
                    return;
                }

                DataPrincipal? principal =
                    _principalService.GetPrincipalById(principalID);

                if (principal == null)
                {
                    Console.WriteLine("Principal not found.");
                    return;
                }

                List<RightsRequest> requests =
                    _rightsRequestService.GetRequestsByPrincipalId(principalID);

                if (requests.Count == 0)
                {
                    Console.WriteLine(
                        $"\nNo rights requests found for {principal.FullName}.");
                    return;
                }

                Console.WriteLine(
                    $"\nRights Requests for {principal.FullName} (ID: {principal.PrincipalID})");
                Console.WriteLine("----------------------------------------");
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
                    Console.WriteLine("\nNo rights requests found.");
                    return;
                }

                Console.WriteLine("\nAll Rights Requests");
                Console.WriteLine("----------------------------------------");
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

                Console.Write("\nEnter Request ID to update status: ");

                if (!int.TryParse(Console.ReadLine(), out int requestID))
                {
                    Console.WriteLine("Invalid Request ID.");
                    return;
                }

                RightsRequest? request =
                    _rightsRequestService.GetRequestById(requestID);

                if (request == null)
                {
                    Console.WriteLine("Rights request not found.");
                    return;
                }

                Console.WriteLine("\nSelected Rights Request");
                Console.WriteLine("----------------------------------------");
                DisplayRightsRequestList(new List<RightsRequest> { request });

                Console.WriteLine(
                    "\nValid statuses: Received, InProgress, Completed, Rejected, Escalated");
                Console.Write("Enter new status: ");
                string newStatus = (Console.ReadLine() ?? "").Trim();

                if (string.Equals(newStatus, "Rejected", StringComparison.OrdinalIgnoreCase))
                {
                    Console.Write("Enter Rejection Reason: ");
                    string rejectionReason = (Console.ReadLine() ?? "").Trim();

                    if (string.IsNullOrWhiteSpace(rejectionReason))
                    {
                        Console.WriteLine("Rejection reason is required.");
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

                Console.WriteLine("Request status updated successfully.");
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

                Console.WriteLine("\nOverdue requests processed successfully.");

                List<RightsRequest> requests =
                    _rightsRequestService.GetAllRequests();

                if (requests.Count == 0)
                {
                    Console.WriteLine("No rights requests found.");
                    return;
                }

                Console.WriteLine("\nCurrent Rights Request Statuses");
                Console.WriteLine("----------------------------------------");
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

                Console.Write("\nEnter Request ID to process erasure: ");

                if (!int.TryParse(Console.ReadLine(), out int requestID))
                {
                    Console.WriteLine("Invalid Request ID.");
                    return;
                }

                RightsRequest? request =
                    _rightsRequestService.GetRequestById(requestID);

                if (request == null)
                {
                    Console.WriteLine("Rights request not found.");
                    return;
                }

                Console.WriteLine("\nSelected Rights Request");
                Console.WriteLine("----------------------------------------");
                DisplayRightsRequestList(new List<RightsRequest> { request });

                Console.Write("\nConfirm processing this erasure request? (Y/N): ");
                string confirm = (Console.ReadLine() ?? "").Trim().ToLower();

                if (confirm != "y" && confirm != "yes")
                {
                    Console.WriteLine("Erasure request processing cancelled.");
                    return;
                }

                _rightsRequestService.ProcessErasureRequest(requestID);

                RightsRequest? updatedRequest =
                    _rightsRequestService.GetRequestById(requestID);

                Console.WriteLine();
                if (updatedRequest?.RequestStatus == "Completed")
                {
                    Console.WriteLine(
                        "Erasure request COMPLETED. Eligible personal data records have been erased.");
                }
                else if (updatedRequest?.RequestStatus == "Rejected")
                {
                    Console.WriteLine(
                        "Erasure request REJECTED due to legal retention requirements.");
                    Console.WriteLine(
                        "Reason: " + (updatedRequest.RejectionReason ?? "N/A"));
                }
                else
                {
                    Console.WriteLine("Erasure request processed.");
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
                Console.WriteLine("\nNo rights requests found.");
                return false;
            }

            Dictionary<int, string> principalNames =
                _principalService.GetAllPrincipals()
                    .ToDictionary(p => p.PrincipalID, p => p.FullName);

            Console.WriteLine("\nAvailable Rights Requests");
            Console.WriteLine("----------------------------------------");

            foreach (RightsRequest request in requests)
            {
                string principalName = principalNames.TryGetValue(
                    request.PrincipalID, out string? pName)
                    ? pName
                    : "Unknown";

                Console.WriteLine(
                    $"ID: {request.RequestID} | Principal: {principalName} (ID: {request.PrincipalID}) | Type: {request.RequestType} | Status: {request.RequestStatus}");
            }

            Console.WriteLine("----------------------------------------");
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
                Console.WriteLine("----------------------------------------");
            }
        }

        private static void PrintRightsRequestDetails(
            RightsRequest request,
            string principalName)
        {
            Console.WriteLine("Request ID: " + request.RequestID);
            Console.WriteLine($"Principal: {principalName} (ID: {request.PrincipalID})");
            Console.WriteLine("Request Type: " + request.RequestType);
            Console.WriteLine("Request Status: " + request.RequestStatus);
            Console.WriteLine("Requested At: " +
                request.RequestedAt.ToString("yyyy-MM-dd HH:mm:ss"));
            Console.WriteLine("Due Date: " +
                request.DueDate.ToString("yyyy-MM-dd HH:mm:ss"));
            Console.WriteLine("Completed At: " +
                (request.CompletedAt.HasValue
                    ? request.CompletedAt.Value.ToString("yyyy-MM-dd HH:mm:ss")
                    : "N/A"));
            Console.WriteLine("Rejection Reason: " +
                (request.RejectionReason ?? "N/A"));
        }

        private static void DisplayError(string contextMessage, System.Exception ex)
        {
            if (!string.IsNullOrWhiteSpace(contextMessage))
            {
                Console.WriteLine(contextMessage);
            }

            if (ex is DataPrivacyException || ex is ArgumentException)
            {
                Console.WriteLine(ex.Message);
            }
            else if (ex is TypeInitializationException)
            {
                Console.WriteLine(
                    "Database configuration error. Please check appsettings.json and connection settings.");
            }
            else
            {
                Console.WriteLine(
                    "A database or system error occurred. Please check that SQL Server is running and try again.");
            }
        }

        private static void ClearScreen()
        {
            if (!Console.IsOutputRedirected)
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

        private static void WaitForKeyPress()
        {
            if (!Console.IsInputRedirected)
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
