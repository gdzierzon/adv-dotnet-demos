using System;
using System.Collections.Generic;

namespace ExtensionMethods
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("============================================================");
            Console.WriteLine("Module 4, Section 4-3: Extension Methods (.NET 10)");
            Console.WriteLine("============================================================");

            // 1. Extending int (SG p. 4-34)
            Console.WriteLine("\n--- 1. Extending int (IsBetween) ---");
            int num = 18;
            Console.WriteLine("  {0}.IsBetween(10, 20) => {1}", num, num.IsBetween(10, 20));
            Console.WriteLine("  {0}.IsBetween(25, 50) => {1}", num, num.IsBetween(25, 50));

            // 2. Extending string (WordCount, Truncate)
            Console.WriteLine("\n--- 2. Extending string (WordCount, Truncate) ---");
            string headline = "Extension methods add capabilities to sealed types without subclassing";
            Console.WriteLine("  Headline:   \"{0}\"", headline);
            Console.WriteLine("  WordCount:  {0}", Helpers.WordCount(headline));
            Console.WriteLine("  Truncate30: \"{0}\"", Helpers.Truncate(headline, 30));

            // 3. Extending decimal with fluent chaining (ApplyDiscount -> ToCurrency)
            Console.WriteLine("\n--- 3. Extending decimal (Fluent Chaining) ---");
            decimal listPrice = 249.99m;
            Console.WriteLine("  List Price:      {0}", Helpers.ToCurrency(listPrice, "en-US"));
            Console.WriteLine("  15% Off (en-US): {0}", Helpers.ToCurrency(Helpers.ApplyDiscount(listPrice, 15m), "en-US"));
            Console.WriteLine("  15% Off (de-DE): {0}", Helpers.ToCurrency(Helpers.ApplyDiscount(listPrice, 15m), "de-DE"));

            // 4. Extending IEnumerable<T> (Same mechanism LINQ uses)
            Console.WriteLine("\n--- 4. Extending IEnumerable<T> (ToDelimitedString) ---");
            List<string> cities = ["Seattle", "Denver", "Dallas", "Boston"];
            Console.WriteLine("  Cities: {0}", Helpers.ToDelimitedString(cities, " | "));
        }
    }
}
