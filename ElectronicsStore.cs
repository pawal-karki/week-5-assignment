using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week05_Workshop;

// TASK 5: COMPREHENSIVE OOP - STORE CLASS
// This class manages a collection of electronic devices
// It demonstrates working with abstract classes through polymorphism
public class ElectronicsStore
{
    // PRIVATE FIELD - List to store all electronic devices
    // This list can hold any type of ElectronicDevice (Laptop, Smartphone, etc.)
    // This is POLYMORPHISM - storing different types in one collection
    private List<ElectronicDevice> devices;

    // CONSTRUCTOR - Initialize the empty list of devices
    public ElectronicsStore()
    {
        devices = new List<ElectronicDevice>();
    }

    // METHOD to add a device to the store
    // Parameter: any ElectronicDevice (can be Laptop, Smartphone, etc.)
    public void AddDevice(ElectronicDevice device)
    {
        // Add the device to the list
        devices.Add(device);
        Console.WriteLine($"Added {device.Brand} to the store.");
    }

    // METHOD to remove a device from the store
    // Parameter: the specific device to remove
    public void RemoveDevice(ElectronicDevice device)
    {
        // Check if the device exists in the list
        if (devices.Contains(device))
        {
            // Remove the device from the list
            devices.Remove(device);
            Console.WriteLine($"Removed {device.Brand} from the store.");
        }
        else
        {
            Console.WriteLine("Device not found in the store.");
        }
    }

    // METHOD to display information about all devices in the store
    // This demonstrates POLYMORPHISM - calling methods on different object types
    public void ShowAllDeviceDetails()
    {
        Console.WriteLine("\nAll Devices in Store:");
        Console.WriteLine("---------------------");

        // Check if there are any devices
        if (devices.Count == 0)
        {
            Console.WriteLine("No devices in the store.\n");
            return;
        }

        // Loop through each device in the list
        foreach (var device in devices)
        {
            // Call ShowInfo() - the correct version is called based on the actual type
            // This is RUNTIME POLYMORPHISM
            device.ShowInfo();

            // DOWNCASTING - Check the actual type and call child-specific methods
            // We need to check the type because not all devices have the same methods
            
            if (device is Laptop)
            {
                // Cast to Laptop to access Laptop-specific methods
                Laptop laptop = (Laptop)device;
                laptop.TurnOnBattery();
            }
            else if (device is Smartphone)
            {
                // Cast to Smartphone to access Smartphone-specific methods
                Smartphone smartphone = (Smartphone)device;
                smartphone.EnableCamera();
            }

            Console.WriteLine(); // Blank line for readability
        }

        // Display total count
        Console.WriteLine($"Total devices in store: {devices.Count}\n");
    }
}

