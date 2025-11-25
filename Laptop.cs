using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week05_Workshop;

// TASK 5: COMPREHENSIVE OOP - DERIVED CLASS
// Laptop inherits from ElectronicDevice
// This demonstrates INHERITANCE and POLYMORPHISM
public class Laptop : ElectronicDevice
{
    // CONSTRUCTOR - Calls the parent class constructor using 'base'
    // This ensures the brand and price are properly initialized
    public Laptop(string brand, double price) : base(brand, price)
    {
        // The base() call passes brand and price to the parent constructor
    }

    // OVERRIDE the abstract method from parent class
    // This is POLYMORPHISM - same method name, different behavior
    public override void ShowInfo()
    {
        Console.WriteLine("Type: Laptop");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Price: RS.{Price}");
    }

    // EXTRA METHOD specific to Laptop
    // This method is unique to laptops - not all electronic devices have batteries
    public void TurnOnBattery()
    {
        Console.WriteLine($"{Brand} Laptop: Battery mode activated. Running on battery power.");
    }
}

