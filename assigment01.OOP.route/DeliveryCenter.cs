namespace assigment01.OOP.route;

public class DeliveryCenter
{
// 5. Create a DeliveryCenter class:
//     • The DeliveryCenter class should store up to 10 shipments using a private Shipment array.
// • Add an integer indexer this[int index] to get or set a shipment by position.
// • If the integer index is invalid, the getter returns null and the setter does nothing.
// • Add a string indexer this[string trackingCode] that returns the first shipment with the matching tracking code.
// • If no matching shipment is found, the string indexer returns null.
// • Add bool AddShipment(Shipment shipment), which adds the shipment to the first empty position and returns true.
// • Return false when the center is full.

//============================================
//The DeliveryCenter class should store up to 10 shipments using a private Shipment array.

    // private Shipment[] _shipments = new Shipment[10];
    // // • Add an integer indexer this[int index] to get or set a shipment by position.
    // public Shipment this[int index]
    // {
    //     set
    //     {
    //         if (index >= 0 && index < _shipments.Length)
    //         {
    //             _shipments[index] = value;
    //         }
    //     }
    //     get
    //     {
    //      if(index>=0 && index<_shipments.Length)
    //      {
    //          return _shipments[index];
    //      }
    //
    //      return null;
    //     }
    //     
    // }
    
    // • Add a string indexer this[string trackingCode] that returns the first shipment with the matching tracking code.
// • If no matching shipment is found, the string indexer returns null.
    // public Shipment this[string trackingCode]
    // {
    //     get
    //     {
    //         for (int i = 0; i < _shipments.Length; i++)
    //         {
    //             if (_shipments[i] != null && _shipments[i].TrackingCode1.ToLower() == trackingCode.ToLower())
    //         
    //             { return _shipments[i];}
    //        
    //         }
    //
    //         return null;
    //     }
        
    }
    
    //=======================
    //• Add bool AddShipment(Shipment shipment), which adds the shipment to the first empty position and returns true.
    // // • Return false when the center is full.

    // public bool AddShipment(Shipment shipment)
    // {
    //     if (shipment==null)return false;
    //     for (int i = 0; i < _shipments.Length; i++)
    //     {
    //         if (_shipments[i] == null)
    //         {
    //             _shipments[i] = shipment;
    //         }
    //     }
    //
    //     return false;
    //
    // }

}