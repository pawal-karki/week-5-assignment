using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week05_Workshop
{
    // TASK 3 - PART B: DERIVED CLASS that OVERRIDES the Teaching method
    // NepaliTeacher inherits from Teacher but provides its own version of Teaching()
    public class NepaliTeacher : Teacher
    {
        // Constructor to initialize teacher with a name
        public NepaliTeacher(string name)
        {
            Name = name;
        }

        // Override the Teaching method from the parent class
        // The 'override' keyword indicates we're replacing the parent's implementation
        // This is chosen at RUNTIME based on the actual object type
        public override void Teaching()
        {
            Console.WriteLine("Teacher teaches in Nepali");
        }

        // Note: We CANNOT override SalaryInfo() because it's not marked as virtual in the parent class
    }
}

