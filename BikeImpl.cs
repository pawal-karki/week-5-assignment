using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week05_Workshop
{
    // TASK 4: ABSTRACTION - CONCRETE CLASS (Child of Abstract Class)
    // AbstractBike inherits from AbstractVehicle and MUST implement all abstract methods
    // This shows how different child classes can have different implementations of the same abstract methods
    public class AbstractBike : AbstractVehicle
    {
        // MUST override StartEngine because it's abstract in the parent
        // Here we provide the specific implementation for how a bike starts its engine
        public override void StartEngine()
        {
            Console.WriteLine("Bike Engine Started");
        }

        // MUST override StopEngine because it's abstract in the parent
        // Here we provide the specific implementation for how a bike stops its engine
        public override void StopEngine()
        {
            Console.WriteLine("Bike Engine Stopped");
        }

        // Note: We inherit the Display() method from AbstractVehicle
        // We don't need to override it because it's a concrete method
    }
}