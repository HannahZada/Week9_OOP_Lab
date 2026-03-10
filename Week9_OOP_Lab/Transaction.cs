using System;

public class Transaction
{
    public string accountNumber;
    public string transactionType;
    public double amount;
    public double newBalance;

    public Transaction(string accNum)
    {
        accountNumber = accNum;
    }

    public void deposit(BankAccount acc, double amt)
    {
        transactionType = "Deposit";
        amount = amt;
        acc.balance = acc.balance + amt;
        newBalance = acc.balance;
    }

    public void withdraw(BankAccount acc, double amt)
    {
        transactionType = "Withdraw";
        amount = amt;

        if (acc.balance >= amt)
        {
            acc.balance = acc.balance - amt;
        }
        else
        {
            Console.WriteLine("Insufficient Balance");
        }

        newBalance = acc.balance;
    }

    public void displayTransactionInfo()
    {
        Console.WriteLine("\n=== Transaction Information ===");
        Console.WriteLine("Account Number     : " + accountNumber);
        Console.WriteLine("Transaction Type   : " + transactionType);
        Console.WriteLine("Amount (RM)        : " + amount.ToString("F2"));
        Console.WriteLine("New Balance (RM)   : " + newBalance.ToString("F2"));
    }
}