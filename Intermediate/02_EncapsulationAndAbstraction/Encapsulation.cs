using System;

namespace Intermediate._02_EncapsulationAndAbstraction
{
    public class Encapsulation
    {
        public static void Run()
        {
            var account = new SecureBankAccount();

            account.Deposit(1000m);
            Console.WriteLine($"Current Balance: ?{account.Balance}");

            Console.WriteLine("\n[Attempting invalid actions...]");
            account.Deposit(-500m);
            account.Withdraw(2000m);

            Console.ReadLine();
        }
    }

    public class SecureBankAccount
    {
        private decimal _balance;

        public decimal Balance => _balance;

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Error: Deposit amount must be positive.");
                return;
            }

            _balance += amount;
            Console.WriteLine($"Successfully deposited: ?{amount}");
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Error: Withdrawal amount must be positive.");
                return;
            }

            if (amount > _balance)
            {
                Console.WriteLine("Error: Insufficient balance for this withdrawal.");
                return;
            }

            _balance -= amount;
            Console.WriteLine($"Successfully withdrew: ?{amount}");
        }
    }
}