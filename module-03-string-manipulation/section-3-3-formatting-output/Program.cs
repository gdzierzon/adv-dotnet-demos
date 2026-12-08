using System;
using System.Globalization;
using System.IO;

namespace FormattingOutput
{
    class Program
    {
        static void Main(string[] args)
        {
            // Pin thread culture to en-US so standard specifiers match the SG reference tables on any OS
            CultureInfo.CurrentCulture = new CultureInfo("en-US");

            Console.WriteLine("============================================================");
            Console.WriteLine("Module 3, Section 3-3: Formatting Output (.NET 10)");
            Console.WriteLine("============================================================");

            // 1. Composite Formatting & Field Width Alignment (SG p. 3-22 to 3-23)
            Console.WriteLine("\n--- 1. Composite Formatting & Alignment ---");
            string name = "Zack";
            float pay = 32750.00f;
            Console.WriteLine("  Basic:     {0}", string.Format("{0} earns {1}", name, pay));
            Console.WriteLine("  Aligned:   {0}", string.Format("{0,-10} earns {1,12}", name, pay));

            // [NET 10 NOTE]: Modern C# string interpolation ($"...") supports the exact same
            // alignment and format specifiers as string.Format, with compile-time checking.
            Console.WriteLine($"  Interp:    {name,-10} earns {pay,12:C}");

            // 2. Standard Numeric Format Specifiers (SG p. 3-24 to 3-25)
            Console.WriteLine("\n--- 2. Standard Numeric Format Specifiers ---");
            Console.WriteLine("  Currency (C):    {0:C}", 1265.761);
            Console.WriteLine("  Decimal (D5):    {0:D5}", 123);
            Console.WriteLine("  Scientific (E6): {0:E6}", 12.456);
            Console.WriteLine("  General (G):     {0:G}", 0.0000056);
            Console.WriteLine("  Fixed (F2):      {0:F2}", 1265.761);
            Console.WriteLine("  Number (N2):     {0:N2}", 1265.761);
            Console.WriteLine("  Percent (P):     {0:P}", 0.7216);
            Console.WriteLine("  Round-trip (R):  {0:R}", Math.PI);
            Console.WriteLine("  Hex (X):         {0:X}", 31);

            // 3. Custom Numeric Format Specifiers & 3-Section Format (SG p. 3-26 to 3-27)
            Console.WriteLine("\n--- 3. Custom Numeric Formats ---");
            string customer = "Brittany";
            decimal amtDue = 2371.50m;
            Console.WriteLine("  {0} owes ${1:#,##0.00}", customer, amtDue);
            amtDue -= 3000m;
            Console.WriteLine("  {0}'s balance is ${1:#,##0.00;(#,##0.00);0.00}", customer, amtDue);
            Console.WriteLine("  Zero with 3-section format: {0:#,##0.00;(#,##0.00);n/a}", 0m);
            Console.WriteLine("  Leading zero vs optional:   {0:#,##0.00} vs {0:#,###.00}", 0.761);

            // 4. Tabular Report Written to Console & File via StreamWriter (SG p. 3-28)
            Console.WriteLine("\n--- 4. Tabular Output (Width + Format Specifiers) ---");
            string[] names = { "Zachary", "Brandon", "Jason", "Cameron" };
            float[] salaries = { 39000f, 24000f, 75000f, 39000f };

            string outPath = Path.Combine(AppContext.BaseDirectory, "salary_report.txt");
            using (StreamWriter outFile = new StreamWriter(outPath))
            {
                outFile.WriteLine("{0,-10} {1,10}", "Name", "Pay");
                for (int i = 0; i < names.Length; i++)
                {
                    outFile.WriteLine("{0,-10} {1,10:N2}", names[i], salaries[i]);
                }
            }

            Console.WriteLine("  Written to {0}:", Path.GetFileName(outPath));
            foreach (string line in File.ReadAllLines(outPath))
            {
                Console.WriteLine("    {0}", line);
            }

            // 5. Standard & Custom DateTime Formats + ToString Overrides (SG p. 3-29 to 3-31)
            Console.WriteLine("\n--- 5. Standard & Custom DateTime Formats ---");
            DateTime sampleDate = new DateTime(2005, 4, 16, 17, 5, 36);
            Console.WriteLine("  Short date (d):      {0:d}", sampleDate);
            Console.WriteLine("  Long date (D):       {0:D}", sampleDate);
            Console.WriteLine("  Short time (t):      {0:t}", sampleDate);
            Console.WriteLine("  Long time (T):       {0:T}", sampleDate);
            Console.WriteLine("  General (G):         {0:G}", sampleDate);
            Console.WriteLine("  Sortable ISO (s):    {0:s}", sampleDate);

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();

            DateTime birthday = new DateTime(1963, 2, 9);
            Console.WriteLine("  Custom dd-MMMM-yy:   {0}", birthday.ToString("dd-MMMM-yy"));
            var message = String.Format("  Custom dd-MMMM-yy:   {0:dd-MMMM-yy}", birthday);

            Console.WriteLine($" Custom Number:   {1234:N2}");
            Console.WriteLine($" Custom Date:   {birthday:MMM, d yy}");


            Console.WriteLine();

            Console.WriteLine("  Custom MMM d, yyyy:  {0}", birthday.ToString("MMM d, yyyy"));
            Console.WriteLine("  pay.ToString(\"C\"):   {0}", pay.ToString("C"));
        }
    }
}
