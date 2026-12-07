using System;
using System.Text;

namespace WorkingWithStrings
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("============================================================");
            Console.WriteLine("Module 3, Section 3-1: Working with Strings (.NET 10)");
            Console.WriteLine("============================================================");

            // 1. Immutability of System.String (SG p. 3-4)
            Console.WriteLine("\n--- 1. String Immutability ---");
            string s1 = "Hello";
            string originalRef = s1;

            s1 += " ";
            s1 += "World";
            s1 += "!";
            // 4 separate string objects were created; originalRef still points to "Hello"
            Console.WriteLine("  originalRef = \"{0}\"", originalRef);
            Console.WriteLine("  s1          = \"{0}\"", s1);
            Console.WriteLine("  Same heap object? {0}", object.ReferenceEquals(originalRef, s1));

            // 2. Escape Sequences & Verbatim String Literals (SG p. 3-5)
            Console.WriteLine("\n--- 2. String Literals & Escape Sequences ---");
            string a = "Quoted string literal";
            string b = "Hello\n\tWorld";
            string d = "c:\\Docs\\Source\\b.txt";
            string e = @"c:\Docs\Source\a.txt"; // Verbatim literal suppresses escape processing
            string f = "Big Tex says \"Howdy!\"";

            Console.WriteLine("  a: {0}", a);
            Console.WriteLine("  b (with \\n and \\t):\n{0}", b);
            Console.WriteLine("  d (escaped):  {0}", d);
            Console.WriteLine("  e (verbatim): {0}", e);
            Console.WriteLine("  f (quotes):   {0}", f);

            // 3. Modern .NET 10 String Features & Encoding Note
            Console.WriteLine("\n--- 3. [NET 10 NOTES] Raw String Literals & Encoding.Default ---");

            // [NET 10 NOTE]: C# 11+ / .NET 10 supports raw string literals ("""..."""),
            // eliminating the need to double-escape quotes or backslashes in JSON/XML/paths.
            string rawJson = """
                { "course": "Advanced .NET", "path": "C:\Docs\Source\a.txt" }
                """;
            Console.WriteLine("  Raw string literal: {0}", rawJson);

            // [NET 10 NOTE]: On .NET Framework 4.x, Encoding.Default returned the OS ANSI code page
            // (e.g., Windows-1252). In .NET Core / .NET 5–10, Encoding.Default is ALWAYS UTF-8!
            Console.WriteLine("  Encoding.Default in .NET 10: {0} ({1})",
                Encoding.Default.EncodingName, Encoding.Default.WebName);
        }
    }
}
