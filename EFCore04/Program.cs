using EFCore04.Context;
using EFCore04.Models;
using System.Globalization;

namespace EFCore04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //        using var context = new BankDbContext();
            //        context.Database.Migrate();

            //        bool running = true;

            //        while (running)
            //        {
            //            Console.Clear();
            //            Console.WriteLine("1) Add a new Customer");
            //            Console.WriteLine("2) Open a new Account for a Customer");
            //            Console.WriteLine("3) Update Account Status (Active / Closed)");
            //            Console.WriteLine("4) Remove an Account from a Customer");
            //            Console.WriteLine("5) List all Customers (with accounts)");
            //            Console.WriteLine("0) Exit");
            //            Console.WriteLine();

            //            int choice = ReadInt("Enter choice: ");

            //            Console.WriteLine();
            //            switch (choice)
            //            {
            //                case 1:
            //                    AddCustomer(context);
            //                    break;
            //                case 2:
            //                    OpenAccount(context);
            //                    break;
            //                case 3:
            //                    UpdateAccountStatus(context);
            //                    break;
            //                case 4:
            //                    RemoveAccountFromCustomer(context);
            //                    break;
            //                case 5:
            //                    ListCustomersWithAccounts(context);
            //                    break;
            //                case 0:
            //                    running = false;
            //                    Console.WriteLine("Closing connection and exiting...");
            //                    break;
            //                default:
            //                    Console.WriteLine("Invalid choice. Please select a valid option from the menu.");
            //                    break;
            //            }

            //            if (running)
            //            {
            //                Console.WriteLine();
            //                Console.Write("Press any key to return to the menu...");
            //                Console.ReadKey(intercept: true);
            //            }
            //        }
            //    }

            //    private static void AddCustomer(BankDbContext context)
            //    {
            //        Console.WriteLine("--- Add New Customer ---");

            //        string fullName = ReadNonEmptyString("Full Name        : ");
            //        string nationalId = ReadNationalId("National ID      : ");
            //        DateTime dob = ReadDate("Date of Birth    : (yyyy-MM-dd) ");
            //        string email = ReadEmail("Email            : ");
            //        string phone = ReadPhone("Phone            : ");
            //        string address = ReadNonEmptyString("Address          : ");

            //        Console.WriteLine("Customer Type:");
            //        Console.WriteLine("  1) Individual");
            //        Console.WriteLine("  2) Business");
            //        int typeChoice = ReadChoiceInRange("Choice: ", 1, 2);

            //        if (context.Customers.Any(c => c.NationalId == nationalId))
            //        {
            //            Console.WriteLine($"Error: A customer with National ID '{nationalId}' already exists.");
            //            return;
            //        }

            //        var customer = new Customer
            //        {
            //            FullName = fullName,
            //            NationalId = nationalId,
            //            DateOfBirth = dob,
            //            Email = email,
            //            PhoneNumber = phone,
            //            Address = address,
            //            CustomerType = typeChoice == 1 ? CustomerType.Individual : CustomerType.Business
            //        };

            //        context.Customers.Add(customer);
            //        context.SaveChanges();

            //        Console.ForegroundColor = ConsoleColor.Green;
            //        Console.WriteLine($"Customer created successfully. CustomerId = {customer.Id}");
            //        Console.ResetColor();
            //    }

            //    private static void OpenAccount(BankDbContext context)
            //    {
            //        Console.WriteLine("--- Open New Account ---");

            //        string accountNumber = ReadNonEmptyString("Account Number : ");

            //        Console.WriteLine("Account Type:");
            //        Console.WriteLine("  1) Savings");
            //        Console.WriteLine("  2) Current");
            //        Console.WriteLine("  3) Business");
            //        int accTypeChoice = ReadChoiceInRange("Choice: ", 1, 3);

            //        string branchCode = ReadNonEmptyString("Branch Code    : ").ToUpperInvariant();
            //        int customerId = ReadInt("Customer Id    : ");

            //        Console.WriteLine("Ownership Role:");
            //        Console.WriteLine("  1) Primary");
            //        Console.WriteLine("  2) CoHolder");
            //        int roleChoice = ReadChoiceInRange("Choice: ", 1, 2);

            //        Console.WriteLine($"Validating branch '{branchCode}' and customer #{customerId}...");

            //        var branch = context.Branches.FirstOrDefault(b => b.Code.ToUpper() == branchCode);
            //        if (branch == null)
            //        {
            //            Console.WriteLine($"Error: Branch with code '{branchCode}' was not found.");
            //            return;
            //        }

            //        var customer = context.Customers.FirstOrDefault(c => c.Id == customerId);
            //        if (customer == null)
            //        {
            //            Console.WriteLine($"Error: Customer with ID #{customerId} was not found.");
            //            return;
            //        }

            //        AccountType selectedAccountType = accTypeChoice switch
            //        {
            //            1 => AccountType.Savings,
            //            2 => AccountType.Current,
            //            _ => AccountType.Business
            //        };

            //        OwnershipRole ownershipRole = roleChoice == 1 ? OwnershipRole.Primary : OwnershipRole.CoHolder;

            //        var account = context.Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
            //        if (account == null)
            //        {
            //            account = new Account
            //            {
            //                AccountNumber = accountNumber,
            //                AccountType = selectedAccountType,
            //                CurrentBalance = 0.00m,
            //                OpeningDate = DateTime.Today,
            //                BranchId = branch.Id
            //            };
            //            context.Accounts.Add(account);
            //            context.SaveChanges();
            //        }

            //        bool alreadyLinked = context.CustomerAccounts
            //            .Any(ca => ca.CustomerId == customer.Id && ca.AccountId == account.Id);

            //        if (alreadyLinked)
            //        {
            //            Console.WriteLine($"Error: Customer #{customerId} is already linked to account '{accountNumber}'.");
            //            return;
            //        }

            //        var link = new CustomerAccount
            //        {
            //            CustomerId = customer.Id,
            //            AccountId = account.Id,
            //            OwnershipType = ownershipRole,
            //            AccountStatus = AccountStatus.Active,
            //            OwnershipStartDate = DateTime.Today
            //        };

            //        context.CustomerAccounts.Add(link);
            //        context.SaveChanges();

            //        Console.ForegroundColor = ConsoleColor.Green;
            //        Console.WriteLine($"Account '{accountNumber}' created and linked to customer {customerId} as {ownershipRole} owner.");
            //        Console.ResetColor();
            //    }

            //    private static void UpdateAccountStatus(BankDbContext context)
            //    {
            //        Console.WriteLine("--- Update Account Status ---");

            //        string accountNumber = ReadNonEmptyString("Account Number : ");
            //        int customerId = ReadInt("Customer Id    : ");

            //        var link = context.CustomerAccounts
            //            .Include(ca => ca.Account)
            //            .FirstOrDefault(ca => ca.CustomerId == customerId && ca.Account.AccountNumber == accountNumber);

            //        if (link == null)
            //        {
            //            Console.WriteLine($"Error: No ownership record found for Customer #{customerId} and Account '{accountNumber}'.");
            //            return;
            //        }

            //        Console.WriteLine("New Status:");
            //        Console.WriteLine("  1) Active");
            //        Console.WriteLine("  2) Closed");
            //        int statusChoice = ReadChoiceInRange("Choice: ", 1, 2);

            //        link.AccountStatus = statusChoice == 1 ? AccountStatus.Active : AccountStatus.Closed;
            //        context.SaveChanges();

            //        Console.ForegroundColor = ConsoleColor.Green;
            //        Console.WriteLine($"Status updated to {link.AccountStatus}.");
            //        Console.ResetColor();
            //    }

            //    private static void RemoveAccountFromCustomer(BankDbContext context)
            //    {
            //        Console.WriteLine("--- Remove Account From Customer ---");

            //        string accountNumber = ReadNonEmptyString("Account Number : ");
            //        int customerId = ReadInt("Customer Id    : ");

            //        var link = context.CustomerAccounts
            //            .Include(ca => ca.Account)
            //            .FirstOrDefault(ca => ca.CustomerId == customerId && ca.Account.AccountNumber == accountNumber);

            //        if (link == null)
            //        {
            //            Console.WriteLine($"Error: No ownership link found for Customer #{customerId} and Account '{accountNumber}'.");
            //            return;
            //        }

            //        var account = link.Account;
            //        context.CustomerAccounts.Remove(link);
            //        context.SaveChanges();

            //        Console.ForegroundColor = ConsoleColor.Green;
            //        Console.WriteLine("Ownership link deleted.");

            //        bool hasOtherOwners = context.CustomerAccounts.Any(ca => ca.AccountId == account.Id);
            //        if (!hasOtherOwners)
            //        {
            //            context.Accounts.Remove(account);
            //            context.SaveChanges();
            //            Console.WriteLine($"That was the last owner - account '{accountNumber}' was also removed.");
            //        }
            //        Console.ResetColor();
            //    }

            //    private static void ListCustomersWithAccounts(BankDbContext context)
            //    {
            //        Console.WriteLine("--- All Customers ---");

            //        var customers = context.Customers
            //            .Include(c => c.CustomerAccounts)
            //                .ThenInclude(ca => ca.Account)
            //                    .ThenInclude(a => a.Branch)
            //            .OrderBy(c => c.Id)
            //            .ToList();

            //        if (!customers.Any())
            //        {
            //            Console.WriteLine("No customers found.");
            //            return;
            //        }

            //        foreach (var customer in customers)
            //        {
            //            Console.WriteLine($"#{customer.Id} {customer.FullName} ({customer.CustomerType})");

            //            if (!customer.CustomerAccounts.Any())
            //            {
            //                Console.WriteLine("   (no accounts)");
            //            }
            //            else
            //            {
            //                foreach (var ca in customer.CustomerAccounts)
            //                {
            //                    string accCode = GetShortAccountCode(ca.Account.AccountNumber, ca.Account.AccountType);
            //                    Console.WriteLine(
            //                        $"   {accCode,-10} {ca.Account.AccountType,-10} Balance: {ca.Account.CurrentBalance,10:N2}   {ca.OwnershipType,-8} {ca.AccountStatus,-7} @ {ca.Account.Branch.Name}");
            //                }
            //            }
            //        }
            //    }

            //    private static string GetShortAccountCode(string accountNumber, AccountType type)
            //    {
            //        string suffix = type switch
            //        {
            //            AccountType.Savings => "SAV",
            //            AccountType.Current => "CUR",
            //            _ => "BUS"
            //        };
            //        return $"{accountNumber}-{suffix}";
            //    }

            //    private static int ReadInt(string prompt)
            //    {
            //        while (true)
            //        {
            //            Console.Write(prompt);
            //            string? input = Console.ReadLine();
            //            if (int.TryParse(input?.Trim(), out int value))
            //                return value;

            //            Console.WriteLine("Invalid input. Please enter a valid integer.");
            //        }
            //    }

            //    private static int ReadChoiceInRange(string prompt, int min, int max)
            //    {
            //        while (true)
            //        {
            //            int choice = ReadInt(prompt);
            //            if (choice >= min && choice <= max)
            //                return choice;

            //            Console.WriteLine($"Invalid choice. Please enter a number between {min} and {max}.");
            //        }
            //    }

            //    private static string ReadNonEmptyString(string prompt)
            //    {
            //        while (true)
            //        {
            //            Console.Write(prompt);
            //            string? input = Console.ReadLine()?.Trim();
            //            if (!string.IsNullOrWhiteSpace(input))
            //                return input;

            //            Console.WriteLine("Input cannot be empty. Please try again.");
            //        }
            //    }

            //    private static string ReadNationalId(string prompt)
            //    {
            //        while (true)
            //        {
            //            string id = ReadNonEmptyString(prompt);
            //            if (id.Length >= 8 && id.All(char.IsDigit))
            //                return id;

            //            Console.WriteLine("Invalid National ID. Please enter numeric digits only (at least 8 digits).");
            //        }
            //    }

            //    private static DateTime ReadDate(string prompt)
            //    {
            //        while (true)
            //        {
            //            Console.Write(prompt);
            //            string? input = Console.ReadLine()?.Trim();
            //            if (DateTime.TryParseExact(
            //                input,
            //                "yyyy-MM-dd",
            //                CultureInfo.InvariantCulture,
            //                DateTimeStyles.None,
            //                out DateTime date))
            //            {
            //                return date;
            //            }

            //            Console.WriteLine("Invalid date format. Please use yyyy-MM-dd (e.g., 2000-01-25).");
            //        }
            //    }

            //    private static string ReadEmail(string prompt)
            //    {
            //        while (true)
            //        {
            //            string email = ReadNonEmptyString(prompt);
            //            if (email.Contains('@') && email.Contains('.'))
            //                return email;

            //            Console.WriteLine("Invalid email format. Please enter a valid email address.");
            //        }
            //    }

            //    private static string ReadPhone(string prompt)
            //    {
            //        while (true)
            //        {
            //            string phone = ReadNonEmptyString(prompt);
            //            if (phone.Length >= 7 && phone.All(char.IsDigit))
            //                return phone;

            //            Console.WriteLine("Invalid phone number. Please enter digits only.");
            //        }
            //    }

        }
    }
}   
    

