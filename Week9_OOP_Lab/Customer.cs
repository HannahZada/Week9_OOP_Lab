using System;

public class Customer
{
    private string customerID;
    private string customerName;
    private string phoneNumber;

    public string CustomerID
    {
        get { return customerID; }
        set { customerID = value; }
    }

    public string CustomerName
    {
        get { return customerName; }
        set { customerName = value; }
    }

    public string PhoneNumber
    {
        get { return phoneNumber; }
        set { phoneNumber = value; }
    }

    public void displayCustomerInfo()
    {
        Console.WriteLine("Customer ID   : " + customerID);
        Console.WriteLine("Customer Name : " + customerName);
        Console.WriteLine("Phone Number  : " + phoneNumber);
    }
}