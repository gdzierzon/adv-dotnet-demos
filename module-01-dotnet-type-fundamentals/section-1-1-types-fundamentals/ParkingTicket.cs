using System;

namespace TypesFundamentals
{
    // Duck-typing classes directly from SG p. 1-26 to 1-27
    class ParkingTicket
    {
        public void Pay(float amt)
        {
            Console.WriteLine("  [ParkingTicket] Your {0:C} ticket was paid.", amt);
        }
    }
}
