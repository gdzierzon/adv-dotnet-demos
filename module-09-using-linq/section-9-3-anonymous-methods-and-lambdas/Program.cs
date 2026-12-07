namespace Section9_3_AnonymousMethodsAndLambdas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 9, Section 9-3: Anonymous Methods & Lambda Expressions ===\n");

            DemoAnonymousMethodVsLambda();
            DemoSingleAndMultiLineLambdas();
            DemoCustomDelegateWithLambda();
            DemoFuncDelegate();
            DemoActionDelegate();
            DemoPredicateDelegate();
            DemoQuerySyntaxVsMethodSyntax();
        }

        /// <summary>
        /// Contrasts C# 2.0 anonymous methods (delegate keyword) with C# 3.0+ lambda expressions.
        /// (Student Guide pp. 9-40 to 9-41)
        /// </summary>
        private static void DemoAnonymousMethodVsLambda()
        {
            Console.WriteLine("--- 1. Anonymous Method (C# 2.0) vs. Lambda Expression (C# 3.0+) ---");

            // C# 2.0 Anonymous Method
            Func<int, bool> isEvenAnonymous = delegate (int n)
            {
                return (n % 2) == 0;
            };

            // C# 3.0+ Lambda Expression ("n such that n % 2 == 0")
            Func<int, bool> isEvenLambda = n => (n % 2) == 0;

            Console.WriteLine($"  isEvenAnonymous(14) = {isEvenAnonymous(14)}");
            Console.WriteLine($"  isEvenLambda(14)    = {isEvenLambda(14)}");
            Console.WriteLine($"  isEvenLambda(15)    = {isEvenLambda(15)}\n");
        }

        /// <summary>
        /// Demonstrates single-line expression lambdas and multi-line statement lambdas with Where().
        /// (Student Guide pp. 9-42 to 9-43)
        /// </summary>
        private static void DemoSingleAndMultiLineLambdas()
        {
            Console.WriteLine("--- 2. Single-Line & Multi-Line Lambda Expressions ---");

            int[] nums = { 5, 55, 2, 22, 3, 33, 99, 9 };

            // Single-line expression lambda
            var tenOrMore = nums.Where(n => n >= 10);
            Console.WriteLine("  Single-line (n >= 10)          : " + string.Join(", ", tenOrMore));

            // Multi-line statement lambda (requires braces and explicit return statements)
            var outsideRange = nums.Where(n =>
            {
                if (n < 7) return true;
                if (n > 30) return true;
                return false;
            });
            Console.WriteLine("  Multi-line (n < 7 or n > 30)   : " + string.Join(", ", outsideRange));
            Console.WriteLine();
        }

        /// <summary>
        /// Assigns a lambda expression with explicit parameter types to a custom delegate.
        /// (Student Guide p. 9-44)
        /// </summary>
        private static void DemoCustomDelegateWithLambda()
        {
            Console.WriteLine("--- 3. Custom Delegate Assigned a Lambda Expression ---");

            CharCount caselessCount = (string s, char c) =>
                s.ToUpperInvariant().ToCharArray().Where(ch => ch == char.ToUpperInvariant(c)).Count();

            string sample = "Advanced .NET Programming";
            Console.WriteLine($"  Count of 'a'/'A' in \"{sample}\": {caselessCount(sample, 'a')}\n");
        }

        /// <summary>
        /// Demonstrates the predefined generic Func&lt;T, TResult&gt; delegate type.
        /// (Student Guide pp. 9-45 to 9-47)
        /// </summary>
        private static void DemoFuncDelegate()
        {
            Console.WriteLine("--- 4. Predefined Func<T, TResult> Delegate ---");

            int[] nums = { 5, 55, 2, 22, 3, 33, 99, 9 };

            List<int> evens = SelectItems(nums, num => num % 2 == 0);
            List<int> large = SelectItems(nums, num => num >= 30);

            Console.WriteLine("  SelectItems (even)  : " + string.Join(", ", evens));
            Console.WriteLine("  SelectItems (>= 30) : " + string.Join(", ", large));
            Console.WriteLine();
        }

        private static List<T> SelectItems<T>(IEnumerable<T> sourceList, Func<T, bool> shouldInclude)
        {
            List<T> returnedList = new List<T>();
            foreach (T item in sourceList)
            {
                if (shouldInclude(item))
                {
                    returnedList.Add(item);
                }
            }
            return returnedList;
        }

        /// <summary>
        /// Demonstrates the predefined generic Action&lt;T&gt; delegate type (void return).
        /// (Student Guide pp. 9-48 to 9-50)
        /// </summary>
        private static void DemoActionDelegate()
        {
            Console.WriteLine("--- 5. Predefined Action<T> Delegate ---");

            string[] modules = { "ADO.NET Connected", "ADO.NET Disconnected", "XML", "LINQ" };

            Console.Write("  ForEachItem output: ");
            ForEachItem(modules, m => Console.Write($"[{m}] "));
            Console.WriteLine("\n");
        }

        private static void ForEachItem<T>(IEnumerable<T> list, Action<T> processData)
        {
            foreach (T item in list)
            {
                processData(item);
            }
        }

        /// <summary>
        /// Demonstrates Predicate&lt;T&gt; with List&lt;T&gt;.FindAll using both a named method and a lambda.
        /// (Student Guide pp. 9-51 to 9-54)
        /// </summary>
        private static void DemoPredicateDelegate()
        {
            Console.WriteLine("--- 6. Predefined Predicate<T> with List<T>.FindAll ---");

            List<int> numbers = new List<int> { 3, 43, 456, 65, 2, 23, 7, 78 };

            // Named method matching Predicate<int>
            List<int> oddsByMethod = numbers.FindAll(IsOdd);
            // Equivalent inline lambda expression
            List<int> oddsByLambda = numbers.FindAll(n => (n % 2) != 0);

            Console.WriteLine("  FindAll(IsOdd)            : " + string.Join(", ", oddsByMethod));
            Console.WriteLine("  FindAll(n => n % 2 != 0)  : " + string.Join(", ", oddsByLambda));
            Console.WriteLine();
        }

        private static bool IsOdd(int n) => (n % 2) != 0;

        /// <summary>
        /// Shows that LINQ query syntax compiles into the exact same standard query operator method calls.
        /// (Student Guide pp. 9-55 to 9-56)
        /// </summary>
        private static void DemoQuerySyntaxVsMethodSyntax()
        {
            Console.WriteLine("--- 7. Query Syntax vs. Method Syntax Equivalence ---");

            int[] nums = { 1, 11, 9, 99, 5, 55, 8, 88 };

            var querySyntax =
                from n in nums
                where n > 10
                orderby n descending
                select $"#{n}";

            var methodSyntax =
                nums.Where(n => n > 10)
                    .OrderByDescending(n => n)
                    .Select(n => $"#{n}");

            Console.WriteLine("  Query syntax  : " + string.Join(", ", querySyntax));
            Console.WriteLine("  Method syntax : " + string.Join(", ", methodSyntax));
            Console.WriteLine();
        }
    }
}
