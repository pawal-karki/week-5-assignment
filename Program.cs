using System;

namespace Week05_Workshop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Task 1: Encapsulation Banking System
            // Create an object of BankAccount
            // Passing account number and an initial balance
            BankAccount myAccount = new BankAccount("AC1022224423456", 1000.00);

            // Display the account number
            Console.WriteLine($"Account Created. Number: {myAccount.AccountNumber}");
            Console.WriteLine($"Initial Balance: RS.{myAccount.Balance}");

            // Perform Deposit
            myAccount.Deposit(500.00);
            Console.WriteLine($"Balance after deposit: RS.{myAccount.Balance}");

            // Perform Withdraw
            myAccount.Withdraw(200.00);
            Console.WriteLine($"Balance after withdrawal: RS.{myAccount.Balance}");

            // Test Invalid Withdraw (Overdraft)
            Console.WriteLine("Attempting to withdraw RS.2000 (more than balance)...");
            myAccount.Withdraw(2000.00);

            // Print final remaining balance
            Console.WriteLine($"Final Remaining Balance: RS.{myAccount.Balance}");

            //Task 2 : Inheritance Vehicle System
            //Create objects of both derived classes
            Car myCar = new Car("Toyota", 180, 5);
            Motorcycle myBike = new Motorcycle("Harley-Davidson", 200, true);

            //Call methods of base class (demonstrating reusability)
            myCar.Start();       // Inherited method
            myCar.DisplayInfo(); // Overridden method
            myCar.Stop();        // Inherited method

            //Call methods of base class (demonstrating reusability)
            myBike.Start();      // Inherited method
            myBike.DisplayInfo(); // Overridden method
            myBike.Stop();       // Inherited method

            //Task 3 : Polymorphism Printer System
            // Create object of Printer class
            Printer myPrinter = new Printer();

            // Call the Print method with a string
            Console.WriteLine("\ncalling Print(string):");
            myPrinter.Print("Hello World");

            // Call the Print method with an integer
            Console.WriteLine("\ncalling Print(int):");
            myPrinter.Print(42);

            // Call the Print method with a string and an integer count
            Console.WriteLine("\ncalling Print(string, int):");
            myPrinter.Print("Welcome!", 3);

            // 3. Create object of derived classes and call all methods
            // --- NepaliTeacher ---
            Console.WriteLine("\nCreating NepaliTeacher:");
            NepaliTeacher nTeacher = new NepaliTeacher("Ram Sharma");
            Console.WriteLine($"Name: {nTeacher.Name}");
            nTeacher.Teaching();    // Calls the Overridden method
            nTeacher.SalaryInfo();  // Calls the Base method (cannot override)

            // --- EnglishTeacher ---
            Console.WriteLine("\nCreating EnglishTeacher:");
            EnglishTeacher eTeacher = new EnglishTeacher("John Smith");
            Console.WriteLine($"Name: {eTeacher.Name}");
            eTeacher.Teaching();    // Calls the Base method (Not overridden)
            eTeacher.SalaryInfo();  // Calls the Base method

            //Task 4 : Abstract Vehicle System
            // 3. Create objects of both Car and Bike
            // --- Car Object ---
            Console.WriteLine("\nTesting Car:");
            AbstractCar myAbstractCar = new AbstractCar();
            myAbstractCar.Display();        // Calls concrete method from abstract base
            myAbstractCar.StartEngine();    // Calls implemented abstract method
            myAbstractCar.StopEngine();     // Calls implemented abstract method

            // --- Bike Object ---
            Console.WriteLine("\nTesting Bike:");
            AbstractBike myAbstractBike = new AbstractBike();
            myAbstractBike.Display();       // Calls concrete method from abstract base
            myAbstractBike.StartEngine();   // Calls implemented abstract method
            myAbstractBike.StopEngine();    // Calls implemented abstract method

            //Task 5 : Electronics Store System
            // Create Store object
            ElectronicsStore myStore = new ElectronicsStore();

            // Create Laptop and Smartphone objects
            Laptop laptop1 = new Laptop("Dell", 85000.00);
            Smartphone phone1 = new Smartphone("Samsung", 55000.00);
            Laptop laptop2 = new Laptop("HP", 75000.00);

            Console.WriteLine("\n--- Adding Devices ---");
            // Add them to the store
            myStore.AddDevice(laptop1);
            myStore.AddDevice(phone1);
            myStore.AddDevice(laptop2);

            // Call ShowAllDeviceDetails to display info and child-specific behavior
            myStore.ShowAllDeviceDetails();
        }
    }
}