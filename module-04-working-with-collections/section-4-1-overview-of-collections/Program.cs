using System;
using System.Collections;
using System.Collections.Generic;

namespace OverviewOfCollections
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("============================================================");
            Console.WriteLine("Module 4, Section 4-1: Overview of Collections (.NET 10)");
            Console.WriteLine("============================================================");

            // 1. System.Array — fixed-size collection (SG p. 4-4)
            Console.WriteLine("\n--- 1. System.Array (Fixed Size) ---");
            string[] fixedList = new string[3] { "Alpha", "Beta", "Gamma" };
            Console.WriteLine("  Array Length = {0}: [{1}]", fixedList.Length, string.Join(", ", fixedList));


            // 2. System.Collections.Generic.List<T> — type-safe, dynamic size (SG p. 4-5)
            Console.WriteLine("\n--- 2. Generic List<string> (Recommended) ---");
            List<string> myList = new List<string>();
            myList.Add("Hello");
            myList.Add("Goodbye");
            Console.WriteLine("  List<string> Count = {0}: [{1}]", myList.Count, string.Join(", ", myList));


            // [NET 10 NOTE]: C# 12+ / .NET 10 introduces concise collection expressions [...]
            // that work uniformly for arrays, List<T>, Span<T>, and more.
            List<string> modernList = ["Widget", "Gadget", "Sprocket", "Gear"];
            modernList.RemoveAt(3);
            Console.WriteLine("  C# 12+ collection expression Count = {0}: [{1}]",
                modernList.Count, string.Join(", ", modernList));


            // 3. Legacy System.Collections.ArrayList — NOT type-safe, boxes value types (SG p. 4-6)
            Console.WriteLine("\n--- 3. Legacy ArrayList (Avoid in New Code) ---");
            ArrayList oldList = new ArrayList();
            oldList.Add("Hello");                        // string
            oldList.Add(23);                             // int -> BOXED on the heap!
            oldList.Add(new MemberProfile("Zack", 18));  // reference type

            Console.WriteLine("  ArrayList Count = {0} (holds mixed object types):", oldList.Count);
            foreach (object? item in oldList)
            {
                Console.WriteLine("    ({0}) {1}", item?.GetType().Name, item);
            }

            // Demonstrate the runtime danger of non-generic collections
            try
            {
                string broken = (string)oldList[1]!; // Runtime InvalidCastException (it's an int!)
                Console.WriteLine(broken);
            }
            catch (InvalidCastException ex)
            {
                Console.WriteLine("  Caught runtime InvalidCastException on ArrayList[1]: {0}", ex.Message);
            }

            // 4. Shared Collection Interfaces: IList<T>, ICollection<T>, IEnumerable<T> (SG p. 4-7 to 4-8)
            Console.WriteLine("\n--- 4. Common Interface Behavior (IList<string>) ---");
            PrintItems("Array via IList<string>", fixedList);
            PrintItems("List<string> via IList<string>", modernList);
        }

        static void PrintItems(string label, IList<string> items)
        {
            Console.WriteLine("  {0} (Count={1}, First=\"{2}\")", label, items.Count, items[0]);
        }
    }
}
