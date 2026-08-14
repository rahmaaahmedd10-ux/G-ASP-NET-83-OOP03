namespace G_ASP_NET_83_OOP03
{
    #region 01 

    // Q1: Overloading,Overriding, and Binding
    // - Overloading: Multiple methods in the SAME class with the SAME name but DIFFERENT parameters. (Compile-time)
    // - Overriding: Changing a method's implementation in a DERIVED class using the 'override' keyword. (Runtime)

    // b) Difference between Static Binding and Dynamic Binding:
    // - Static Binding (Early): Resolved at Compile-time (e.g., Method Overloading).
    // - Dynamic Binding (Late): Resolved at Runtime (e.g., Method Overriding).
    //------------------------------------------------------------------------------------------------------------------------------.

    // Q2: Sealed Classes and Methods

    //a) Purpose of 'sealed' keyword on a class:
    // - Prevents other classes from inheriting from it.

    //b) Difference between a sealed class and a sealed method:
    //- Sealed Class: The entire class cannot be inherited.
    // - Sealed Method: A method that cannot be overridden further in derived classes.

    // c) Can a sealed method be overridden? Why?
    //  - No, because 'sealed' explicitly blocks any further overriding.


    #endregion

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Testing Shipment Functionality

            // 1. Create a shipment object
            Shipment myShipment = new Shipment
            {
                Id = 101,
                Sender = "Alice",
                Recipient = "Bob",
                Weight = 5.0
            };

            // 2. Print initial shipment details
            Console.WriteLine("--- Initial Shipment ---");
            myShipment.PrintShipment();

            // 3. Test Overloading - Version 1
            myShipment.UpdateWeight(8.0);
            Console.WriteLine("\n--- After UpdateWeight(8.0) ---");
            myShipment.PrintShipment();

            // 4. Test Overloading - Version 2
            myShipment.UpdateWeight(8.0, 2.5);
            Console.WriteLine("\n--- After UpdateWeight(8.0, 2.5) ---");
            myShipment.PrintShipment();
            Console.WriteLine("---------------------------------------------------------------------------------------");

            #endregion
        }
    }
}