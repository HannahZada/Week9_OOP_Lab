using System;

public class Program
{
    public static void Main(string[] args)
    {
        // Create Customer
        Customer cust = new Customer();
        cust.CustomerID = "C001";
        cust.CustomerName = "Farhana Binti Yakmin Zada";
        cust.PhoneNumber = "012-3456789";

        // Create Bank Account
        BankAccount acc = new BankAccount(
            "A1001",
            "Farhana Binti Yakmin Zada",
            "Savings",
            500
        );

        // Deposit Transaction
        Transaction t1 = new Transaction(acc.accountNumber);
        t1.deposit(acc, 200);

        // Withdraw Transaction
        Transaction t2 = new Transaction(acc.accountNumber);
        t2.withdraw(acc, 150);

        // Display Output
        cust.displayCustomerInfo();
        acc.displayAccountInfo();
        t1.displayTransactionInfo();
        t2.displayTransactionInfo();

        Console.ReadLine();
    }
}