using System;
using System.Text.RegularExpressions;

namespace RegularExpressions
{
    partial class Program
    {
        // [NET 10 NOTE]: .NET 7–10 introduces compile-time Regex source generators via [GeneratedRegex].
        // They emit optimized C# state machines at build time with zero runtime regex parsing overhead
        // and support an explicit matchTimeoutMilliseconds to guard against ReDoS backtracking.
        [GeneratedRegex(@"^\d{5}(-\d{4})?$", RegexOptions.None, matchTimeoutMilliseconds: 500)]
        private static partial Regex UsZipCodeRegex();

        static void Main(string[] args)
        {
            Console.WriteLine("============================================================");
            Console.WriteLine("Module 3, Section 3-6: Regular Expressions (.NET 10)");
            Console.WriteLine("============================================================");


            // 1. Validating Input with Regex.IsMatch (SG p. 3-54, 3-59, 3-62)
            Console.WriteLine("\n--- 1. Validation with Regex.IsMatch (SSN, ZIP, Email) ---");
            string[] ssnSamples = { "123-45-6789", "12-345-6789", "ABC-45-6789" };
            foreach (string s in ssnSamples)
            {
                Console.WriteLine("  IsSSN(\"{0}\") => {1}", s, IsSSN(s));
            }

            Console.WriteLine();

            string[] zipSamples = { "75229", "75229-1234", "TX75229", "7522" };
            foreach (string z in zipSamples)
            {
                Console.WriteLine("  UsZipCodeRegex.IsMatch(\"{0}\") => {1}", z, UsZipCodeRegex().IsMatch(z));
            }

            Console.WriteLine();

            // Always prefer passing a match timeout when constructing dynamic Regex instances in .NET 10
            Regex emailRegex = new Regex(
                @"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$",
                RegexOptions.None,
                TimeSpan.FromMilliseconds(500));
            string[] emailSamples = { "dev.team@contoso.com", "invalid-email@", "user@sub.domain.org" };
            foreach (string email in emailSamples)
            {
                Console.WriteLine("  IsEmail(\"{0}\") => {1}", email, emailRegex.IsMatch(email));
            }

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();

            // 2. Regex.Replace (SG p. 3-63)
            Console.WriteLine("\n--- 2. Regex.Replace (Expanding State Abbreviation) ---");
            string address = "Dallas, TX    75229";
            string expanded = Regex.Replace(address, @"TX\s+", "Texas ");
            Console.WriteLine("  Before: \"{0}\"", address);
            Console.WriteLine("  After:  \"{0}\"", expanded);


            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();

            // 3. Back References with Regex.Replace (SG p. 3-64)
            Console.WriteLine("\n--- 3. Back References ($1, $2, $3) for Phone Formatting ---");
            string rawPhone = "8004130939";
            string formattedPhone = Regex.Replace(rawPhone, @"(\d{3})(\d{3})(\d{4})", "($1) $2-$3");
            Console.WriteLine("  \"{0}\" -> \"{1}\"", rawPhone, formattedPhone);


            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();

            // 4. Regex.Split (SG p. 3-65)
            Console.WriteLine("\n--- 4. Regex.Split (Comma + Variable Whitespace) ---");
            string phrase = "Lynn,  Brenda, Paul,   Jennie";
            string[] names = Regex.Split(phrase, @",\s+");
            for (int i = 0; i < names.Length; i++)
            {
                Console.WriteLine("  {0}: {1}", i, names[i]);
            }


            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();

            // 5. MatchCollection with Regex.Matches (SG p. 3-66)
            Console.WriteLine("\n--- 5. MatchCollection (Finding Words Containing 'ain') ---");
            string rhyme = "The rain in Spain stays mainly on the plain";
            Regex ainRegex = new Regex(@"\w+ain", RegexOptions.None, TimeSpan.FromMilliseconds(500));
            MatchCollection results = ainRegex.Matches(rhyme);
            Console.WriteLine("  Sentence: \"{0}\"", rhyme);
            foreach (Match item in results)
            {
                Console.WriteLine("    Match: \"{0}\" (at index {1})", item.Value, item.Index);
            }
        }


        // Adapted directly from SG p. 3-62
        public static bool IsSSN(string input)
        {
            Regex r = new Regex(@"^\d{3}-\d{2}-\d{4}$", RegexOptions.None, TimeSpan.FromMilliseconds(500));
            return r.IsMatch(input);
        }
    }
}
