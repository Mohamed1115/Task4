namespace task1;
using System;
using System.Collections.Generic;

class Program
{
    public class Account
    {
        public string Name { get; protected set; }
        public double Balance { get; protected set; }

        public Account(string name = "Unnamed Account", double balance = 0.0)
        {
            this.Name = name;
            this.Balance = balance;
        }

        public virtual bool Deposit(double amount)
        {
            if (amount < 0)
                return false;

            Balance += amount;
            return true;
        }

        public virtual bool Withdraw(double amount)
        {
            if (Balance - amount >= 0)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }

        public virtual double GetBalance()
        {
            return Balance;
        }

        public override string ToString()
        {
            return $"[Account: {Name}: {Balance}]";
        }
    }

    public class SavingsAccount : Account
    {
        public double InterestRate { get; protected set; }

        public SavingsAccount(string name = "Unnamed Savings", double balance = 0.0, double interestRate = 0.0)
            : base(name, balance)
        {
            InterestRate = interestRate;
        }

        public override bool Deposit(double amount)
        {
            if (amount < 0) return false;
            amount += amount * (InterestRate / 100);
            return base.Deposit(amount);
        }

        public override string ToString()
        {
            return $"[Savings Account: {Name}, Balance: {Balance}, Rate: {InterestRate}%]";
        }
    }

    public class CheckingAccount : Account
    {
        private const double Fee = 1.50;

        public CheckingAccount(string name = "Unnamed Checking", double balance = 0.0)
            : base(name, balance) { }

        public override bool Withdraw(double amount)
        {
            amount += Fee;
            return base.Withdraw(amount);
        }

        public override string ToString()
        {
            return $"[Checking Account: {Name}, Balance: {Balance}, Fee: {Fee}]";
        }
    }

    public class TrustAccount : SavingsAccount
    {
        private int withdrawCount = 0;
        private const int MaxWithdrawals = 3;
        private const double MaxWithdrawPercent = 0.2;

        public TrustAccount(string name = "Unnamed Trust", double balance = 0.0, double interestRate = 0.0)
            : base(name, balance, interestRate) { }

        public override bool Deposit(double amount)
        {
            if (amount >= 5000.0)
                amount += 50.0;
            return base.Deposit(amount);
        }

        public override bool Withdraw(double amount)
        {
            if (withdrawCount >= MaxWithdrawals || amount > Balance * MaxWithdrawPercent)
                return false;

            withdrawCount++;
            return base.Withdraw(amount);
        }

        public override string ToString()
        {
            return $"[Trust Account: {Name}, Balance: {Balance}, Rate: {InterestRate}%, Withdrawals: {withdrawCount}]";
        }
    }

    public static class AccountUtil
    {
        public static void Display<T>(List<T> accounts) where T : Account
        {
            Console.WriteLine("\n=== Accounts ==========================================");
            foreach (var acc in accounts)
                Console.WriteLine(acc);
        }

        public static void Deposit<T>(List<T> accounts, double amount) where T : Account
        {
            Console.WriteLine("\n=== Depositing to Accounts =================================");
            foreach (var acc in accounts)
            {
                if (acc.Deposit(amount))
                    Console.WriteLine($"Deposited {amount} to {acc}");
                else
                    Console.WriteLine($"Failed Deposit of {amount} to {acc}");
            }
        }

        public static void Withdraw<T>(List<T> accounts, double amount) where T : Account
        {
            Console.WriteLine("\n=== Withdrawing from Accounts ==============================");
            foreach (var acc in accounts)
            {
                if (acc.Withdraw(amount))
                    Console.WriteLine($"Withdrew {amount} from {acc}");
                else
                    Console.WriteLine($"Failed Withdrawal of {amount} from {acc}");
            }
        }
    }

    static void Main()
    {
        
        var accounts = new List<Account>();
        accounts.Add(new Account());
        accounts.Add(new Account("Larry"));
        accounts.Add(new Account("Moe", 2000));
        accounts.Add(new Account("Curly", 5000));

        AccountUtil.Display(accounts);
        AccountUtil.Deposit(accounts, 1000);
        AccountUtil.Withdraw(accounts, 2000);

        var savAccounts = new List<SavingsAccount>();
        savAccounts.Add(new SavingsAccount());
        savAccounts.Add(new SavingsAccount("Superman"));
        savAccounts.Add(new SavingsAccount("Batman", 2000));
        savAccounts.Add(new SavingsAccount("Wonderwoman", 5000, 5.0));

        AccountUtil.Display(savAccounts);
        AccountUtil.Deposit(savAccounts, 1000);
        AccountUtil.Withdraw(savAccounts, 2000);

        var checAccounts = new List<CheckingAccount>();
        checAccounts.Add(new CheckingAccount());
        checAccounts.Add(new CheckingAccount("Larry2"));
        checAccounts.Add(new CheckingAccount("Moe2", 2000));
        checAccounts.Add(new CheckingAccount("Curly2", 5000));

        AccountUtil.Display(checAccounts);
        AccountUtil.Deposit(checAccounts, 1000);
        AccountUtil.Withdraw(checAccounts, 2000);
        AccountUtil.Withdraw(checAccounts, 2000);

        var trustAccounts = new List<TrustAccount>();
        trustAccounts.Add(new TrustAccount());
        trustAccounts.Add(new TrustAccount("Superman2"));
        trustAccounts.Add(new TrustAccount("Batman2", 2000));
        trustAccounts.Add(new TrustAccount("Wonderwoman2", 5000, 5.0));

        AccountUtil.Display(trustAccounts);
        AccountUtil.Deposit(trustAccounts, 1000);
        AccountUtil.Deposit(trustAccounts, 6000);
        AccountUtil.Withdraw(trustAccounts, 2000);
        AccountUtil.Withdraw(trustAccounts, 3000);
        AccountUtil.Withdraw(trustAccounts, 500);

        Console.WriteLine();
    }
}
