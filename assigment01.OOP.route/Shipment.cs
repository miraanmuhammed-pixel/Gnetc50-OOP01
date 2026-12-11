namespace assigment01.OOP.route;

public class Shipment
{
    //2. Create a Shipment class with:
    // • TrackingCode.
    // • Description.
    // • Weight.
    // • DeliveryFee.
    // • Destination of type DeliveryAddress.
    // Apply proper encapsulation using private fields and public properties with the following rules:
    // • TrackingCode cannot be null, empty, or whitespace.
    // • Description cannot be null, empty, or whitespace.
    // • Weight must be greater than 0.
    // • DeliveryFee must be greater than 0.
    // • If an invalid value is assigned, keep the previous valid value.
//Add the following properties:
// • TrackingCode: read-only from outside the class.
// • Description: read/write property with validation.
// • Weight: read/write property with validation.
// • DeliveryFee: public getter and private setter.


    // private string? TrackingCode;
    // private string? Description;
    // private decimal Weight;
    // private decimal DeliveryFee;
    // public DeliveryAddress _distination = new DeliveryAddress();
    // public Shipment(string trackingCode)
    // {
    //     TrackingCode1 = trackingCode;
    //     Description = "Unknown";
    //     Weight = 1;
    //     DeliveryFee = 50;
    //     distination = default;
    // }

//• The second constructor receives trackingCode, description, weight, deliveryFee, and destination.
// • Each constructor must initialize the object with valid data
    // public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
    //     DeliveryAddress destination)
    // {
    //     TrackingCode1 = trackingCode;
    //     Description1 = description;
    //     Weight1 = weight;
    //     DeliveryFee1 = deliveryFee;
    //     distination = destination;
    //
    //
    //
    //
    // }
    //
    // public string TrackingCode1
    // {
    //     private set
    //     {
    //         if (!string.IsNullOrWhiteSpace(value))
    //         {
    //             TrackingCode = value;
    //         }
    //
    //
    //     }
    //     get => TrackingCode;
    //
    // }
    //
    // public string? Description1
    // {
    //     get => Description;
    //     set
    //     {
    //         if (!string.IsNullOrWhiteSpace(value))
    //         {
    //             Description = value;
    //         }
    //     }
    // }
    //
    // public decimal Weight1
    // {
    //     get => Weight;
    //     set
    //     {
    //         if (value < 0)
    //         {
    //             Weight = value;
    //         }
    //     }
    // }
    //
    // public decimal DeliveryFee1
    // {
    //     get => DeliveryFee;
    //     private set
    //     {
    //         if (value < 0)
    //         {
    //             DeliveryFee1 = value;
    //         }
    //     }
    // }
// • EstimatedCost: calculated property that returns DeliveryFee + (Weight * 5).
// The EstimatedCost value must be calculated when requested and must not be stored in a separate field.

    // public decimal EstimatedCost => DeliveryFee1 + (Weight1 * 5);
    //
    // // • Destination: public read/write property.
    // public DeliveryAddress distination { set; get; }

    // 4. Add the following methods to Shipment:
    // • UpdateDeliveryFee(decimal newFee): updates the fee only when newFee is greater than 0.
    // • PrintShipment(): prints all shipment information, including the estimated cost



    // public void UpdateDeliveryFee(decimal newFee)
    // {
    //     if (newFee > 0) DeliveryFee1 = newFee;
    //
    // }
    //
    // public void PrintShipment()
    // {
    //     Console.WriteLine($"Tracking Code: {TrackingCode}");
    //     Console.WriteLine($"Description: {Description}");
    //     Console.WriteLine($"Weight: {Weight} KG");
    //     Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
    //     Console.WriteLine($"Destination: {distination.GetFullAddress()}");
    //     Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP\n");
    // }
    
    
}

