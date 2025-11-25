using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week05_Workshop;

// TASK 5: COMPREHENSIVE OOP - DERIVED CLASS
// Smartphone inherits from ElectronicDevice
// This demonstrates INHERITANCE and POLYMORPHISM
public class Smartphone : ElectronicDevice
{
    // CONSTRUCTOR - Calls the parent class constructor using 'base'
    // This ensures the brand and price are properly initialized
    public Smartphone(string brand, double price) : base(brand, price)
    {
        // The base() call passes brand and price to the parent constructor
    }

    // OVERRIDE the abstract method from parent class
    // This is POLYMORPHISM - same method name, different behavior than Laptop
    public override void ShowInfo()
    {
        Console.WriteLine("Type: Smartphone");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Price: RS.{Price}");
    }

    // EXTRA METHOD specific to Smartphone
    // This method is unique to smartphones - not all electronic devices have cameras
    public void EnableCamera()
    {
        Console.WriteLine($"{Brand} Smartphone: Camera enabled. Ready to capture photos!");
    }
}

