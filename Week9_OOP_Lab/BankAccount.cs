using System;

public class BankAccount
{
    public string accountNumber;
    public string accountHolderName;
    public string accountType;
    public double balance;

    // Constructor
    public BankAccount(string accNum, string holderName, string type, double bal)
    {
        accountNumber = accNum;
        accountHolderName = holderName;
        accountType = type;
        balance = bal;
    }

    public void displayAccountInfo()
    {
        Console.WriteLine("\n=== Account Information ===");
        Console.WriteLine("Account Number      : " + accountNumber);
        Console.WriteLine("Account Holder Name : " + accountHolderName);
        Console.WriteLine("Account Type        : " + accountType);
        Console.WriteLine("Balance (RM)        : " + balance.ToString("F2"));
    }
}