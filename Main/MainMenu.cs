
using DataPrivacyConsentManagement.Entity;
using DataPrivacyConsentManagement.Service;

namespace DataPrivacyConsentManagement.Main
{
    public class MainMenu
    {
        private readonly IDataPrincipalService _principalService;

        public MainMenu(IDataPrincipalService principalService)
        {
            _principalService = principalService;
        }

        public void ShowMenu()
        {
            int choice;

            do
            {
                Console.Clear();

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
                    Console.ReadKey();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        DataPrincipalMenu();
                        break;

                    case 2:
                        Console.WriteLine("Processing Purpose Management selected.");
                        break;

                    case 3:
                        Console.WriteLine("Data Category Management selected.");
                        break;

                    case 4:
                        Console.WriteLine("Purpose and Category Mapping selected.");
                        break;

                    case 5:
                        Console.WriteLine("Consent Management selected.");
                        break;

                    case 6:
                        Console.WriteLine("Rights Request Management selected.");
                        break;

                    case 7:
                        Console.WriteLine("Retention Policy Management selected.");
                        break;

                    case 8:
                        Console.WriteLine("Personal Data Record Management selected.");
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
                    Console.ReadKey();
                }

            } while (choice != 9);
        }

        private void DataPrincipalMenu()
        {
            int choice;

            do
            {
                Console.Clear();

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
                    Console.ReadKey();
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
                    Console.ReadKey();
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
                Console.WriteLine("Unable to register principal.");
                Console.WriteLine(ex.Message);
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
                Console.WriteLine("Unable to retrieve principal details.");
                Console.WriteLine(ex.Message);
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
                Console.WriteLine(ex.Message);
            }
        }
    }
}
