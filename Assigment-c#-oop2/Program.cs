using SmartDeliveryManagement;
using System.Diagnostics.Metrics;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assigment_c__oop2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 
            // a) What is the difference between a class and a struct?

            //Class:

            //-A reference type.
            //-Stored in the Heap.
            //-Supports inheritance.
            //- Can have constructors and methods.
            //-When assigned to another variable, both variables refer to the same object

            //Struct:
            //-A value type.
            //-Usually stored inline(depending on where it is declared).
            //-Does not support inheritance from other structs or classes.
            //-Suitable for small amounts of data.
            //- When assigned to another variable, it creates a copy of the value.



            // b) Why are classes more suitable than structs for large applications?


            //Classes are more suitable because:
            //1.They support inheritance and polymorphism.
            //2.They make code easier to organize and maintain.
            //3.They allow sharing objects between different parts of the application.
            //4.They are better for representing complex objects and relationships.
            #endregion

            #region Q2
            //a) Which class is the parent class?

            //Answer: Shipment

            //b) Which class is the child class?

            //Answer: ExpressShipment

            //c) What members are inherited by ExpressShipment?

            //Answer: TrackingCode property.

            //d) Why is inheritance better than duplicating the same code in multiple classes?

            //Answer: Because inheritance allows code reusability, reduces code duplication, and makes the code easier to maintain.
            #endregion

            #region PRACTICAL
            Console.Write("Enter Center Name: ");
            string centerName = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(centerName);

            // Read Standard Shipment

            Console.WriteLine("\n--- Standard Shipment ---");

            StandardShipment standard = new StandardShipment(
                ReadText("Tracking Code: "),
                ReadText("Description: "),
                ReadDecimal("Weight: "),
                ReadDecimal("Delivery Fee: "),
                ReadAddress()
            );

            // Read Express Shipment

            Console.WriteLine("\n--- Express Shipment ---");

            ExpressShipment express = new ExpressShipment(
                ReadText("Tracking Code: "),
                ReadText("Description: "),
                ReadDecimal("Weight: "),
                ReadDecimal("Delivery Fee: "),
                ReadAddress(),
                ReadDecimal("Extra Fee: ")
            );

            // Read International Shipment

            Console.WriteLine("\n--- International Shipment ---");

            InternationalShipment international = new InternationalShipment(
                ReadText("Tracking Code: "),
                ReadText("Description: "),
                ReadDecimal("Weight: "),
                ReadDecimal("Delivery Fee: "),
                ReadAddress(),
                ReadText("Destination Country: "),
                ReadDecimal("Customs Fee: ")
            );

            // Add Shipments

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // Print All Shipments

            Console.WriteLine("\n========== ALL SHIPMENTS ==========");
            center.PrintAllShipments();

            // Search using Tracking Code Indexer

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

            Shipment result = center[searchCode];

            if (result != null)
            {
                Console.WriteLine("\nShipment Found:");
                result.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            // Remove Shipment

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine();

            bool removed = center.RemoveShipment(removeCode);

            if (removed)
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment Not Found.");

            // Print Remaining Shipments

            Console.WriteLine("\n========== REMAINING SHIPMENTS ==========");
            center.PrintAllShipments();
        }

        // Helper Methods

        static string ReadText(string message)
        {
            Console.Write(message);
            return Console.ReadLine();
        }

        static decimal ReadDecimal(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value) && value >= 0)
                    return value;

                Console.WriteLine("Please enter a valid non-negative number.");
            }
        }

        static DeliveryAddress ReadAddress()
        {
            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Street: ");
            string street = Console.ReadLine();

            return new DeliveryAddress(city, street);
        }
    }
}

            #endregion
        