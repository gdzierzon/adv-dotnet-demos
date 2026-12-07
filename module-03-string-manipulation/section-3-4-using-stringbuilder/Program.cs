using System;
using System.Diagnostics;
using System.Text;

namespace UsingStringBuilder
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("============================================================");
            Console.WriteLine("Module 3, Section 3-4: Using StringBuilder (.NET 10)");
            Console.WriteLine("============================================================");

            // 1. Constructors, Length, Capacity, and MaxCapacity (SG p. 3-34 to 3-35)
            Console.WriteLine("\n--- 1. StringBuilder Constructors & Capacity ---");
            StringBuilder sb1 = new StringBuilder();
            StringBuilder sb2 = new StringBuilder("Hello");
            StringBuilder sb3 = new StringBuilder(100);
            StringBuilder sb4 = new StringBuilder(10, 25); // initial 10, max 25

            Console.WriteLine("  sb1 ():       Length={0}, Capacity={1}, MaxCapacity={2}", sb1.Length, sb1.Capacity, sb1.MaxCapacity);
            Console.WriteLine("  sb2 (\"Hello\"): Length={0}, Capacity={1}, MaxCapacity={2}", sb2.Length, sb2.Capacity, sb2.MaxCapacity);
            Console.WriteLine("  sb3 (100):    Length={0}, Capacity={1}", sb3.Length, sb3.Capacity);
            Console.WriteLine("  sb4 (10, 25): Length={0}, Capacity={1}, MaxCapacity={2}", sb4.Length, sb4.Capacity, sb4.MaxCapacity);

            try
            {
                sb4.Append("This string clearly exceeds 25 characters!");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine("  Caught expected ArgumentOutOfRangeException on sb4: {0}", ex.Message);
            }

            // 2. Append, AppendFormat, Insert, Remove, Replace (SG p. 3-36 to 3-39)
            Console.WriteLine("\n--- 2. Building & Modifying Strings In-Place ---");
            StringBuilder sql = new StringBuilder("Select * from Employees");
            sql.Append(" where state='CA'");
            sql.Append(" and city='San Francisco'");
            Console.WriteLine("  After Append:       {0}", sql);
            Console.WriteLine("    Length={0}, Capacity={1}", sql.Length, sql.Capacity);

            sql.Remove(30, 15); // Removes "state='CA' and "
            Console.WriteLine("  After Remove(30,15): {0}", sql);

            StringBuilder sqlFormat = new StringBuilder();
            string state = "TX";
            sqlFormat.AppendFormat("Select * from employees where state='{0}'", state);
            Console.WriteLine("  AppendFormat:       {0}", sqlFormat);

            StringBuilder sqlInsert = new StringBuilder("Select EmpID from Employees");
            sqlInsert.Insert(12, ", Name");
            Console.WriteLine("  After Insert:       {0}", sqlInsert);

            StringBuilder sqlReplace = new StringBuilder("Select * from Employees where state='CA'");
            sqlReplace.Replace("CA", "TX");
            Console.WriteLine("  After Replace:      {0}", sqlReplace);

            // 3. Indexing Individual Characters (SG p. 3-40)
            Console.WriteLine("\n--- 3. Mutating Characters via Indexer ---");
            StringBuilder mutable = new StringBuilder("Hello world");
            for (int i = 0; i < mutable.Length; i++)
            {
                mutable[i] = char.ToUpper(mutable[i]);
            }
            Console.WriteLine("  Result: {0}", mutable);

            // 4. Performance Benchmark: string += vs. StringBuilder (CSV log generation)
            // Models Lab 3.1 (StopwatchTest) using a CSV log-line workload instead of "*" characters.
            Console.WriteLine("\n--- 4. Performance Benchmark: Building 5,000 CSV Log Lines ---");
            const int lineCount = 5000;

            Stopwatch sw = Stopwatch.StartNew();
            string concatCsv = "";
            for (int i = 1; i <= lineCount; i++)
            {
                concatCsv += i + ",INFO,Request processed\n";
            }
            sw.Stop();
            long concatMs = sw.ElapsedMilliseconds;

            sw.Restart();
            // Pre-sizing capacity avoids repeated intermediate buffer reallocations
            StringBuilder sbCsv = new StringBuilder(lineCount * 32);
            for (int i = 1; i <= lineCount; i++)
            {
                // [NET 10 NOTE]: StringBuilder.Append($"...") uses an interpolated string handler
                // in .NET 6–10 that writes directly into the buffer with zero intermediate string allocations!
                sbCsv.Append($"{i},INFO,Request processed\n");
            }
            string builtCsv = sbCsv.ToString();
            sw.Stop();
            long sbMs = sw.ElapsedMilliseconds;

            Console.WriteLine("  string (+=) length={0:N0} chars   | Elapsed: {1} ms", concatCsv.Length, concatMs);
            Console.WriteLine("  StringBuilder length={0:N0} chars | Elapsed: {1} ms", builtCsv.Length, sbMs);
            Console.WriteLine("  Outputs identical? {0}", concatCsv == builtCsv);
        }
    }
}
