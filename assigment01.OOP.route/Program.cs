namespace assigment01.OOP.route;

class Program
{
    static void Main(string[] args)
    {
        #region q1

        //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
        // Because DeliveryAddress is defined as a struct (Value Type), copying it creates a completely independent copy of its data in memory (on the stack). Modifying the copy does not affect the original variable; the original keeps its old values.
        //  b) What happens when a Customer variable is copied into another variable and one variable modifies the object?
        // //Because Customer is defined as a class (Reference Type), copying the variable only copies the memory reference (pointer), not the actual object on the heap. Both variables point to the same object in memory, so modifying the object through one variable will affect the other variable as well.


        #endregion

        #region q2

//Consider the following class:
// a) Identify at least three problems with this design from an encapsulation perspective.
// b) How can private fields and public properties improve this design?


//1. no Data Validation (Invalid States): Since all fields are public, external code can assign illogical or invalid values directly (e.g., Weight = -5; or DeliveryFee = -100;), corrupting the object's state.
// 2. Tight Coupling / High Maintenance Cost: External classes depend directly on the internal field names and types. Changing a field's type or renaming it later will break every piece of code that accesses it.
// 3. Lack of Access Control: There is no way to restrict read or write permissions (for example, making DeliveryFee read-only from the outside so only internal class methods can calculate and update it).

//b)Data Protection & Validation: Making fields private hides the internal state, while public properties act as gatekeepers that validate values inside the set accessor before saving them (e.g., rejecting negative weights).
//  Controlled Access: Properties allow fine-grained access control using access modifiers like { get; private set; } or { get; init; }, preventing unauthorized external modifications.
//  Loose Coupling & Maintainability: You can change the internal implementation or add business logic (like automatic fee calculation or logging) inside get/set blocks later without breaking external code that uses the class.



        #endregion

        #region q3

        //Smart Delivery Management System
        // User Story: You are building a simple Smart Delivery Management System for a delivery company. The system manages shipment data, delivery addresses, prices, and shipment searching. Build it as a Console Application that reads data
        // from the user and prints shipment information.
        // What you need to build :
        // 1. Create a DeliveryAddress struct with:
        // • City of type string.
        // • Street of type string.
        // • BuildingNumber of type int.
        // • A constructor that initializes all fields.
        // • A GetFullAddress() method that returns the complete address as one string.
        // Create one DeliveryAddress value, copy it into a second variable, modify the copy, and print both values to prove that
        // the original did not change.
//
//         DeliveryAddress deliveryAddress = new DeliveryAddress("mansourah", "sweet", 3);
//
//         DeliveryAddress address2 = deliveryAddress;
//         address2 = new DeliveryAddress("cairo", "maadi", 99);
//
//         Console.WriteLine(deliveryAddress.GetFullAddress());
//         Console.WriteLine(address2.GetFullAddress());
//     
//
//     #endregion
//         
//         
//         
//         //6. In Main, build a Console Application that does the following:
//         // a) Create a DeliveryCenter object.
//         // b) Ask the user to enter data for three shipments.
//         // c) Create each Shipment and add it to the DeliveryCenter.
//         // d) Print the three shipments using the integer indexer.
//         // e) Ask the user to enter a tracking code.
//         // f) Search for the shipment using the string indexer.
//         // g) Print the shipment when found, or print "Shipment not found."
//         // h) Demonstrate the DeliveryAddress struct copy behavior.
// //============================================================
// // a) Create a DeliveryCenter object.
//    
//         DeliveryCenter delCenter = new DeliveryCenter();
//    
//         // b) Ask the user to enter data for three shipments.
// //  c) Create each Shipment and add it to the DeliveryCenter.
//         for (int i = 0; i < 3; i++)
//         {
//             Console.WriteLine($"enter data {i} data");
//             
//             Console.Write("enter tracking code:");
//             string code = Console.ReadLine();
//
//             Console.Write("enter description:");
//             string description = Console.ReadLine();
//
//             Console.Write("enter weight");
//            decimal.TryParse(Console.ReadLine(),out decimal weight);
//
//            Console.Write("fee:");
//            decimal.TryParse(Console.ReadLine(), out decimal fee);
//
//            
//            Console.Write("City: ");
//            string city = Console.ReadLine();
//
//            Console.Write("Street: ");
//            string street = Console.ReadLine();
//
//            Console.Write("Building Number: ");
//            int.TryParse(Console.ReadLine(), out int buildingNum);
//            DeliveryAddress address = new DeliveryAddress(city,street,buildingNum);
//            Shipment shipment = new Shipment(code, description, weight, fee, address);
//            if (delCenter.AddShipment(shipment))
//            {
//                Console.WriteLine("Shipment added successfully.\n");
//            }
//            else
//            {
//                Console.WriteLine("Delivery center is full.\n");
//            }
//         }
//         
//       
//         // d) Print the three shipments using the integer indexer.
//         for (int i = 0; i < 3; i++)
//         {
//             Shipment sh = delCenter[i];
//             if (sh != null)
//             {
//                 sh.PrintShipment();
//             }
//         }
//
//         
//         // e) Ask the user to enter a tracking code.
//         // f) Search for the shipment using the string indexer.
//         //// g) Print the shipment when found, or print "Shipment not found."
//         Console.Write("enter the trackig code");
//         string searchCode = Console.ReadLine();
//         Shipment foundShip = delCenter[searchCode];
//         if (foundShip != null)
//         {
//             Console.WriteLine($"Shipment found: {foundShip.TrackingCode1} - {foundShip.Description1}\n");
//         }
//         else
//         {
//             Console.WriteLine("Shipment not found.\n");
//         }
//    //     h) Demonstrate the DeliveryAddress struct copy behavior.
//    DeliveryAddress original = new DeliveryAddress("mansora","elbahr",3);
//    DeliveryAddress copyAddress = original;
//
//    copyAddress.City = "alex";
//    // Print both to prove the original did not change
//    Console.WriteLine($"Original Address: {original.GetFullAddress()}");
//    Console.WriteLine($"Copied Address: {copyAddress.GetFullAddress()}");
   

    }
}