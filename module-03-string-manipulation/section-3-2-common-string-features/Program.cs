using System;
using System.Globalization;

namespace CommonStringFeatures
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("============================================================");
            Console.WriteLine("Module 3, Section 3-2: Common String Features (.NET 10)");
            Console.WriteLine("============================================================");

            // 1. Length, Chars indexer, string.Empty (SG p. 3-8)
            Console.WriteLine("\n--- 1. Properties & Fields (Length, Indexer, Empty) ---");
            string word = "Hello world";
            Console.Write("  \"{0}\" (Length={1}) chars: ", word, word.Length);
            for (int i = 0; i < word.Length; i++)
            {
                Console.Write("[{0}]", word[i]);
            }
            Console.WriteLine();
            word = string.Empty;
            Console.WriteLine("  After setting string.Empty -> Length = {0}", word.Length);

            // 2. Comparing Strings (SG p. 3-9 to 3-11)
            Console.WriteLine("\n--- 2. Comparing Strings ---");
            string a = "hello", b = "Hello";
            Console.WriteLine("  \"hello\" == \"Hello\" (case-sensitive):         {0}", a == b);
            Console.WriteLine("  string.Compare(\"Mark\", \"MARK\", true) == 0:   {0}",
                string.Compare("Mark", "MARK", ignoreCase: true) == 0);
            Console.WriteLine("  string.Compare(\"Ezra\", \"Ian\") < 0:           {0}",
                string.Compare("Ezra", "Ian", StringComparison.CurrentCulture) < 0);
            Console.WriteLine("  string.CompareOrdinal(\"Siddalee\", \"Elisha\"): {0}",
                string.CompareOrdinal("Siddalee", "Elisha"));

            // 3. Searching within Strings (SG p. 3-12 to 3-13)
            Console.WriteLine("\n--- 3. Searching within Strings (Part Numbers & Street Addresses) ---");
            string partNum = "PS-127:86:32";
            Console.WriteLine("  Part: \"{0}\"", partNum);
            Console.WriteLine("    StartsWith(\"PS-\"): {0}, EndsWith(\":32\"): {1}",
                partNum.StartsWith("PS-"), partNum.EndsWith(":32"));
            Console.WriteLine("    IndexOf('-'): {0}, LastIndexOf(':'): {1}, IndexOfAny('-', ':'): {2}",
                partNum.IndexOf('-'), partNum.LastIndexOf(':'), partNum.IndexOfAny(new[] { '-', ':' }));

            string address = "3329 Goldleaf Court";
            int spaceIndex = address.IndexOf(' ');
            string streetNum = address.Substring(0, spaceIndex);
            string streetName = address.Substring(spaceIndex + 1);
            Console.WriteLine("  Address \"{0}\" -> Number: \"{1}\", Street: \"{2}\"",
                address, streetNum, streetName);

            // 4. Manipulating Strings (SG p. 3-14 to 3-17)
            Console.WriteLine("\n--- 4. Manipulating Strings (Insert, Replace, Trim, Pad, Split, Join) ---");
            string s = "Hello World!";
            s = s.ToUpper();
            char lowered = char.ToLower(s[8]); // 'r'
            Console.WriteLine("  ToUpper: \"{0}\", char.ToLower(s[8]): '{1}'", s, lowered);

            string title = "The Big Bird";
            title = title.Insert(8, "Red ");
            title = title.Replace("Bird", "Sun");
            Console.WriteLine("  Insert + Replace: \"{0}\"", title);

            string rawCity = "   Dallas   ";
            string paddedCity = rawCity.Trim().PadLeft(15, '*');
            Console.WriteLine("  Trim + PadLeft(15, '*'): \"{0}\"", paddedCity);

            string csvCities = "Seattle,Denver,Dallas,Boston";
            string[] tokens = csvCities.Split(',');
            Console.WriteLine("  Split tokens: {0}", string.Join(" | ", tokens));
            string sqlList = string.Concat("'", string.Join("','", tokens), "'");
            Console.WriteLine("  Join + Concat for SQL IN list: {0}", sqlList);

            // 5. Parsing Numeric & DateTime Data with NumberStyles (SG p. 3-18 to 3-20)
            Console.WriteLine("\n--- 5. Parsing Numbers (NumberStyles) & DateTime ---");
            CultureInfo enUS = new CultureInfo("en-US");

            float f1 = float.Parse("12345.45", NumberStyles.Float, enUS);
            float f2 = float.Parse("$12,345.56",
                NumberStyles.AllowThousands | NumberStyles.AllowCurrencySymbol | NumberStyles.AllowDecimalPoint,
                enUS);
            decimal d3 = decimal.Parse("$12,345.66", NumberStyles.Currency, enUS);
            Console.WriteLine("  Parsed Float: {0:N2} | Flags: {1:N2} | Currency: {2:C}", f1, f2, d3);

            string dateText = "April 16, 2005";
            DateTime dt1 = Convert.ToDateTime(dateText, enUS);
            DateTime dt2 = DateTime.Parse(dateText, enUS);
            Console.WriteLine("  Parsed DateTime: Convert={0:yyyy-MM-dd}, Parse={1:yyyy-MM-dd}", dt1, dt2);
        }
    }
}
