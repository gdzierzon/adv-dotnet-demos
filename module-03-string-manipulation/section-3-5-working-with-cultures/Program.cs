using System;
using System.Globalization;
using System.Text;
using System.Threading;

namespace WorkingWithCultures
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("============================================================");
            Console.WriteLine("Module 3, Section 3-5: Working with Cultures (.NET 10)");
            Console.WriteLine("============================================================");

            // 1. Current Thread Culture & Enumerating Supported Cultures (SG p. 3-42 to 3-43)
            Console.WriteLine("\n--- 1. Current Culture & Supported Specific Cultures ---");
            CultureInfo current = Thread.CurrentThread.CurrentCulture;
            Console.WriteLine("  Current Thread Culture: {0} ({1})", current.Name, current.DisplayName);
            Console.WriteLine();

            CultureInfo[] specificCultures = CultureInfo.GetCultures(CultureTypes.SpecificCultures);
            Console.WriteLine("  Total SpecificCultures available in .NET 10: {0}", specificCultures.Length);
            Console.WriteLine("  Sample (first 5):");
            for (int i = 0; i < Math.Min(5, specificCultures.Length); i++)
            {
                Console.WriteLine("    {0,-12} --- {1}", specificCultures[i].Name, specificCultures[i].DisplayName);
            }

            // 2. Inspecting NumberFormatInfo & DateTimeFormatInfo (SG p. 3-46)
            Console.WriteLine("\n--- 2. Inspecting NumberFormatInfo & DateTimeFormatInfo (en-US) ---");
            CultureInfo enUS = new CultureInfo("en-US");
            NumberFormatInfo nf = enUS.NumberFormat;
            Console.WriteLine("  Number Group Separator:   '{0}'", nf.NumberGroupSeparator);
            Console.WriteLine("  Number Decimal Separator: '{0}'", nf.NumberDecimalSeparator);
            Console.WriteLine("  Currency Symbol:          '{0}' (Digits: {1})", nf.CurrencySymbol, nf.CurrencyDecimalDigits);

            DateTimeFormatInfo df = enUS.DateTimeFormat;
            Console.WriteLine("  First 6 Months: {0}", string.Join(", ", df.MonthNames[0..6]));
            Console.WriteLine("  Day Names:      {0}", string.Join(", ", df.DayNames));

            // 3. Parsing Culture-Specific Strings using IFormatProvider (SG p. 3-49)
            Console.WriteLine("\n--- 3. Parsing German ('de-DE') Number & Date Strings ---");
            CultureInfo deDE = new CultureInfo("de-DE");

            string germanNumber = "12.456,00";
            decimal parsedAmount = decimal.Parse(germanNumber, deDE.NumberFormat);
            //parsedAmount = decimal.Parse(germanNumber); // exception
            Console.WriteLine("  Parsed \"{0}\" (de-DE) -> decimal value {1}",
                germanNumber, parsedAmount.ToString("N2", CultureInfo.InvariantCulture));

            string germanDate = "Samstag, 16. April 2005";
            DateTime parsedDate = DateTime.Parse(germanDate, deDE.DateTimeFormat);
            Console.WriteLine("  Parsed \"{0}\" (de-DE) -> ISO date {1:yyyy-MM-dd}", germanDate, parsedDate);

            // 4. Formatting Numbers & Dates Across Multiple Cultures (SG p. 3-51 to 3-52)
            // Uses en-US, de-DE, fr-FR, ja-JP (distinct from Lab 3.2's es-ES/ru-RU conversion exercise)
            Console.WriteLine("\n--- 4. Formatting Values Across Cultures ---");
            decimal invoiceAmount = 12456.75m;
            DateTime eventDate = new DateTime(1990, 5, 20);
            string[] cultureNames = { "en-US", "de-DE", "fr-FR", "ja-JP" };

            foreach (string code in cultureNames)
            {
                CultureInfo ci = new CultureInfo(code);
                string formattedAmt = invoiceAmount.ToString("C", ci.NumberFormat);
                string formattedDate = eventDate.ToString("D", ci.DateTimeFormat);
                Console.WriteLine("  [{0}] Amount: {1,-16} | Long Date: {2}", code, formattedAmt, formattedDate);
            }

            // [NET 10 NOTE]: On .NET 5–10 across Windows, macOS, and Linux, globalization data comes
            // from ICU (International Components for Unicode) by default rather than legacy Windows NLS.
            // Minor spacing/separator differences (such as narrow non-breaking space in fr-FR) are normal.
            Console.WriteLine("\n  [NET 10 NOTE]: .NET 10 uses ICU globalization data consistently across OSes.");
        }
    }
}
