namespace Section9_2_ExtensionMethodsWithLinq
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 9, Section 9-2: Using Extension Methods with LINQ ===\n");

            DemoCustomExtensionInLinq();
            DemoOfType();
            DemoDistinctAndSetOperations();
            DemoAggregates();
            DemoSingleAndFirst();
            DemoNestedQuery();
        }

        /// <summary>
        /// Calls custom extension methods inside a LINQ where clause.
        /// (Student Guide p. 9-28)
        /// </summary>
        private static void DemoCustomExtensionInLinq()
        {
            Console.WriteLine("--- 1. Custom Extension Methods Inside LINQ ---");

            int[] nums = { 4, 8, 15, 16, 23, 42 };

            var evenNums =
                from num in nums
                where num.IsEven()
                select num;

            var multiplesOfThree =
                from num in nums
                where num.IsDivisibleBy(3)
                select num;

            Console.WriteLine("  Even numbers        : " + string.Join(", ", evenNums));
            Console.WriteLine("  Divisible by 3      : " + string.Join(", ", multiplesOfThree));
            Console.WriteLine();
        }

        /// <summary>
        /// Filters a heterogeneous object[] array by CLR type with OfType&lt;T&gt;().
        /// (Student Guide p. 9-30)
        /// </summary>
        private static void DemoOfType()
        {
            Console.WriteLine("--- 2. OfType<T>() on Heterogeneous Collections ---");

            object[] items = { 1, "one", 2, "two", 3.14, "three", true };

            var words = items.OfType<string>();
            var ints = items.OfType<int>();

            Console.WriteLine("  Strings : " + string.Join(", ", words));
            Console.WriteLine("  Ints    : " + string.Join(", ", ints));
            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates Distinct(), Union(), Intersect(), Except(), and Zip() set operations.
        /// (Student Guide pp. 9-29 & 9-31)
        /// </summary>
        private static void DemoDistinctAndSetOperations()
        {
            Console.WriteLine("--- 3. Distinct & Set Operations (Union, Intersect, Except, Zip) ---");

            List<CourseStudent> roster = new List<CourseStudent>
            {
                new CourseStudent { StudentId = 1, Name = "Elena", Age = 28 },
                new CourseStudent { StudentId = 2, Name = "Marcus", Age = 34 },
                new CourseStudent { StudentId = 3, Name = "Priya", Age = 28 },
                new CourseStudent { StudentId = 4, Name = "Devon", Age = 41 }
            };

            var uniqueAges = (from s in roster select s.Age).Distinct().OrderBy(a => a);
            Console.WriteLine("  Distinct ages       : " + string.Join(", ", uniqueAges));

            string[] morningTrack = { "ADO.NET", "LINQ", "EF Core", "XML" };
            string[] afternoonTrack = { "LINQ", "EF Core", "Async/Await", "Reflection" };

            Console.WriteLine("  Union (all topics)  : " + string.Join(", ", morningTrack.Union(afternoonTrack)));
            Console.WriteLine("  Intersect (shared)  : " + string.Join(", ", morningTrack.Intersect(afternoonTrack)));
            Console.WriteLine("  Except (AM only)    : " + string.Join(", ", morningTrack.Except(afternoonTrack)));

            int[] moduleNumbers = { 6, 7, 8, 9 };
            var paired = moduleNumbers.Zip(morningTrack, (num, topic) => $"Mod {num}: {topic}");
            Console.WriteLine("  Zip (paired)        : " + string.Join(" | ", paired));
            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates immediate mathematical aggregate methods: Min, Max, Count, Sum, Average.
        /// (Student Guide pp. 9-32 to 9-33)
        /// </summary>
        private static void DemoAggregates()
        {
            Console.WriteLine("--- 4. Aggregate Extension Methods (Immediate Execution) ---");

            int[] nums = { 1, 11, 9, 99, 5, 55, 8, 88 };

            var extremes =
                from n in nums
                where n <= 6 || n >= 60
                select n;

            Console.WriteLine($"  Full array -> Min={nums.Min()}, Max={nums.Max()}");
            Console.WriteLine(
                $"  Filtered (<=6 or >=60) -> Count={extremes.Count()}, Sum={extremes.Sum()}, " +
                $"Average={extremes.Average():F2}, Min={extremes.Min()}, Max={extremes.Max()}");
            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates Single, SingleOrDefault, First, FirstOrDefault, Any, All, Take, and Skip.
        /// (Student Guide pp. 9-34 to 9-36)
        /// </summary>
        private static void DemoSingleAndFirst()
        {
            Console.WriteLine("--- 5. Element Operators (Single / SingleOrDefault / First / FirstOrDefault) ---");

            List<CourseStudent> classList = new List<CourseStudent>
            {
                new CourseStudent { StudentId = 101, Name = "Elena Rostova", Age = 28 },
                new CourseStudent { StudentId = 102, Name = "Marcus Vance", Age = 34 },
                new CourseStudent { StudentId = 103, Name = "Priya Nair", Age = 25 }
            };

            // Single(): throws InvalidOperationException if 0 or >1 match
            CourseStudent found = (from s in classList where s.StudentId == 102 select s).Single();
            Console.WriteLine($"  Single(Id=102)          : {found.Name}");

            // SingleOrDefault(): returns null when not found (safe for missing IDs)
            CourseStudent? missing = (from s in classList where s.StudentId == 999 select s).SingleOrDefault();
            Console.WriteLine($"  SingleOrDefault(Id=999) : {(missing == null ? "Not found (null)" : missing.Name)}");

            // First() after sorting descending
            CourseStudent oldest = (from s in classList orderby s.Age descending select s).First();
            Console.WriteLine($"  First (oldest student)  : {oldest.Name} (Age {oldest.Age})");

            // Quantifiers & Partitioning
            Console.WriteLine($"  Any age > 30? {classList.Any(s => s.Age > 30)} | All age >= 21? {classList.All(s => s.Age >= 21)}");
            Console.WriteLine("  Skip(1).Take(2)         : " + string.Join(", ", classList.Skip(1).Take(2).Select(s => s.Name)));
            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates a nested LINQ query to find ALL books tied for the highest price.
        /// (Student Guide pp. 9-37 to 9-38)
        /// </summary>
        private static void DemoNestedQuery()
        {
            Console.WriteLine("--- 6. Nested LINQ Query (All Books Tied for Maximum Price) ---");

            List<BookItem> catalog = new List<BookItem>
            {
                new BookItem("C# Pocket Reference", 19.99m),
                new BookItem("LINQ in Action", 44.99m),
                new BookItem("EF Core Fundamentals", 39.99m),
                new BookItem("Concurrency in .NET", 54.99m),
                new BookItem("Pro ASP.NET Core 10", 54.99m)
            };

            var mostExpensive =
                from b in catalog
                where b.Price == (from inner in catalog select inner.Price).Max()
                select b;

            Console.WriteLine("  Most expensive book(s):");
            foreach (BookItem book in mostExpensive)
            {
                Console.WriteLine($"    {book.Title,-26} {book.Price:C}");
            }

            Console.WriteLine();
        }
    }
}
