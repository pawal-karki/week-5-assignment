using System;

namespace Week05_Workshop
{
    // TASK 1: ENCAPSULATION
// This class demonstrates encapsulation by hiding internal data (private fields)
// and providing controlled access through properties and methods
public class BankAccount
{
    // Private fields - these are hidden from outside access (encapsulation)
    // Only this class can directly access these fields
    private string accountNumber;
    private double balance;

    // Constructor - used to create a new bank account with initial values
    // Parameters: account number and starting balance
    public BankAccount(string accNum, double initialBalance)
    {
        // Set the account number directly (can only be set here)
        accountNumber = accNum;
       
        // Validate the initial balance - must be positive
        if (initialBalance > 0)
        {
            balance = initialBalance;
        }
        else
        {
            // If someone tries to start with zero or negative, default to 0
            balance = 0;
        }
    }

    // Public property for AccountNumber - only allows reading (get), not writing (set)
    // This ensures the account number cannot be changed after creation
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // Public property for Balance with a private setter
    // Anyone can read the balance, but only this class can change it
    public double Balance
    {
        get { return balance; }
        
        // Private set - only methods within this class can change the balance
        private set
        {
            // Additional validation: balance must be positive
            if (value > 0)
            {
                balance = value;
            }
        }
    }

    // Method to add money to the account
    // This is the controlled way to increase the balance
    public void Deposit(double amount)
    {
        // Validation: deposit amount must be positive
        if (amount <= 0)
        {
            Console.WriteLine("Error: Deposit amount must be positive.");
            return;
        }

        // Add the amount to the balance
        balance += amount;
        Console.WriteLine($"Successfully deposited RS{amount}");
    }

    // Method to remove money from the account
    // This is the controlled way to decrease the balance
    public void Withdraw(double amount)
    {
        // Validation 1: withdrawal amount must be positive
        if (amount <= 0)
        {
            Console.WriteLine("Error: Withdrawal amount must be positive.");
            return;
        }

        // Validation 2: cannot withdraw more than current balance
        if (amount > balance)
        {
            Console.WriteLine("Error: Insufficient funds.");
            return;
        }

        // Subtract the amount from the balance
        balance -= amount;
        Console.WriteLine($"Successfully withdrawn RS{amount}");
    }
}
}