using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week05_Workshop
{
    // TASK 2: INHERITANCE - DERIVED CLASS (Child Class)
    // Car inherits from Vehicle, so it gets all properties and methods from Vehicle
    // The colon (:) means "inherits from"
    public class Car : Vehicle
    {
        // UNIQUE FIELD for Car class
        // This property is specific to cars - not all vehicles have seats count
        public int Seats { get; set; }

        // Constructor to initialize Car with brand, speed, and seats
        public Car(string brand, int speed, int seats)
        {
            Brand = brand;
            Speed = speed;
            Seats = seats;
        }

        // Override the DisplayInfo method from the parent class
        // This allows Car to show its own specific information in addition to basic vehicle info
        public override void DisplayInfo()
        {
            // First, call the parent class's DisplayInfo to show brand and speed
            base.DisplayInfo();
            
            // Then, add the car-specific information (number of seats)
            Console.WriteLine($"Seats: {Seats}");
        }
    }
}