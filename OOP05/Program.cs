namespace OOP05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region theoretical qiestions

            /**Q1:
             * A.It copies only the reference (memory address), so both variables point to the same object in heap memory
             * B.No, it does not create a new object. It creates another pointer/reference pointing to the same existing memory location.
             * C.Copying a reference duplicates the pointer to the same object. Copying an object creates a new instance with duplicate values in memory.
             * Q2:
             * A.A copy that duplicates value-type fields directly but copies references for reference-type fields
             * B.A copy that duplicates value-type fields and creates entirely new instances for reference-type members (no shared inner objects).
             * C.Both the original and copied objects share the same inner reference-type objects.
             * D.Independent new copies of the reference-type objects are instantiated for the new object.
             * E.When modifying object components (like updating a DeliveryAddress) in a copy without accidentally modifying the original object's address.
             * Q3:
             * A.A static field belongs to the class itself and is shared across all instances, whereas an instance field belongs to a specific object.
             * B.A static method belongs to the class and can be invoked without creating an instance. No, it cannot directly access instance members.
             * C.A special constructor used to initialize static data. It is executed automatically once before the first instance is created or any static member is accessed.
             * D.A class containing only static members. No, you cannot instantiate objects from it using
             * Q4:
             * A.A method that allows adding new methods to existing types without modifying the original source code or inheriting from them.
             * B.The this keyword.
             * C.Inside a static, non-generic class.
             * D.No, it can only access public and internal members.
             * Q5:
             * A.A class whose definition can be split across multiple .cs files.
             * B.To organize large codebases by responsibility, or separate auto-generated code from user-written code.
             * C.A method declared in one partial class file and optionally implemented in another partial class file.
             * D.The C# compiler removes the method signature and all calls to it at compile time with zero overhead.
             * 
            **/

            #endregion
            DeliveryUtilities.PrintSystemTitle();

            Console.WriteLine("Creating Shipments...\n");

            StandardShipment s1 = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Street 1", 12345));
            ExpressShipment e1 = new ExpressShipment("SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Cairo", "Street 2", 54321), 30);
            InternationalShipment i1 = new InternationalShipment("SH003", "Television", 8, 100, new DeliveryAddress("Cairo", "Street 3", 99999), "Germany", 80);

            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");
            DeliveryUtilities.PrintSeparator();

            
            Console.WriteLine("Object Copying");
            Shipment assignedShipment = s1;
            Console.WriteLine($"Original Shipment: {s1.Trackingcode}");
            Console.WriteLine($"Assigned Shipment: {assignedShipment.Trackingcode}");
            Console.WriteLine($"Same Object: {ReferenceEquals(s1, assignedShipment)}");
            DeliveryUtilities.PrintSeparator();

           
            Console.WriteLine("Shallow Copy");
            Shipment shallowCopied = s1.ShallowCopy();
            Console.WriteLine($"Original Shipment Address: {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address  : {shallowCopied.Destination.City}");

            Console.WriteLine("Changing copied shipment address...");
            shallowCopied.Destination.City = "Giza";

            Console.WriteLine($"Original Shipment Address: {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address  : {shallowCopied.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(s1.Destination, shallowCopied.Destination)}");
            DeliveryUtilities.PrintSeparator();

            
            Console.WriteLine("Deep Copy");
            s1.Destination.City = "Cairo";
            Shipment deepCopied = s1.DeepCopy();
            Console.WriteLine($"Original Shipment Address: {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address  : {deepCopied.Destination.City}");

            Console.WriteLine("Changing copied shipment address...");
            deepCopied.Destination.City = "Giza";

            Console.WriteLine($"Original Shipment Address: {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address  : {deepCopied.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(s1.Destination, deepCopied.Destination)}");
            DeliveryUtilities.PrintSeparator();


            Console.WriteLine("Extension Methods");
            i1.UpdateTrackingStatus("Delivered");

            Console.WriteLine(s1.GetSummary());
            Console.WriteLine(e1.GetSummary());
            Console.WriteLine(i1.GetSummary());

            Console.WriteLine($"SH001 Is Delivered: {s1.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered: {i1.IsDelivered()}");
            DeliveryUtilities.PrintSeparator();

           
            Console.WriteLine("Static Utilities");
            Console.WriteLine("Delivery Center");
            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");
            DeliveryUtilities.PrintSeparator();

            
            Console.WriteLine("Partial Method");
            s1.UpdateTrackingStatus("Out For Delivery");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Assignment Completed");

        }
    }
}
