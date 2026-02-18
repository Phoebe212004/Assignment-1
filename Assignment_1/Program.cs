using System;

class BankAccount
{
    private string accountNumber;
    private string accountHolder;
    private double balance;

    // Constructor
    public BankAccount(string accountNumber, string accountHolder, double balance)
    {
        this.accountNumber = accountNumber;
        this.accountHolder = accountHolder;
        this.balance = balance;
    }

    public void Deposit(double amount)
    {
        balance += amount;
        Console.WriteLine("Deposit Successful!");
    }

    public void Withdraw(double amount)
    {
        if (amount <= balance)
        {
            balance -= amount;
            Console.WriteLine("Withdrawal Successful!");
        }
        else
        {
            Console.WriteLine("Insufficient Balance!");
        }
    }

    public void DisplayBalance()
    {
        Console.WriteLine("Current Balance: " + balance.ToString("F2"));
    }
}

class Program
{
    static void Main(string[] args)
    {
        BankAccount account = new BankAccount("123456", "Maria Santos", 5000);

        account.Deposit(1000);
        account.Withdraw(1500);
        account.DisplayBalance();
    }
}
