using System;
using System.Collections;
using System.Collections.Generic;

namespace GenericCollections
{
    class Program
    {
        static void Main(string[] args)
        {

            Pair<Person> numbers = new Pair<Person>(new Athlete("Alice", "Tennis"), new Athlete("Bob", "Golf"));
            Console.WriteLine($"{numbers.Left} :: {numbers.Right}");
            numbers.Swap();
            Console.WriteLine($"{numbers.Left} :: {numbers.Right}");

            //Console.WriteLine("============================================================");
            //Console.WriteLine("Module 4, Section 4-2: Generic Collections (.NET 10)");
            //Console.WriteLine("============================================================");

            //DemoList();
            //DemoDictionaryAndNestedList();
            //DemoDictionaryGotchaVsHashtable();
            //DemoQueueAndStack();
            //DemoCustomGenericsAndConstraints();
        }

        // --------------------------------------------------------------------
        // 1. List<T> (SG p. 4-11 to 4-14)
        // --------------------------------------------------------------------
        static void DemoList()
        {
            Console.WriteLine("\n--- 1. List<T> Operations ---");
            List<string> pets = new List<string> { "Rubby", "Howdy", "Fido", "Brady", "Brewsky", "Pluto" };
            Console.WriteLine("  Initial Count={0}, Capacity={1}: [{2}]",
                pets.Count, pets.Capacity, string.Join(", ", pets));

            pets.RemoveAt(2);      // Removes "Fido"
            pets.Remove("Pluto");
            pets.Sort();
            pets.TrimExcess();
            Console.WriteLine("  After RemoveAt(2), Remove(\"Pluto\"), Sort, TrimExcess:");
            Console.WriteLine("    Count={0}, Capacity={1}: [{2}]",
                pets.Count, pets.Capacity, string.Join(", ", pets));
            Console.WriteLine("    BinarySearch(\"Howdy\") index = {0}", pets.BinarySearch("Howdy"));
        }

        // --------------------------------------------------------------------
        // 2. Dictionary<TKey, TValue> & Dictionary<string, List<Book>> (SG p. 4-16 to 4-19)
        //    Models Lab 4.1's Dictionary<string, List<T>> pattern using Books by Genre.
        // --------------------------------------------------------------------
        static void DemoDictionaryAndNestedList()
        {
            Console.WriteLine("\n--- 2. Dictionary<string, string> (Course Catalog, SG p. 4-19) ---");
            Dictionary<string, string> courses = new Dictionary<string, string>
            {
                ["CS101"] = "VB.NET Programming",
                ["CS214"] = "C# Programming",
                ["CS375"] = "Advanced .NET Programming"
            };

            // Two lookups: ContainsKey + indexer
            if (courses.ContainsKey("CS375"))
            {
                Console.WriteLine("  ContainsKey + indexer: {0}", courses["CS375"]);
            }

            // Single lookup: TryGetValue (preferred)
            // [NET 10 NOTE]: TryGetValue declares 'out string? value' under <Nullable>enable</Nullable>.
            if (courses.TryGetValue("CS375", out string? title))
            {
                Console.WriteLine("  TryGetValue (1 lookup): {0}", title);
            }

            courses.Remove("CS375");
            Console.WriteLine("  Remaining courses:");
            foreach (KeyValuePair<string, string> entry in courses)
            {
                Console.WriteLine("    Course: {0} -> Title: {1}", entry.Key, entry.Value);
            }

            Console.WriteLine("\n--- 2b. Dictionary<string, List<Book>> (Catalog by Genre) ---");
            Dictionary<string, List<Book>> catalog = new Dictionary<string, List<Book>>
            {
                ["Software"] = new List<Book>
                {
                    new Book("C# in a Nutshell", "Joseph Albahari", 54.99m),
                    new Book("Designing Data-Intensive Applications", "Martin Kleppmann", 49.99m)
                },
                ["Sci-Fi"] = new List<Book>
                {
                    new Book("Project Hail Mary", "Andy Weir", 18.99m),
                    new Book("Dune", "Frank Herbert", 16.50m)
                }
            };

            foreach (KeyValuePair<string, List<Book>> genre in catalog)
            {
                Console.WriteLine("  Genre: {0} ({1} books)", genre.Key, genre.Value.Count);
                foreach (Book b in genre.Value)
                {
                    Console.WriteLine("    - {0}", b);
                }
            }
        }

        // --------------------------------------------------------------------
        // 3. Generic Dictionary Lookup Gotcha vs. Legacy Hashtable (SG p. 4-20 to 4-22)
        // --------------------------------------------------------------------
        static void DemoDictionaryGotchaVsHashtable()
        {
            Console.WriteLine("\n--- 3. Lookup Behavior: Legacy Hashtable vs. Generic Dictionary ---");

            Hashtable legacyTable = new Hashtable();
            legacyTable.Add("528-6173", "Betty");
            legacyTable.Add("526-5281", "Ralph");
            object? missingLegacy = legacyTable["521-7528"]; // Returns null silently
            Console.WriteLine("  Hashtable[\"521-7528\"] returned: {0}", missingLegacy ?? "<null>");

            Dictionary<string, string> phoneBook = new Dictionary<string, string>
            {
                ["528-6173"] = "Betty",
                ["526-5281"] = "Ralph"
            };

            try
            {
                string owner = phoneBook["521-7528"]; // Throws KeyNotFoundException
                Console.WriteLine("  Phone belongs to {0}", owner);
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine("  Dictionary[\"521-7528\"] threw KeyNotFoundException: {0}", ex.Message);
            }
        }

        // --------------------------------------------------------------------
        // 4. Queue<T> (FIFO) and Stack<T> (LIFO) (SG p. 4-10)
        // --------------------------------------------------------------------
        static void DemoQueueAndStack()
        {
            Console.WriteLine("\n--- 4. Queue<T> (FIFO) and Stack<T> (LIFO) ---");
            Queue<string> printJobs = new Queue<string>();
            printJobs.Enqueue("Invoice-101.pdf");
            printJobs.Enqueue("Report-Q3.pdf");
            Console.WriteLine("  Queue Dequeue (FIFO): {0}, then {1}", printJobs.Dequeue(), printJobs.Dequeue());

            Stack<string> undoSteps = new Stack<string>();
            undoSteps.Push("Type Header");
            undoSteps.Push("Bold Text");
            Console.WriteLine("  Stack Pop (LIFO):     {0}, then {1}", undoSteps.Pop(), undoSteps.Pop());
        }

        // --------------------------------------------------------------------
        // 5. Custom Generic Class, Constraints & Generic Methods (SG p. 4-25 to 4-30)
        // --------------------------------------------------------------------
        static void DemoCustomGenericsAndConstraints()
        {
            Console.WriteLine("\n--- 5. Custom Generics: Pair<T>, MachineManager<T>, Swap<T> ---");

            //Pair<Book> bookPair = new Pair<Book>(
            //    new Book("Clean Code", "Robert C. Martin", 42.00m),
            //    new Book("Refactoring", "Martin Fowler", 47.50m));
            //Console.WriteLine("  Before Swap: {0}", bookPair);
            //bookPair.Swap();
            //Console.WriteLine("  After Swap:  {0}", bookPair);

            MachineManager<ConveyorBelt> manager = new MachineManager<ConveyorBelt>(new ConveyorBelt("LINE-A"));
            manager.Start();
            manager.Stop();

            int a = 5, b = 6;
            GenericUtilities.Swap<int>(ref a, ref b); // Explicit type argument
            string s1 = "Hello", s2 = "Goodbye";
            GenericUtilities.Swap(ref s1, ref s2);    // Implicit type inference
            Console.WriteLine("  Generic Swap<int>: a={0}, b={1} | Swap<string>: s1=\"{2}\", s2=\"{3}\"",
                a, b, s1, s2);
        }
    }
}
