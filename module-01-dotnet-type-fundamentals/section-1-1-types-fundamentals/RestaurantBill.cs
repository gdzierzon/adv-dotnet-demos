using System;

namespace TypesFundamentals
{
    class RestaurantBill
    {
        private float _total = 0;

        public void Pay(float amt)
        {
            _total += amt;
            Console.WriteLine("  [RestaurantBill] Thanks for dining with us! Running total: {0:C}", _total);
        }
    }
}
