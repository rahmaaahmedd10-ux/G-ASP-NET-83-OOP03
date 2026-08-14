namespace G_ASP_NET_83_OOP03
{
    public class Shipment
    {
        // Basic Properties
        public int Id { get; set; }
        public string Sender { get; set; }
        public string Recipient { get; set; }
        public double Weight { get; set; }

        // 1. Virtual property for EstimatedCost
        public virtual decimal EstimatedCost
        {
            get
            {
                return (decimal)Weight * 10m;
            }
        }

        // 2. Virtual method for PrintShipment()
        public virtual void PrintShipment()
        {
            Console.WriteLine($"ID: {Id}, Sender: {Sender}, Recipient: {Recipient}, Weight: {Weight} kg, Cost: {EstimatedCost:C}");
        }

        // 3. Method Overloading - Version 1: Updates weight only
        public void UpdateWeight(double newWeight)
        {
            if (newWeight > 0)
            {
                Weight = newWeight;
            }
        }

        // 4. Method Overloading - Version 2: Updates weight after adding extra packing weight
        public void UpdateWeight(double newWeight, double extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
            {
                Weight = newWeight + extraPackingWeight;
                Console.WriteLine("----------------------------------------------------------------------------------");
            }
        }
    }
}