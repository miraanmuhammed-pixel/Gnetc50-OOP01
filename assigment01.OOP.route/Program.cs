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

        #endregion
        
        
    }
}