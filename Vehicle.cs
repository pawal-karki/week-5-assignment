using System;

namespace Week05_Workshop
{
    // TASK 2: INHERITANCE
    // This is the BASE CLASS (parent class) that other vehicle types will inherit from
    // It contains common properties and methods that all vehicles share
    public class Vehicle
    {
        // Property to store the brand/manufacturer of the vehicle (e.g., Toyota, Honda)
        public string Brand { get; set; }
        
        // Property to store the maximum speed of the vehicle in km/h
        public int Speed { get; set; }

        // Method to start the vehicle
        // All vehicles can be started, so this is a common behavior
        public void Start()
        {
            Console.WriteLine("Vehicle started.");
        }

        // Method to stop the vehicle
        // All vehicles can be stopped, so this is a common behavior
        public void Stop()
        {
            Console.WriteLine("Vehicle stopped.");
        }

        // Virtual method - can be overridden by child classes to provide specific behavior
        // This displays basic information about the vehicle
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Brand: {Brand}, Speed: {Speed} km/h");
        }
    }
}