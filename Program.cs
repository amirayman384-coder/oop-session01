using System;

// ===================== Part 01 : Theoretical =====================

// Question 1
// a) What happens when a DeliveryAddress variable is copied into another
//    variable and the copy is modified?
// Answer: DeliveryAddress is a struct (value type), so the copy is independent.
//         Changing the copy does not change the original.

// b) What happens when a Customer variable is copied into another variable
//    and one variable modifies the object?
// Answer: Customer is a class (reference type), so both variables point to the
//         same object. A change through one variable shows in the other.

// Question 2
// a) Identify at least three problems with this design from an encapsulation
//    perspective.
// Answer: 1) All fields are public, so anyone can change them directly.
//         2) No validation (Weight or DeliveryFee can be negative, Description can be null).
//         3) No read-only protection for values that should not change.

// b) How can private fields and public properties improve this design?
// Answer: Private fields hide the data. Public properties control access and
//         allow validation in the setter, read-only or private set, and
//         calculated values. The inside can change without breaking other code.


// ===================== Part 02 : Practical =====================
// (DeliveryAddress, Shipment and DeliveryCenter are in their own files)

// 6. In Main, build a Console Application that does the following:
//    a) Create a DeliveryCenter.
//    b) Read data for three shipments from the user.
//    c) Create each Shipment and add it to the DeliveryCenter.
//    d) Print the three shipments using the integer indexer.
//    e) Ask the user to enter a tracking code.
//    f) Search for the shipment using the string indexer.
//    g) Print the shipment if found; otherwise print: Shipment not found.
//    h) Demonstrate the DeliveryAddress struct copy behavior.

class Program
{
    static void Main()
    {
        // a) Create a DeliveryCenter
        DeliveryCenter center = new DeliveryCenter();

        // b + c) Read 3 shipments and add them
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"Enter Shipment {i} Data");

            Console.Write("Tracking Code: ");
            string code = Console.ReadLine() ?? "";
            Console.Write("Description: ");
            string desc = Console.ReadLine() ?? "";
            Console.Write("Weight: ");
            double weight = double.Parse(Console.ReadLine()!);
            Console.Write("Delivery Fee: ");
            decimal fee = decimal.Parse(Console.ReadLine()!);
            Console.Write("City: ");
            string city = Console.ReadLine() ?? "";
            Console.Write("Street: ");
            string street = Console.ReadLine() ?? "";
            Console.Write("Building Number: ");
            int building = int.Parse(Console.ReadLine()!);

            Shipment s = new Shipment(code, desc, weight, fee,
                                      new DeliveryAddress(city, street, building));

            if (center.AddShipment(s))
                Console.WriteLine("\nShipment added successfully.\n");
            else
                Console.WriteLine("\nDelivery center is full.\n");
        }

        // d) Print the three shipments using the integer indexer
        Console.WriteLine("--- All Shipments ---");
        for (int i = 0; i < 3; i++)
        {
            center[i].PrintShipment();
            Console.WriteLine();
        }

        // e + f + g) Search by tracking code using the string indexer
        Console.Write("Enter a tracking code to search: ");
        string searchCode = Console.ReadLine() ?? "";
        Shipment found = center[searchCode];

        if (found.TrackingCode != null)
            Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
        else
            Console.WriteLine("Shipment not found");

        // h) Struct copy behavior
        Console.WriteLine("\n--- Struct Copy Test ---");
        DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
        DeliveryAddress copy = original;
        copy.Street = "Makram Ebeid Street";
        copy.BuildingNumber = 20;

        Console.WriteLine($"Original Address: {original.GetFullAddress()}");
        Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");
    }
}
