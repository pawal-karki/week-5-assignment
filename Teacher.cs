using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week05_Workshop
{
    // TASK 3 - PART B: POLYMORPHISM - METHOD OVERRIDING
    // This is the BASE CLASS (parent class) for different types of teachers
    // It demonstrates method overriding - child classes can provide their own version of methods
    public class Teacher
    {
        // Property to store the teacher's name
        public string Name { get; set; }

        // VIRTUAL method - can be overridden by child classes
        // The 'virtual' keyword allows derived classes to provide their own implementation
        // This is METHOD OVERRIDING - the correct method is chosen at RUNTIME
        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

        // REGULAR method (not virtual) - CANNOT be overridden by child classes
        // This method will always behave the same way in all derived classes
        // The 'sealed' behavior is implicit when we don't use 'virtual'
        public void SalaryInfo()
        {
            Console.WriteLine("Standard Salary Info");
        }
    }
}