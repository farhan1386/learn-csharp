using System;

namespace Intermediate._01_ClassesAndObjects
{
    public class AccessModifiers
    {
        public static void Run()
        {
            var myAccount = new SavingsAccount
            {
                AccountHolder = "Farhan Ahmed",
                BranchName = "Downtown Branch",
                BankCode = "HDFC-001"
            };

            myAccount.InitializeAccount(8899, "RT-IND-9876", "TIER-GOLD");
            myAccount.Deposit(5000);
            myAccount.ApplyInterest();
            myAccount.DisplayAccountSummary();

            Console.ReadLine();
        }
    }

    public class BankAccount
    {
        // Accessible everywhere
        public required string AccountHolder { get; set; }

        // Accessible within the same project
        internal string? BranchName { get; set; }

        // Accessible only inside this class
        private int AccountPin { get; set; }

        // Accessible inside this class and derived classes
        protected string? RoutingNumber { get; set; }

        // Accessible within the same project or derived classes in other projects
        protected internal string? BankCode { get; set; }

        // Accessible only inside this class and derived classes in the same project
        private protected string? InternalTier { get; set; }

        public void InitializeAccount(int pin, string routing, string tier)
        {
            AccountPin = pin;
            RoutingNumber = routing;
            InternalTier = tier;
        }

        public void DisplayAccountSummary()
        {
            Console.WriteLine($"Holder: {AccountHolder}");
            Console.WriteLine($"Branch: {BranchName} ({BankCode})");
            Console.WriteLine($"Account Tier: {InternalTier}");
            Console.WriteLine($"PIN Masked: ****{(AccountPin % 100):D2}");
        }
    }

    public class SavingsAccount : BankAccount
    {
        // Publicly readable, but only modifiable inside SavingsAccount
        public double Balance { get; private set; }

        public void Deposit(double amount)
        {
            Balance += amount;
        }

        public void ApplyInterest()
        {
            if (!string.IsNullOrEmpty(RoutingNumber))
            {
                double rate = InternalTier == "TIER-GOLD" ? 0.05 : 0.04;
                Balance += Balance * rate;

                Console.WriteLine($"[Success] {rate * 100}% interest applied via routing: {RoutingNumber} (Code: {BankCode})");
                Console.WriteLine($"Updated Balance: ₹{Balance:N2}");
            }
        }
    }
}