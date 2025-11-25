using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week05_Workshop;

// TASK 3 - PART A: POLYMORPHISM - METHOD OVERLOADING
// This class demonstrates METHOD OVERLOADING - having multiple methods with the same name
// but different parameters (different number or type of parameters)
// The correct method is chosen at COMPILE TIME based on the arguments passed
public class Printer 
{
    // First version of Print: takes a string message
    // This is called when you pass just a string
    public void Print(string message)
    {
        Console.WriteLine($"Printing message: {message}");
    }

    // Second version of Print: takes an integer number
    // This is called when you pass just an integer
    // SAME METHOD NAME, but different parameter type
    public void Print(int number)
    {
        Console.WriteLine($"Printing number: {number}");
    }

    // Third version of Print: takes a string message and an integer count
    // This is called when you pass both a string and an integer
    // SAME METHOD NAME, but different number and types of parameters
    public void Print(string message, int count)
    {
        // Print the message multiple times based on the count
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"{message}");
        }
    }
}