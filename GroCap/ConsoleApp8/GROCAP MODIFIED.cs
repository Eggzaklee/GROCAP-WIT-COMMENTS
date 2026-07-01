using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp7
{
    internal class Program
    {

        static string CurrentUser = "";
        static string UserFolder = "";

        static double Budget = 0;
        static double SavingsGoal = 0;

        static string Visits = "";
        static string Members = "";

        static double CurrentTotal = 0;
        static double RemainingBudget = 0;
        static double CurrentSavings = 0;

        static double ShoppingLimit = 0;

        static double SavingsUsed = 0;

        static double RecommendedSpending = 0;

        static List<string> EssentialItems = new List<string> { "Rice","Bread","Eggs","Water","Milk","Vegetables","Fish","Chicken","Cooking Oil","Salt","Sugar"};
        class InventoryItem
        {
            public string Name;
            public double Price;
            public int Quantity;
        }

        

        static void Main(string[] args) 
        {
            Directory.CreateDirectory("Users");

            StartMenu();
        } 

        //==================================================
        // MENUS
        //==================================================

        static void StartMenu()
        {
            while (true)
            {
                Header("LOGIN");
                Header2("LOGIN");

                Console.WriteLine("[1] Login");
                Console.WriteLine("[2] Sign Up");
                Console.WriteLine("[3] Exit");

                Console.Write("\nChoice: ");

                switch (Console.ReadLine())
                {
                    case "1":

                        Login();
                        break;

                    case "2":

                        SignUp();
                        break;

                    case "3":

                        Environment.Exit(0);
                        break;

                    default:

                        Error("Invalid choice.");
                        break;
                }
            }
        }

        static void Dashboard()
        {
            // Keep showing the dashboard until the user logs out
            while (true)
            {
                // Load the user's profile information
                LoadProfile();

                // Calculate current inventory values
                CalculateInventory();

                // Display the dashboard header
                Header("DASHBOARD");
                Header2("DASHBOARD");

                // Welcome message
                Console.WriteLine($"Welcome, {CurrentUser}!");

                Console.WriteLine();

                // Display household information
                Console.WriteLine($"Members         : {Members}");
                Console.WriteLine($"Visits          : {Visits}");
                Console.WriteLine($"Budget          : ${Budget}");
                Console.WriteLine($"Savings Goal    : ${SavingsGoal}");
                Console.WriteLine($"Current Savings : ${CurrentSavings}");

                Console.WriteLine("--------------------------------------------------------------------------------------------------");

                // Dashboard menu
                Console.WriteLine("[1] Account");
                Console.WriteLine("[2] Grocery Planner");
                Console.WriteLine("[3] Inventory");
                Console.WriteLine("[4] Savings Tracker");
                Console.WriteLine("[5] Logout");

                // Get user's choice
                Console.Write("\nChoice: ");
                string choice = Console.ReadLine();

                // Check if nothing was entered
                if (string.IsNullOrEmpty(choice))
                {
                    Error("\nPlease input an option.");
                    Console.Clear();
                    continue;
                }

                // Open selected menu
                switch (choice)
                {
                    case "1":
                        AccountInformation();
                        break;

                    case "2":
                        PlannerConfirmation();
                        break;

                    case "3":
                        InventoryMenu();
                        break;

                    case "4":
                        SavingsTracker();
                        break;

                    case "5":
                        // Reset user data when logging out
                        CurrentUser = "";
                        UserFolder = "";
                        Budget = 0;
                        SavingsGoal = 0;
                        CurrentSavings = 0;
                        CurrentTotal = 0;
                        return;

                    default:
                        Error("Invalid choice.");
                        break;
                }
            }
        }

        static void PlannerConfirmation()
        {
            // Ask if the user wants a generated grocery plan
            while (true)
            {
                Header("PLANNER");
                Header2("PLANNER");

                Console.Write("Would you like GROCAP to generate your grocery planner? (Y/N): ");

                string choice = Console.ReadLine().ToUpper();

                if (choice == "Y")
                {
                    // Generate grocery planner
                    GroceryPlanner();
                }
                else if (choice == "N")
                {
                    // Exit planner confirmation
                    break;
                }
                else
                {
                    Error("Invalid choice.");
                }
            }

            // Go to inventory menu
            InventoryMenu();
        }

        static void InventoryMenu()
        {
            // Keep showing inventory menu
            while (true)
            {
                Header("INVENTORY");
                Header2("INVENTORY");

                // Display inventory items
                ViewInventory();

                // Inventory menu
                Console.WriteLine("\n[1] Add Item");
                Console.WriteLine("[2] Update Quantity");
                Console.WriteLine("[3] Remove Item");
                Console.WriteLine("[4] Finalize Grocery Plan");
                Console.WriteLine("[5] Back to Dashboard");

                Console.Write("\nChoice: ");
                string choice = Console.ReadLine();

                // Check for empty input
                if (string.IsNullOrEmpty(choice))
                {
                    Error("\nPlease input an option.");
                    continue;
                }

                // Perform selected action
                switch (choice)
                {
                    case "1":
                        AddInventory();
                        break;

                    case "2":
                        UpdateInventory();
                        break;

                    case "3":
                        RemoveInventory();
                        break;

                    case "4":
                        FinalizeGroceryPlan();
                        break;

                    case "5":
                        // Return to dashboard
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        continue;
                }
            }
        }

        static void SavingsTracker()
        {
            // Get the savings history file
            string historyPath = Path.Combine(UserFolder, "SavingsHistory.txt");

            // Read all history records
            string[] history = File.ReadAllLines(historyPath);

            Header("SAVINGS TRACKER");
            Header2("SAVINGS TRACKER");

            // Display current savings
            Console.WriteLine($"Current Savings: ${CurrentSavings}\n");

            Console.WriteLine("--------------------------------");
            Console.WriteLine("Savings History:");
            Console.WriteLine("-----------------");
            Console.WriteLine("Date\t\tSavings");

            // Display every savings record
            foreach (string line in history)
            {
                string[] data = line.Split('|');
                string date = data[0];
                double savings = double.Parse(data[1]);

                Console.WriteLine($"{date}: ${savings}");
            }

            Console.WriteLine("--------------------------------");

            // Display savings goal and visits
            Console.WriteLine("Savings Goal: $" + SavingsGoal);
            Console.WriteLine("\nStore Vists: " + Visits);

            Pause();
        }

        static void AccountInformation()
        {
            // Get profile file
            string profilePath = Path.Combine(UserFolder, "Profile.txt");

            // Read profile data
            string[] profile = File.ReadAllLines(profilePath);

            string savedPassword = "";

            Header("ACCOUNT INFOFRMATION");
            Header2("ACCOUNT INFOFRMATION");

            // Display profile information
            foreach (string line in profile)
            {
                Console.WriteLine(line.Replace("|", ": "));

                string[] data = line.Split('|');

                // Save password if found
                if (data[0] == "Password")
                {
                    savedPassword = data[1];
                }
            }

            Console.WriteLine();
            Console.Write("Update household information? (Y/N): ");

            string choice = Console.ReadLine().ToUpper();

            // Return if user chooses not to update
            if (choice != "Y")
                return;

            while (true)
            {
                Console.Clear();

                // Update menu
                Console.WriteLine("\n\n=================================");
                Console.WriteLine(" UPDATE HOUSEHOLD INFORMATION" +
                    "\n(Leave blank to keep current value.)");
                Console.WriteLine("=================================\n");

                // Store new values
                string gmail = "";
                string budget = "";
                string savings = "";
                string visits = "";
                string members = "";

                while (true)
                {
                    Console.Clear();

                    // Get new Gmail
                    Console.Write("Gmail: ");
                    string newgmail = Console.ReadLine();

                    if (string.IsNullOrEmpty(gmail))
                    {
                        gmail = newgmail;
                    }
                    else if (!gmail.EndsWith("@gmail.com"))
                    {
                        Console.WriteLine("Invalid Gmail address!");
                        Pause();
                        Console.Clear();
                        continue;
                    }

                    // Get new budget
                    Console.Write("Monthly Grocery Budget: $");
                    string newbudget = Console.ReadLine();
                    double testBudget;

                    if (string.IsNullOrEmpty(budget))
                    {
                        budget = newbudget;
                    }
                    else if (!double.TryParse(newbudget, out testBudget))
                    {
                        Console.WriteLine("Please enter a valid budget.");
                        Pause();
                        continue;
                    }

                    // Get new savings goal
                    Console.Write("Target Savings: $");
                    string newsavings = Console.ReadLine();
                    double testsavings;

                    if (string.IsNullOrEmpty(savings))
                    {
                        savings = newsavings;
                    }
                    else if (!double.TryParse(newsavings, out testsavings))
                    {
                        Console.WriteLine("Please enter a valid budget.");
                        Pause();
                        continue;
                    }

                    // Visit frequency menu
                    Console.WriteLine("\nHow often do you go to the supermarket?\n");

                    Console.WriteLine("[1] Every Week");
                    Console.WriteLine("[2] Every 2 Weeks");
                    Console.WriteLine("[3] Every 3 Weeks");
                    Console.WriteLine("[4] Once a Month");

                    Console.Write("\nChoice: ");

                    string newvisits = Console.ReadLine();

                    if (string.IsNullOrEmpty(newvisits))
                    {
                        visits = newvisits;
                    }
                    else if (newvisits == "1")
                    {
                        newvisits = "Every Week";
                    }
                    else if (newvisits == "2")
                    {
                        newvisits = "Every 2 Weeks";
                    }
                    else if (newvisits == "3")
                    {
                        newvisits = "Every 3 Weeks";
                    }
                    else if (newvisits == "4")
                    {
                        newvisits = "Once a Month";
                    }
                    else if (newvisits != "1" && newvisits != "2" && newvisits != "3" && newvisits != "4")
                    {
                        Console.WriteLine("\nInvalid choice.");
                        Pause();
                        continue;
                    }

                    // Household members menu
                    Console.WriteLine("\nHow many family members are in your household?\n");

                    Console.WriteLine("[1] 1 - 3 Family Members");
                    Console.WriteLine("[2] 4 - 7 Family Members");
                    Console.WriteLine("[3] 8 - 10 Family Members");
                    Console.WriteLine("[4] More than 10 Family Members");

                    Console.Write("\nChoice: ");

                    string newmember = Console.ReadLine();

                    if (string.IsNullOrEmpty(newmember))
                    {
                        members = newmember;
                    }
                    else if (newmember == "1")
                    {
                        members = "1 - 3 Family Members";
                    }
                    else if (newmember == "2")
                    {
                        members = "4 - 7 Family Members";
                    }
                    else if (newmember == "3")
                    {
                        members = "8 - 10 Family Members";
                    }
                    else if (newmember == "4")
                    {
                        members = "More than 10 Family Members";
                    }
                    else if (newmember != "1" && newmember != "2" && newmember != "3" && newmember != "4")
                    {
                        Console.WriteLine("\nInvalid choice.");
                        Pause();
                        continue;
                    }

                    break;
                }

                // Save updated profile
                SaveProfile(gmail, budget, savings, visits, members);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nProfile Updated!");
                Console.ResetColor();

                Pause();
                return;
            }
        }

        //==================================================
        // LOGIN
        //==================================================

        static void Login()
        {
            // Keep asking until login is successful
            while (true)
            {
                // Display login screen
                Header("LOGIN");
                Header2("LOGIN");

                // Get username
                Console.Write("Username: ");
                string username = Console.ReadLine().Trim();

                // Go back to previous menu
                if (username.ToUpper() == "B")
                    return;

                // Get user's folder
                string userFolder = Path.Combine("Users", username);

                // Check if account exists
                if (!Directory.Exists(userFolder))
                {
                    Error("Account not found.");
                    continue;
                }

                // Check if username is empty
                else if (string.IsNullOrEmpty(username))
                {
                    Error("Please enter a username.");
                    continue;
                }

                // Get password
                Console.Write("Password: ");
                string password = Console.ReadLine();

                // Go back
                if (password.ToUpper() == "B")
                    return;

                // Get profile file
                string profilePath = Path.Combine(userFolder, "Profile.txt");

                string savedPassword = "";

                // Read saved password
                foreach (string line in File.ReadAllLines(profilePath))
                {
                    string[] data = line.Split('|');

                    if (data[0] == "Password")
                    {
                        savedPassword = data[1];
                        break;
                    }
                }

                // Check password
                if (password != savedPassword)
                {
                    Console.Write("\nForgot Password? (Y/N): ");

                    string answer = Console.ReadLine().ToUpper();

                    if (answer == "Y")
                    {
                        // Open password recovery
                        ChangePassword();
                    }
                    else if (answer == "N")
                    {
                        Error("\nPlease retry password.");
                        continue;
                    }
                    else if (string.IsNullOrEmpty(answer))
                    {
                        Error("Please input an option.");
                        continue;
                    }
                    else
                    {
                        Error("Incorrect password.");
                    }
                }

                // Save current user information
                CurrentUser = username;
                UserFolder = userFolder;

                // Load profile and open dashboard
                LoadProfile();
                Dashboard();

                return;
            }
        }

        static void SignUp()
        {
            // Keep showing sign up until account is created
            while (true)
            {
                // Display sign up screen
                Header("SIGN UP");
                Header2("SIGN UP");

                // Get Gmail
                Console.Write("Enter Email (@gmail.com): ");
                string gmail = Console.ReadLine().Trim().ToLower();

                // Go back
                if (gmail.ToUpper() == "B")
                    return;

                // Validate Gmail format
                if (!Regex.IsMatch(gmail, @"^[a-zA-Z][a-zA-Z0-9._]{2,}@gmail\.com$"))
                {
                    Console.WriteLine();
                    Console.WriteLine("Invalid Gmail format.");
                    Console.WriteLine("Example: juan123@gmail.com");
                    Pause();
                    Console.Clear();
                    continue;
                }

                // Check if Gmail is empty
                if (string.IsNullOrEmpty(gmail))
                {
                    Console.WriteLine();
                    Console.WriteLine("Please enter email account.\n");
                    Pause();
                    Console.Clear();
                    continue;
                }

                // Check Gmail domain
                if (!gmail.EndsWith("@gmail.com"))
                {
                    Console.WriteLine("Invalid Gmail address!");
                    Pause();
                    Console.Clear();
                    continue;
                }

                // Get username
                Console.Write("Create Username: ");
                string username = Console.ReadLine().Trim().ToLower();

                // Go back
                if (username.ToUpper() == "B")
                    return;

                // Check if username is empty
                if (string.IsNullOrEmpty(username))
                {
                    Console.WriteLine();
                    Console.WriteLine("Please enter a username.\n");
                    Pause();
                    Console.Clear();
                    continue;
                }

                // Validate username
                if (!Regex.IsMatch(username, @"^[a-zA-Z][a-zA-Z0-9._]{1,}$"))
                {
                    Console.WriteLine();
                    Console.WriteLine("Invalid username format.");
                    Console.WriteLine("Example: juan123/Juan.");
                    Pause();
                    Console.Clear();
                    continue;
                }

                // Create user folder path
                string userFolder = Path.Combine("Users", username);

                // Check if username already exists
                if (Directory.Exists(userFolder))
                {
                    Console.WriteLine();
                    Console.WriteLine("Username already exists!\n");
                    Pause();
                    Console.Clear();
                    continue;
                }

                // Get password
                Console.Write("Password: ");
                string password = Console.ReadLine().Trim();

                // Go back
                if (password.ToUpper() == "B")
                    return;

                // Check if password is empty
                if (string.IsNullOrEmpty(password))
                {
                    Console.WriteLine();
                    Console.WriteLine("Please enter a password.\n");
                    Pause();
                    Console.Clear();
                    continue;
                }

                // Confirm password
                Console.Write("Confirm Password: ");
                string repassword = Console.ReadLine();

                // Go back
                if (repassword.ToUpper() == "B")
                    return;

                // Check if passwords match
                if (password != repassword)
                {
                    Console.WriteLine("\nPasswords do not match.\n");
                    Pause();
                    Console.Clear();
                    continue;
                }

                // Display welcome message
                Header("SIGN UP");
                Header2("SIGN UP");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n\nWELCOME!");
                Console.ResetColor();

                // Show privacy notice
                Console.WriteLine("Before we set up your account...");
                // (rest of consent text)

                // Get consent
                string consent = Console.ReadLine();

                switch (consent)
                {
                    case "1":
                        // Continue sign up
                        Pause();
                        Console.Clear();
                        break;

                    case "2":
                        // Cancel account creation
                        Console.WriteLine("You must consent to create an account.");
                        Pause();
                        Console.Clear();
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        Pause();
                        Console.Clear();
                        continue;
                }

                // Ask household information
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Clear();

                    // Get grocery budget
                    Console.Write("\nTarget Grocery Budget (e.g., $1000): ");
                    string budget = Console.ReadLine();

                    double testBudget;

                    if (string.IsNullOrEmpty(budget))
                    {
                        Console.WriteLine("Please enter an amount.");
                        Pause();
                        Console.Clear();
                        continue;
                    }
                    else if (!double.TryParse(budget, out testBudget))
                    {
                        Console.WriteLine("Please enter a valid budget.");
                        Pause();
                        continue;
                    }

                    // Get savings goal
                    Console.Write("\nTarget Grocery Savings (e.g., $500): ");
                    string savings = Console.ReadLine();

                    double testSavings;

                    if (string.IsNullOrEmpty(savings))
                    {
                        Console.WriteLine("Please enter an amount.");
                        Pause();
                        Console.Clear();
                        continue;
                    }
                    else if (!double.TryParse(savings, out testSavings))
                    {
                        Console.WriteLine("Please enter a valid savings amount.");
                        Pause();
                        continue;
                    }

                    string visits = "";
                    string members = "";

                    // Ask shopping frequency
                    Console.Write("\nChoice: ");
                    string visitChoice = Console.ReadLine();

                    switch (visitChoice)
                    {
                        case "1":
                            visits = "Every Week";
                            break;
                        case "2":
                            visits = "Every 2 Weeks";
                            break;
                        case "3":
                            visits = "Every 3 Weeks";
                            break;
                        case "4":
                            visits = "Once a Month";
                            break;
                        default:
                            Console.WriteLine("\nInvalid choice.");
                            Pause();
                            continue;
                    }

                    // Ask household size
                    Console.Write("\nChoice: ");
                    string memberChoice = Console.ReadLine();

                    switch (memberChoice)
                    {
                        case "1":
                            members = "1-3";
                            break;
                        case "2":
                            members = "4-7";
                            break;
                        case "3":
                            members = "8-10";
                            break;
                        case "4":
                            members = "10+";
                            break;
                        default:
                            Console.WriteLine("\nInvalid choice.");
                            Pause();
                            continue;
                    }

                    Console.ResetColor();

                    // Create user folder
                    Directory.CreateDirectory(userFolder);

                    // Save profile information
                    File.WriteAllLines(Path.Combine(userFolder, "Profile.txt"), new string[]
                    {
                $"Username|{username}",
                $"Password|{password}",
                $"Gmail|{gmail}",
                $"Budget|{budget}",
                $"Savings|{savings}",
                $"Visits|{visits}",
                $"Members|{members}"
                    });

                    // Create inventory file
                    File.Create(Path.Combine(userFolder, "Inventory.txt")).Close();

                    // Create savings history file
                    File.Create(Path.Combine(userFolder, "SavingsHistory.txt")).Close();

                    Console.WriteLine("\nAccount Created Successfully!");
                    Pause();
                    Console.Clear();
                    return;
                }
            }
        }

        static void ChangePassword()
        {
            // Display password reset screen
            Header("CHANGE PASSWORD");
            Header2("CHANGE PASSWORD");

            // Keep asking until password is changed
            while (true)
            {
                // Get username
                Console.Write("Enter username: ");
                string username = Console.ReadLine();

                // Get profile path
                string profilePath = Path.Combine("Users", username, "Profile.txt");

                // Go back
                if (username.ToUpper() == "B")
                    return;

                // Check if account exists
                if (!File.Exists(profilePath))
                {
                    Console.WriteLine("\nAccount not found please check username.");
                    Pause();
                    Console.Clear();
                    continue;
                }

                // Get Gmail
                Console.Write("Enter Gmail: ");
                string gmail = Console.ReadLine();

                // Go back
                if (gmail.ToUpper() == "B")
                    return;

                // Validate Gmail
                if (!gmail.EndsWith("@gmail.com"))
                {
                    Console.WriteLine("\nInvalid Gmail address!");
                    Pause();
                    Console.Clear();
                    continue;
                }

                // Read profile
                string[] profile = File.ReadAllLines(profilePath);

                string savedGmail = "";

                // Find saved Gmail
                foreach (string line in profile)
                {
                    string[] data = line.Split('|');

                    if (data[0] == "Gmail")
                        savedGmail = data[1];
                }

                // Check Gmail
                if (gmail.ToLower() != savedGmail.ToLower())
                {
                    Console.WriteLine("\nGmail does not match account.");
                    Pause();
                    Console.Clear();
                    continue;
                }

                // Confirm Gmail
                Console.Write("\nConfirm Gmail account(Y/N): ");
                string confirmation = Console.ReadLine().ToLower();

                // Go back
                if (confirmation.ToUpper() == "B")
                    return;

                if (confirmation == "n")
                {
                    Console.WriteLine("\nVerification cancelled.");
                    Pause();
                    Console.Clear();
                    continue;
                }
                else if (confirmation == "y")
                {
                    // Generate OTP
                    Random rnd = new Random();
                    int numcode = rnd.Next(1000, 9999);

                    // Display OTP
                    Console.WriteLine($"\nAn OTP has been sent to {gmail}");
                    Console.ReadKey();
                    Console.WriteLine($"\nHello {username}, your OTP is {numcode}");

                    Pause();

                    Header("CHANGE PASSWORD");
                    Header2("CHANGE PASSWORD");

                    // Ask for OTP
                    Console.Write("Enter code: ");
                    string code = Console.ReadLine();

                    // Go back
                    if (code.ToUpper() == "B")
                        return;

                    // Check OTP
                    if (code != numcode.ToString())
                    {
                        Console.WriteLine("Incorrect verification code. Please try again.");
                        Pause();
                        Console.Clear();
                        continue;
                    }

                    // Get new password
                    Console.Write("Enter New Password: ");
                    string newpass = Console.ReadLine();

                    if (newpass.ToUpper() == "B")
                        return;

                    // Confirm new password
                    Console.Write("Confirm New Password: ");
                    string confirmnewpass = Console.ReadLine();

                    if (confirmnewpass.ToUpper() == "B")
                        return;

                    // Check passwords
                    if (newpass != confirmnewpass)
                    {
                        Console.WriteLine("\nPasswords do not match.");
                        Pause();
                        Console.Clear();
                        continue;
                    }

                    // Update password in profile
                    for (int i = 0; i < profile.Length; i++)
                    {
                        if (profile[i].StartsWith("Password|"))
                        {
                            profile[i] = $"Password|{newpass}";
                        }
                    }

                    // Save updated profile
                    File.WriteAllLines(profilePath, profile);
                }

                Console.WriteLine("\nPassword Updated Successfully!");
                Pause();
                Console.Clear();
                break;
            }
        }

        //==================================================
        // GROCERY PLANNER
        //==================================================

        static void GroceryPlanner()
        {
            // Get inventory file path
            string inventoryPath = Path.Combine(UserFolder, "Inventory.txt");

            // Store generated grocery items
            List<string> planner = new List<string>();

            // Clear old inventory
            File.WriteAllText(inventoryPath, "");

            // Calculate spending limit
            double spendingLimit = Budget - SavingsGoal;

            // Add items based on household size
            if (Members == "1-3")
            {
                planner.Add("Rice|50|5|Essential");
                planner.Add("Eggs|8|12|Essential");
                planner.Add("Bread|40|2|Essential");
                planner.Add("Water|25|6|Essential");
            }
            else if (Members == "4-7")
            {
                planner.Add("Rice|50|10|Essential");
                planner.Add("Eggs|8|30|Essential");
                planner.Add("Bread|40|4|Essential");
                planner.Add("Water|25|10|Essential");
            }
            else
            {
                planner.Add("Rice|50|15|Essential");
                planner.Add("Eggs|8|60|Essential");
                planner.Add("Bread|40|6|Essential");
                planner.Add("Water|25|15|Essential");
            }

            // Add extra items based on budget
            if (Budget >= 8000)
            {
                planner.Add("Chicken|220|5|Essential");
                planner.Add("Milk|95|5|Essential");
                planner.Add("Fish|180|4|Essential");
                planner.Add("Fruits|120|6|Optional");
            }
            else if (Budget >= 4000)
            {
                planner.Add("Chicken|220|3|Essential");
                planner.Add("Milk|95|2|Essential");
                planner.Add("Vegetables|100|5|Essential");
            }
            else
            {
                planner.Add("Vegetables|80|5|Essential");
                planner.Add("Fish|150|2|Essential");
            }

            // Save generated planner
            File.WriteAllLines(Path.Combine(UserFolder, "Inventory.txt"), planner);

            Console.WriteLine();
            Console.WriteLine("Planner generated!");

            // Update inventory totals
            CalculateInventory();

            Pause();
        }

        static void FinalizeGroceryPlan()
        {
            // Update inventory total
            CalculateInventory();

            // Check if budget is exceeded
            Checker();

            // Save savings record
            RecordSavings();

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("\nFinal Grocery Plan Saved!");

            Console.WriteLine("\n================================");
            Console.WriteLine(" FINAL GROCERY PLAN GENERATED");
            Console.WriteLine("================================");

            Console.ResetColor();

            // Display final results
            Console.WriteLine($"Total Cost: ${CurrentTotal}");
            Console.WriteLine($"Savings: ${CurrentSavings}");
            Console.WriteLine($"Remaining Budget: ${RemainingBudget}");

            Console.ResetColor();

            Pause();
        }

        //==================================================
        // INVENTORY
        //==================================================

        static void ViewInventory()
        {
            // Load inventory items
            List<InventoryItem> inventory = LoadInventory();

            // Store total cost
            double grandTotal = 0;

            // Check if inventory is empty
            if (inventory.Count == 0)
            {
                Console.WriteLine("Inventory Empty.");
            }
            else
            {
                // Display table header
                Console.WriteLine("----------------------------------------------");
                Console.WriteLine($"{"ITEM",-15}{"PRICE",-8}{"QTY",-10}{"TOTAL"}");
                Console.WriteLine("----------------------------------------------");

                // Display each inventory item
                foreach (InventoryItem item in inventory)
                {
                    string name = item.Name;
                    double price = item.Price;
                    int qty = item.Quantity;

                    // Calculate item total
                    double total = price * qty;

                    grandTotal += total;

                    Console.WriteLine($"{name,-15}${price + ".00",-10}{qty,-8}${total}.00");
                }

                // Display grand total
                Console.WriteLine("----------------------------------------------");
                Console.WriteLine($"{"",-33}Grand Total: ${grandTotal}");
            }
        }

        static void AddInventory()
        {
            // Keep asking until item is added
            while (true)
            {
                Console.Clear();

                // Load inventory
                List<InventoryItem> inventory = LoadInventory();

                // Get item name
                Console.Write("Item Name: ");
                string name = Console.ReadLine();

                // Go back
                if (name.ToUpper() == "B")
                    return;

                // Check if name is empty
                if (string.IsNullOrWhiteSpace(name))
                {
                    Error("Please enter an item name.");
                    continue;
                }

                // Get item price
                Console.Write("Price: $");
                string priceInput = Console.ReadLine().Trim();

                // Go back
                if (priceInput.Equals("B", StringComparison.OrdinalIgnoreCase))
                    return;

                // Validate price
                if (!double.TryParse(priceInput, out double price) || price <= 0)
                {
                    Error("Please enter a valid price.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(priceInput))
                {
                    Error("Please enter an item name.");
                    continue;
                }

                // Get quantity
                Console.Write("Quantity: ");
                string quantityInput = Console.ReadLine().Trim();

                // Go back
                if (quantityInput.Equals("B", StringComparison.OrdinalIgnoreCase))
                    return;

                // Validate quantity
                if (!int.TryParse(quantityInput, out int quantity) || quantity <= 0)
                {
                    Error("Please enter a valid quantity.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(quantityInput))
                {
                    Error("Please enter a quantity.");
                    continue;
                }

                // Check budget
                if (price > Budget)
                {
                    Error("Price exceeds your grocery budget.");
                    continue;
                }

                // Limit quantity
                if (quantity > 999)
                {
                    Error("Quantity is too large.");
                    continue;
                }

                // Check for overconsumption
                if (IsOverconsumed(name, quantity))
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.WriteLine("\n==================================");
                    Console.WriteLine(" POTENTIAL OVERCONSUMPTION");
                    Console.WriteLine("==================================");

                    Console.ResetColor();

                    Console.WriteLine($"Recommended quantity: {GetRecommendedQuantity(name)}");
                    Console.WriteLine("Please reduce the quantity.");

                    Pause();
                    continue;
                }

                // Get inventory file
                string inventoryPath = Path.Combine(UserFolder, "Inventory.txt");

                Console.WriteLine("\nItem Added!");

                // Set item type
                string type = IsEssentialItem(name)
                                ? "Essential"
                                : "Optional";

                // Save item
                File.AppendAllText(
                    inventoryPath,
                    $"{name}|{price}|{quantity}|{type}\n");

                // Update inventory total
                CalculateInventory();

                Pause();
                return;
            }
        }

        static void UpdateInventory()
        {
            // Keep asking until update succeeds
            while (true)
            {
                // Get inventory file
                string inventoryPath = Path.Combine(UserFolder, "Inventory.txt");

                // Load inventory
                List<string> items = File.ReadAllLines(inventoryPath).ToList();

                // Get item name
                Console.Write("Item Name: ");
                string itemName = Console.ReadLine();

                // Go back
                if (itemName.ToUpper() == "B")
                    return;

                // Check if name is empty
                if (string.IsNullOrWhiteSpace(itemName))
                {
                    Error("Please enter an item name.");
                    continue;
                }

                bool found = false;

                // Search for item
                for (int i = 0; i < items.Count; i++)
                {
                    string[] data = items[i].Split('|');

                    if (data[0].Equals(itemName, StringComparison.OrdinalIgnoreCase))
                    {
                        while (true)
                        {
                            // Get new quantity
                            Console.Write("New Quantity: ");
                            string input = Console.ReadLine().Trim();

                            // Validate quantity
                            if (!int.TryParse(input, out int quantity))
                            {
                                Error("Please enter a valid number.");
                                continue;
                            }

                            if (string.IsNullOrWhiteSpace(input))
                            {
                                Error("Please enter a quantity.");
                                continue;
                            }

                            if (quantity <= 0)
                            {
                                Error("Quantity must be greater than zero.");
                                continue;
                            }

                            // Go back
                            if (input.ToUpper() == "B")
                                return;

                            // Check overconsumption
                            if (IsOverconsumed(itemName, quantity))
                            {
                                Console.ForegroundColor = ConsoleColor.Red;

                                Console.WriteLine("\n==================================");
                                Console.WriteLine(" POTENTIAL OVERCONSUMPTION");
                                Console.WriteLine("==================================");

                                Console.ResetColor();

                                Console.WriteLine($"{itemName}\n\n");
                                Console.WriteLine($"Current: {data[2]}\n");
                                Console.WriteLine($"Recommended: {GetRecommendedQuantity(itemName)}\n");
                                Console.WriteLine("GROCAP recommends reducing this item\r\nto prevent food waste.\r\n");
                                Console.WriteLine("\nPlease enter a lower quantity.\n");

                                continue;
                            }

                            // Update quantity
                            data[2] = quantity.ToString();
                            items[i] = string.Join("|", data);

                            found = true;
                            break;
                        }

                        break;
                    }
                }

                // Check if item exists
                if (!found)
                {
                    Error("Item not found.");
                    continue;
                }

                // Save updated inventory
                File.WriteAllLines(inventoryPath, items);

                // Update totals
                CalculateInventory();

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nQuantity Updated!");
                Console.ResetColor();

                Pause();
                break;
            }
        }

        static void RemoveInventory()
        {
            Console.Clear();

            bool removed = false;

            // Get inventory file
            string inventoryPath = Path.Combine(UserFolder, "Inventory.txt");

            // Load inventory
            List<string> items = File.ReadAllLines(inventoryPath).ToList();

            // Get item name
            Console.Write("Item Name: ");
            string name = Console.ReadLine();

            // Go back
            if (name.ToUpper() == "B")
                return;

            int index = -1;

            // Find item
            for (int i = 0; i < items.Count; i++)
            {
                string[] data = items[i].Split('|');

                if (data[0].Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    index = i;
                    break;
                }
            }

            // Check if item exists
            if (index == -1)
            {
                Error("Item not found.");
                return;
            }

            // Confirm removal
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"Are you sure you want to remove {name} from your inventory?(Y/N): ");
            Console.ResetColor();

            string choice = Console.ReadLine().ToUpper();

            if (choice == "N")
            {
                Console.WriteLine("\nRemoval cancelled.");
                return;
            }
            else if (choice != "Y")
            {
                Error("\nInvalid choice. Please enter Y or N.");
                return;
            }
            else if (choice == "Y")
            {
                string[] item = items[index].Split('|');

                // Check if item is optional
                if (item[3] == "Optional")
                {
                    Console.WriteLine("\nItem removed from inventory.");
                    Pause();
                }
                // Warn if item is essential
                else if (item[3] == "Essential")
                {
                    Console.ForegroundColor = ConsoleColor.Red;

                    Console.WriteLine("\n=========================================");
                    Console.WriteLine("           ESSENTIAL PRODUCT!");
                    Console.WriteLine("=========================================\n");

                    Console.ResetColor();

                    Console.WriteLine($"{item[0]} is part of your recommended grocery planner.");
                    Console.WriteLine("Removing it may affect your grocery plan.");

                    Console.Write("\nRemove anyway? (Y/N): ");
                    string confirm = Console.ReadLine().ToUpper();

                    if (confirm == "Y")
                    {
                        Console.WriteLine("\nItem removed from inventory.");
                        Pause();
                    }
                    else if (confirm == "N")
                    {
                        Console.WriteLine("\nRemoval cancelled.");
                        Pause();
                        return;
                    }
                }

                // Remove item
                items.RemoveAt(index);
                removed = true;

                if (removed)
                {
                    // Save updated inventory
                    File.WriteAllLines(inventoryPath, items);

                    // Update totals
                    CalculateInventory();

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nItem removed successfully.");
                    Console.ResetColor();
                }
            }
        }



        static List<InventoryItem> LoadInventory()
        {
            // Create a list to store inventory items
            List<InventoryItem> inventory =
                new List<InventoryItem>();

            // Get inventory file path
            string inventoryPath =
                Path.Combine(UserFolder, "Inventory.txt");

            // Return empty list if file doesn't exist
            if (!File.Exists(inventoryPath))
                return inventory;

            // Read each line from the inventory file
            foreach (string line in File.ReadAllLines(inventoryPath))
            {
                // Skip empty lines
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // Split item data
                string[] data = line.Split('|');

                // Add item to the list
                inventory.Add(new InventoryItem
                {
                    Name = data[0],
                    Price = double.Parse(data[1]),
                    Quantity = int.Parse(data[2])
                });
            }

            // Return inventory list
            return inventory;
        }

        //==================================================
        // CHECKING 
        //==================================================

        static bool IsEssentialItem(string itemName)
        {
            // Check if the item is essential
            return EssentialItems.Any(item => item.Equals(itemName, StringComparison.OrdinalIgnoreCase));
        }

        static int GetRecommendedQuantity(string itemName)
        {
            // Format item name
            itemName = itemName.Trim().ToLower();

            // Return if item is not essential
            if (!IsEssentialItem(itemName))
                return -1;

            // Check household size
            switch (Members)
            {
                case "1-3":

                    // Recommended quantities for 1-3 members
                    switch (itemName)
                    {
                        case "rice": return 5;
                        case "eggs": return 30;
                        case "bread": return 2;
                        case "chicken": return 2;
                        case "fish": return 2;
                        case "milk": return 2;
                        case "water": return 12;
                        case "cooking oil": return 1;
                        case "salt": return 1;
                        case "sugar": return 1;
                        case "vegetables": return 8;
                    }

                    break;

                case "4-7":

                    // Recommended quantities for 4-7 members
                    switch (itemName)
                    {
                        case "rice": return 10;
                        case "eggs": return 60;
                        case "bread": return 4;
                        case "chicken": return 4;
                        case "fish": return 4;
                        case "milk": return 4;
                        case "water": return 24;
                        case "cooking oil": return 2;
                        case "salt": return 2;
                        case "sugar": return 2;
                        case "vegetables": return 15;
                    }

                    break;

                case "8-10":

                    // Recommended quantities for 8-10 members
                    switch (itemName)
                    {
                        case "rice": return 15;
                        case "eggs": return 90;
                        case "bread": return 6;
                        case "chicken": return 6;
                        case "fish": return 6;
                        case "milk": return 6;
                        case "water": return 36;
                        case "cooking oil": return 3;
                        case "salt": return 3;
                        case "sugar": return 3;
                        case "vegetables": return 20;
                    }

                    break;

                default:

                    // Recommended quantities for 10+ members
                    switch (itemName)
                    {
                        case "rice": return 20;
                        case "eggs": return 120;
                        case "bread": return 8;
                        case "chicken": return 8;
                        case "fish": return 8;
                        case "milk": return 8;
                        case "water": return 48;
                        case "cooking oil": return 4;
                        case "salt": return 4;
                        case "sugar": return 4;
                        case "vegetables": return 30;
                    }

                    break;
            }

            // Return if item is not found
            return -1;
        }

        static bool IsOverconsumed(string itemName, int quantity)
        {
            // Get recommended quantity
            int recommended = GetRecommendedQuantity(itemName);

            // Ignore non-essential items
            if (recommended == -1)
                return false;

            // Check if quantity is over the limit
            return quantity > recommended;
        }

        static void CheckOverConsumption()
        {
            // Load inventory
            List<InventoryItem> inventory = LoadInventory();

            // Check every item
            foreach (InventoryItem item in inventory)
            {
                if (IsOverconsumed(item.Name, item.Quantity))
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.WriteLine();
                    Console.WriteLine(item.Name);

                    Console.WriteLine($"Current: {item.Quantity}");

                    Console.WriteLine($"Recommended: {GetRecommendedQuantity(item.Name)}");

                    Console.ResetColor();
                }
            }
        }

        static void CheckMissingEssentialItems()
        {
            // Load inventory
            List<InventoryItem> inventory = LoadInventory();

            // Check every essential item
            foreach (string essential in EssentialItems)
            {
                bool exists = inventory.Any(
                    item => item.Name.Equals(essential, StringComparison.OrdinalIgnoreCase)
                );

                // Display missing essential items
                if (!exists)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.WriteLine($"\n\nMissing Essential Item: {essential}");

                    Console.ResetColor();
                }
            }
        }

        static bool CheckBudgetStatus()
        {
            // Update inventory totals
            CalculateInventory();

            // Calculate shopping limit
            double shoppingLimit = Budget - SavingsGoal;

            // Check if within shopping limit
            if (CurrentTotal <= shoppingLimit)
            {
                Console.ForegroundColor = ConsoleColor.Green;

                Console.WriteLine();
                Console.WriteLine("==================================");
                Console.WriteLine("      WITHIN SHOPPING LIMIT");
                Console.WriteLine("==================================");

                Console.ResetColor();

                Console.WriteLine($"Shopping Limit : ${shoppingLimit}");
                Console.WriteLine($"Current Total  : ${CurrentTotal}");
                Console.WriteLine($"Savings Kept   : ${CurrentSavings}");

                Console.WriteLine("\nGreat! Your savings goal is still intact.");

                return false;
            }

            // Check if savings are being used
            if (CurrentTotal <= Budget)
            {
                double savingsUsed = CurrentTotal - shoppingLimit;

                Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine();
                Console.WriteLine("==================================");
                Console.WriteLine("        SAVINGS AT RISK");
                Console.WriteLine("==================================");

                Console.ResetColor();

                Console.WriteLine($"Shopping Limit : ₱{shoppingLimit}");
                Console.WriteLine($"Current Total  : ₱{CurrentTotal}");
                Console.WriteLine($"Savings Used   : ₱{savingsUsed}");
                Console.WriteLine($"Savings Left   : ₱{CurrentSavings}");

                Console.WriteLine();
                Console.WriteLine("Your grocery total has exceeded the shopping limit.");
                Console.WriteLine("Part of your savings goal has been used.");

                Pause();
                return true;
            }

            // Check if total exceeds budget
            double excess = CurrentTotal - Budget;

            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine();
            Console.WriteLine("==================================");
            Console.WriteLine("       BUDGET EXCEEDED");
            Console.WriteLine("==================================");

            Console.ResetColor();

            Console.WriteLine($"Budget         : ₱{Budget}");
            Console.WriteLine($"Current Total  : ₱{CurrentTotal}");
            Console.WriteLine($"Over Budget    : ₱{excess}");

            Console.WriteLine();
            Console.WriteLine("Your grocery cart exceeds both your shopping limit and your total budget.");
            Console.WriteLine("Please remove some items before finalizing your grocery plan.");

            Pause();

            return true;
        }

        static void Checker()
        {
            // Run all grocery checks
            CheckOverConsumption();
            CheckMissingEssentialItems();
            CheckBudgetStatus();
        }

        //==================================================
        // SAVINGS
        //==================================================


        static void CalculateInventory()
        {
            // Load inventory items
            List<InventoryItem> inventory = LoadInventory();

            // Reset total cost
            CurrentTotal = 0;

            // Calculate total cost of all items
            foreach (InventoryItem item in inventory)
            {
                CurrentTotal += item.Price * item.Quantity;
            }

            // Calculate shopping limit
            double shoppingLimit = Budget - SavingsGoal;

            // Calculate remaining budget
            RemainingBudget = shoppingLimit - CurrentTotal;

            // Check if savings goal is still kept
            if (CurrentTotal <= shoppingLimit)
            {
                // Keep full savings
                CurrentSavings = SavingsGoal;
            }
            else
            {
                // Calculate savings used
                double savingsUsed = CurrentTotal - shoppingLimit;

                // Update current savings
                CurrentSavings = SavingsGoal - savingsUsed;

                // Prevent negative savings
                if (CurrentSavings < 0)
                    CurrentSavings = 0;
            }

            // Update current savings based on remaining budget
            CurrentSavings = Budget - CurrentTotal;

            // Prevent negative savings
            if (CurrentSavings < 0)
                CurrentSavings = 0;
        }

        static void RecordSavings()
        {
            // Get savings history file
            string historyPath =
                Path.Combine(UserFolder, "SavingsHistory.txt");

            // Save current savings with today's date
            File.AppendAllText(
                historyPath,
                $"{DateTime.Now:MM/dd/yyyy}|{CurrentSavings}\n");
        }

        //==================================================
        // FILE METHODS
        //==================================================

        static void LoadProfile()
        {
            // Get profile file path
            string profilePath =
                Path.Combine(UserFolder, "Profile.txt");

            // Read each line in the profile
            foreach (string line in File.ReadAllLines(profilePath))
            {
                // Split profile data
                string[] data = line.Split('|');

                // Load profile values
                switch (data[0])
                {
                    case "Budget":

                        Budget =
                            double.Parse(data[1]);

                        break;

                    case "Savings":

                        SavingsGoal =
                            double.Parse(data[1]);

                        break;

                    case "Visits":

                        Visits =
                            data[1];

                        break;

                    case "Members":

                        Members =
                            data[1];

                        break;

                    case "RecommendedSpending":

                        // Calculate recommended spending
                        RecommendedSpending =
                            Budget - SavingsGoal;

                        break;
                }
            }
        }

        static void SaveProfile(string gmail, string budget, string savings, string visits, string members)
        {
            // Get profile file path
            string profilePath =
                Path.Combine(UserFolder, "Profile.txt");

            // Read profile data
            string[] profile =
                File.ReadAllLines(profilePath);

            // Update profile information
            for (int i = 0; i < profile.Length; i++)
            {
                // Split profile data
                string[] data = profile[i].Split('|');

                switch (data[0])
                {
                    case "Gmail":

                        // Update Gmail
                        if (!string.IsNullOrWhiteSpace(gmail))
                            data[1] = gmail;

                        break;

                    case "Budget":

                        // Update budget
                        if (!string.IsNullOrWhiteSpace(budget))
                            data[1] = budget;

                        break;

                    case "Savings":

                        // Update savings goal
                        if (!string.IsNullOrWhiteSpace(savings))
                            data[1] = savings;

                        break;

                    case "Visits":

                        // Update shopping frequency
                        if (!string.IsNullOrWhiteSpace(visits))
                            data[1] = visits;

                        break;

                    case "Members":

                        // Update household size
                        if (!string.IsNullOrWhiteSpace(members))
                            data[1] = members;

                        break;
                }

                // Save updated line
                profile[i] = string.Join("|", data);
            }

            // Write updated profile to file
            File.WriteAllLines(profilePath, profile);

            // Reload updated profile
            LoadProfile();
        }

        //==================================================
        // UTILITIES
        //==================================================



        static void Header(string title)
        {
            Console.Clear();


            Console.ForegroundColor = ConsoleColor.Red;
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine(@"
              ██████╗ ██████╗  ██████╗  ██████╗ █████╗ ██████╗
             ██╔════╝ ██╔══██╗██╔═══██╗██╔════╝██╔══██╗██╔══██╗
             ██║  ███╗██████╔╝██║   ██║██║     ███████║██████╔╝
             ██║   ██║██╔══██╗██║   ██║██║     ██╔══██║██╔═══╝
             ╚██████╔╝██║  ██║╚██████╔╝╚██████╗██║  ██║██║
              ╚═════╝ ╚═╝  ╚═╝ ╚═════╝  ╚═════╝╚═╝  ╚═╝╚═╝
");

            Console.ResetColor();


        }

        static void Header2(string title)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("                    Grocery Consumption Analysis Planner");
            Console.WriteLine("                SDG 12: Responsible Consumption & Production");
            Console.WriteLine("                            (B = Back)");

            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine($"========================= {title} =========================");
            Console.WriteLine();
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey(true);
        }

        static void Error(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine($"\n{message}");

            Console.ResetColor();

            Pause();
        }


    }
}