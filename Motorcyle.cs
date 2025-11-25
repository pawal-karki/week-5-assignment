using System;

namespace Week05_Workshop
{
    // TASK 2: INHERITANCE - DERIVED CLASS (Child Class)
    // Motorcycle inherits from Vehicle, so it gets all properties and methods from Vehicle
    // This demonstrates code reusability - we don't need to rewrite Start(), Stop(), etc.
    public class Motorcycle : Vehicle
    {
        // UNIQUE FIELD for Motorcycle class
        // This property is specific to motorcycles - indicates if it has a sidecar attachment
        public bool HasSidecar { get; set; }

        // Constructor to initialize Motorcycle with brand, speed, and sidecar status
        public Motorcycle(string brand, int speed, bool hasSidecar)
        {
            Brand = brand;
            Speed = speed;
            HasSidecar = hasSidecar;
        }

        // Override the DisplayInfo method from the parent class
        // This allows Motorcycle to show its own specific information
        public override void DisplayInfo()
        {
            // First, call the parent class's DisplayInfo to show brand and speed
            base.DisplayInfo();

            // Then, add the motorcycle-specific information (sidecar status)
            Console.WriteLine($"Has Sidecar: {HasSidecar}");
        }
    }
}