using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week05_Workshop;

// TASK 5: COMPREHENSIVE OOP SCENARIO - ABSTRACT BASE CLASS
// This abstract class demonstrates ALL OOP principles:
// - ENCAPSULATION: Private fields with public properties
// - ABSTRACTION: Abstract method that child classes must implement
// - INHERITANCE: This will be inherited by Laptop and Smartphone
// - POLYMORPHISM: ShowInfo() will behave differently in each child class
public abstract class ElectronicDevice
{
    // PRIVATE FIELDS - Encapsulation: hiding data from direct access
    // These can only be accessed through properties
    private string brand;
    private double price;

    // CONSTRUCTOR - Used to initialize the device with brand and price
    // This is called when creating a new electronic device
    public ElectronicDevice(string brand, double price)
    {
        this.brand = brand;
        this.price = price;
    }

    // PUBLIC PROPERTY for Brand - Encapsulation with controlled access
    // Provides read and write access to the private brand field
    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    // PUBLIC PROPERTY for Price - Encapsulation with validation
    // Provides read and write access to the private price field
    public double Price
    {
        get { return price; }
        set 
        { 
            // Only allow positive prices
            if (value >= 0)
                price = value; 
        }
    }

    // ABSTRACT METHOD - Abstraction: child classes must provide their own implementation
    // This defines "what" must be done (show info) but not "how" to do it
    // Each device type will display information in its own way
    public abstract void ShowInfo();
}

