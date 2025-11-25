using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week05_Workshop
{
    // TASK 3 - PART B: DERIVED CLASS that DOES NOT override the Teaching method
    // EnglishTeacher inherits from Teacher and uses the parent's Teaching() method as-is
    public class EnglishTeacher : Teacher
    {
        // Constructor to initialize teacher with a name
        public EnglishTeacher(string name)
        {
            Name = name;
        }

        // No override here - this class uses the base class's Teaching() method
        // When Teaching() is called on an EnglishTeacher object,
        // it will print "Teacher teaches in English" from the parent class
    }
}