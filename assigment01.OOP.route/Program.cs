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
        
        
    }
}