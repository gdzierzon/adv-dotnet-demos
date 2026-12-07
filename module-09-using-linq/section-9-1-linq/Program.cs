using System.Diagnostics;

namespace Section9_1_Linq
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 9, Section 9-1: LINQ Basics (LINQ to Objects) ===\n");

            DemoBasicQueryAndStrongTyping();
            DemoDeferredExecution();
            DemoOrdering();
            DemoAnonymousTypes();
            DemoGrouping();
            DemoJoining();
            DemoPerformanceComparison();
        }

        /// <summary>
        /// Demonstrates from/where/select syntax and explicit IEnumerable&lt;T&gt; strong typing.
        /// (Student Guide pp. 9-8 to 9-11)
        /// </summary>
        private static void DemoBasicQueryAndStrongTyping()
        {
            Console.WriteLine("--- 1. Basic Query Syntax & Strong Typing ---");

            int[] nums = { 1, 11, 9, 99, 5, 55, 8, 88 };

            // var infers IEnumerable<int> — we can also declare the type explicitly.
            IEnumerable<int> greaterThanTen =
                from n in nums
                where n > 10
                select n;

            Console.WriteLine("  Numbers > 10: " + string.Join(", ", greaterThanTen));
            Console.WriteLine();
        }

        /// <summary>
        /// Proves deferred execution: mutating the source array changes the second iteration
        /// without redefining the query, contrasted with immediate materialization via ToList().
        /// (Student Guide pp. 9-12 to 9-14)
        /// </summary>
        private static void DemoDeferredExecution()
        {
            Console.WriteLine("--- 2. Deferred Execution vs. Immediate Materialization ---");

            int[] myList = { 3, 43, 456, 65, 2, 23, 7, 78 };

            // Query variable stores the query definition, NOT the results.
            var oddQuery =
                from num in myList
                where num % 2 != 0
                select num;

            // Snapshot materialized immediately with ToList()
            List<int> immediateSnapshot = oddQuery.ToList();

            Console.WriteLine("  1st iteration (original data) : " + string.Join(", ", oddQuery));

            // Mutate source data AFTER defining the query
            myList[2] = 5;

            Console.WriteLine("  2nd iteration (after [2]=5)   : " + string.Join(", ", oddQuery));
            Console.WriteLine("  Immediate ToList() snapshot   : " + string.Join(", ", immediateSnapshot));
            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates orderby ascending and descending clauses.
        /// (Student Guide pp. 9-16 to 9-17)
        /// </summary>
        private static void DemoOrdering()
        {
            Console.WriteLine("--- 3. Ordering LINQ Results (orderby) ---");

            string[] legends =
            {
                "Smith", "Dorsett", "Aikman", "Irvin", "Romo",
                "Staubach", "Pearson", "White", "Jones"
            };

            var longNames =
                from player in legends
                where player.Length > 5
                orderby player ascending
                select player;

            Console.WriteLine("  Names longer than 5 chars (A-Z): " + string.Join(", ", longNames));
            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates projecting multiple computed or existing properties into anonymous types.
        /// (Student Guide pp. 9-18 to 9-20)
        /// </summary>
        private static void DemoAnonymousTypes()
        {
            Console.WriteLine("--- 4. Anonymous Types ---");

            string[] castaways = { "KaTE", "Jack", "sawYER" };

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

        /// <summary>
        /// Demonstrates the group ... by ... into clause.
        /// (Student Guide pp. 9-21 to 9-22)
        /// </summary>
        private static void DemoGrouping()
        {
            Console.WriteLine("--- 5. Grouping Results (group ... by ... into) ---");

            string[] fruitList =
            {
                "fig", "apricot", "banana", "apple",
                "cherry", "clementine", "grape", "guava",
                "peach", "pineapple", "avocado", "pumpkin"
            };

            var fruitGroups =
                from f in fruitList
                orderby f
                group f by f[0] into g
                orderby g.Key
                select new
                {
                    FirstLetter = g.Key,
                    Fruits = g
                };

            foreach (var g in fruitGroups)
            {
                Console.WriteLine($"  Letter '{g.FirstLetter}': {string.Join(", ", g.Fruits)}");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates joining two collections with join ... on ... equals.
        /// (Student Guide pp. 9-23 to 9-24)
        /// </summary>
        private static void DemoJoining()
        {
            Console.WriteLine("--- 6. Joining Two Collections (join ... equals) ---");

            List<CustomerRecord> customers = new List<CustomerRecord>
            {
                new CustomerRecord { CustId = 1, Name = "C. Paul", Country = "USA" },
                new CustomerRecord { CustId = 2, Name = "J. Lake", Country = "Canada" },
                new CustomerRecord { CustId = 3, Name = "B. Kay", Country = "UK" },
                new CustomerRecord { CustId = 4, Name = "D. Lynn", Country = "USA" }
            };

            List<OrderRecord> orders = new List<OrderRecord>
            {
                new OrderRecord { OrderNum = 101, Amount = 325.50m, CustId = 1 },
                new OrderRecord { OrderNum = 102, Amount = 200.00m, CustId = 2 },
                new OrderRecord { OrderNum = 103, Amount = 15.75m, CustId = 3 },
                new OrderRecord { OrderNum = 104, Amount = 75.00m, CustId = 3 },
                new OrderRecord { OrderNum = 105, Amount = 300.00m, CustId = 4 }
            };

            var joined =
                from c in customers
                join o in orders on c.CustId equals o.CustId
                orderby o.Amount descending
                select new { c.Name, o.OrderNum, o.Amount };

            Console.WriteLine($"  {"Customer",-12} {"Order #",-8} {"Amount",10}");
            Console.WriteLine($"  {new string('-', 12)} {new string('-', 8)} {new string('-', 10)}");

            foreach (var item in joined)
            {
                Console.WriteLine($"  {item.Name,-12} {item.OrderNum,-8} {item.Amount,10:C}");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Quick Stopwatch comparison between a LINQ query and a manual for-loop on 100,000 integers.
        /// (Student Guide p. 9-25)
        /// </summary>
        private static void DemoPerformanceComparison()
        {
            Console.WriteLine("--- 7. LINQ vs. Traditional Loop Timing (100,000 integers) ---");

            Random rng = new Random(42);
            int[] data = new int[100_000];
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
