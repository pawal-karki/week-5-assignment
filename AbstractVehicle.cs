using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week05_Workshop;

// TASK 4: ABSTRACTION
// This is an ABSTRACT CLASS - it cannot be instantiated directly
// You cannot create an object of AbstractVehicle, only of its child classes
// Abstract classes are used to define a template that child classes must follow
public abstract class AbstractVehicle
{
    // ABSTRACT METHODS - these have NO implementation (no body)
    // Child classes MUST implement these methods
    // Abstract methods define "what must be done" but not "how to do it"
    
    // Every vehicle must be able to start its engine, but each type does it differently
    public abstract void StartEngine();
    
    // Every vehicle must be able to stop its engine, but each type does it differently
    public abstract void StopEngine();

    // CONCRETE METHOD - this has an implementation (has a body)
    // Child classes inherit this method and can use it as-is
    // Concrete methods in abstract classes define shared behavior
    public void Display()
    {
        Console.WriteLine("This is a vehicle");
    }
}