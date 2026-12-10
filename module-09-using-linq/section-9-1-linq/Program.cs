using System.Diagnostics;

namespace Section9_1_Linq
{
    class Program
    {
        static void Main(string[] args)
        {
            DemoBasicQueryAndStrongTyping();
            DemoDeferredExecution();
            DemoOrdering();
            DemoAnonymousTypes();
            DemoGrouping();
            DemoJoining();
            DemoPerformanceComparison();
        }

        private static void DemoBasicQueryAndStrongTyping()
        {
            int[] numbers = [1, 11, 9, 99, 5, 55, 8, 88];

            var greaterThanTen =
                from n in numbers
                where n > 10
                select n;

            Console.WriteLine("  Numbers > 10: " + string.Join(", ", greaterThanTen));
            Console.WriteLine();
        }

        private static void DemoDeferredExecution()
        {
            List<int> myList = [3, 43, 456, 65, 2, 23, 7, 78];

            var oddQuery =
                from num in myList
                where num % 2 != 0
                select num;


            Console.WriteLine("Before: " + string.Join(", ", oddQuery));

            myList[2] = 5;
            myList.Insert(6, 9);
            myList.Add(121);

            Console.WriteLine("After: " + string.Join(", ", oddQuery));
            Console.WriteLine();
        }

        private static void DemoOrdering()
        {
            string[] legends =
            [
                "Smith", "Dorsett", "Aikman", "Irvin", "Romo",
                "Staubach", "Pearson", "White", "Jones"
            ];

            var longNames =
                from player in legends
                where player.Length > 5
                orderby player ascending
                select player;

            Console.WriteLine("  Names longer than 5 chars (A-Z): " + string.Join(", ", longNames));
            Console.WriteLine();
        }

        private static void DemoAnonymousTypes()
        {
            string[] castaways = ["KaTE", "Jack", "sawYER"];

            var caseVariants =
                from c in castaways
                select new
                {
                    Original = c,
                    Upper = c.ToUpperInvariant(),
                    Lower = c.ToLowerInvariant()
                };

            foreach (var item in caseVariants)
            {
                Console.WriteLine($"  Original: {item.Original,-8} | Upper: {item.Upper,-8} | Lower: {item.Lower}");
            }

            Console.WriteLine();
        }

        private static void DemoGrouping()
        {
            string[] fruitList =
            [
                "fig", "apricot", "banana", "apple",
                "cherry", "clementine", "grape", "guava",
                "peach", "pineapple", "avocado", "pumpkin"
            ];

            var fruitGroups =
                from fruit in fruitList
                orderby fruit
                group fruit by fruit[0] into fruitGroup
                orderby fruitGroup.Key
                select new
                {
                    FirstLetter = fruitGroup.Key,
                    Fruits = fruitGroup
                };

            foreach (var g in fruitGroups)
            {
                Console.WriteLine($"  Letter '{g.FirstLetter}': {string.Join(", ", g.Fruits)}");
            }

            Console.WriteLine();
        }

        private static void DemoJoining()
        {
            List<CustomerRecord> customers =
            [
                new CustomerRecord { CustId = 1, Name = "C. Paul", Country = "USA" },
                new CustomerRecord { CustId = 2, Name = "J. Lake", Country = "Canada" },
                new CustomerRecord { CustId = 3, Name = "B. Kay", Country = "UK" },
                new CustomerRecord { CustId = 4, Name = "D. Lynn", Country = "USA" }
            ];

            List<OrderRecord> orders =
            [
                new OrderRecord { OrderNum = 101, Amount = 325.50m, CustId = 1 },
                new OrderRecord { OrderNum = 102, Amount = 200.00m, CustId = 1 },
                new OrderRecord { OrderNum = 103, Amount = 15.75m, CustId = 3 },
                new OrderRecord { OrderNum = 104, Amount = 75.00m, CustId = 3 },
                new OrderRecord { OrderNum = 105, Amount = 300.00m, CustId = 4 }
            ];

            var usCustomers = from c in customers
                              where c.Country == "USA"
                              select c;

            Console.WriteLine("US Customers:");
            Console.WriteLine("---------");
            foreach (var customer in usCustomers)
            {
                Console.WriteLine($"  {customer.Name} ({customer.Country})");
            }

            Console.WriteLine();


            var joined =
                from c in customers
                join o in orders on c.CustId equals o.CustId
                orderby o.Amount descending
                select new { c.Name, o.OrderNum, o.Amount };

            var joined3 = 
                from c in customers
                join o in orders on c.CustId equals o.CustId into custOrders
                from o in custOrders.DefaultIfEmpty()
                orderby o?.Amount descending
                select new { c.Name, OrderNum = o?.OrderNum, Amount = o?.Amount };

            var joined2 = customers.Join(orders, c => c.CustId, o => o.CustId, (c, o) => new { c, o })
                                   .OrderByDescending(t => t.o.Amount)
                                   .Select(t => new { t.c.Name, t.o.OrderNum, t.o.Amount });



            Console.WriteLine($"  {"Customer",-12} {"Order #",-8} {"Amount",10}");
            Console.WriteLine($"  {new string('-', 12)} {new string('-', 8)} {new string('-', 10)}");

            foreach (var item in joined3)
            {
                Console.WriteLine($"  {item.Name,-12} {item.OrderNum,-8} {item.Amount,10:C}");
            }

            Console.WriteLine();
        }

        private static void DemoPerformanceComparison()
        {
            var rng = new Random(42);
            var data = new int[100_000];
            for (int i = 0; i < data.Length; i++)
            {
                data[i] = rng.Next(1, 10_000);
            }

            // Warm up JIT
            _ = (from n in data where n % 2 != 0 select n).Count();

            Stopwatch sw = Stopwatch.StartNew();
            int linqCount = 0;
            var oddQuery = from n in data where n % 2 != 0 select n;
            foreach (int _ in oddQuery)
            {
                linqCount++;
            }
            sw.Stop();
            TimeSpan linqTime = sw.Elapsed;

            sw.Restart();
            int loopCount = 0;
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] % 2 != 0)
                {
                    loopCount++;
                }
            }
            sw.Stop();
            TimeSpan loopTime = sw.Elapsed;

            Console.WriteLine($"  LINQ where+foreach : {linqCount:N0} odds in {linqTime.TotalMilliseconds:F3} ms");
            Console.WriteLine($"  for-loop + if      : {loopCount:N0} odds in {loopTime.TotalMilliseconds:F3} ms");
            Console.WriteLine("  Takeaway: LINQ prioritizes readability and productivity; hot loops can still use raw loops.\n");
        }
    }
}
