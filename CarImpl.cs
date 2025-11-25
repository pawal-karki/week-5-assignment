using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week05_Workshop
{
    // TASK 4: ABSTRACTION - CONCRETE CLASS (Child of Abstract Class)
    // AbstractCar inherits from AbstractVehicle and MUST implement all abstract methods
    public class AbstractCar : AbstractVehicle
    {
        // MUST override StartEngine because it's abstract in the parent
        // Here we provide the specific implementation for how a car starts its engine
        public override void StartEngine()
        {
            Console.WriteLine("Car Engine Started");
        }

        // MUST override StopEngine because it's abstract in the parent
        // Here we provide the specific implementation for how a car stops its engine
        public override void StopEngine()
        {
            Console.WriteLine("Car Engine Stopped");
        }

        // Note: We inherit the Display() method from AbstractVehicle
        // We don't need to override it because it's a concrete method
    }
}
