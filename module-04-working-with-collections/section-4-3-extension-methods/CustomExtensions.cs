using System;
using System.Collections.Generic;
using System.Globalization;

namespace ExtensionMethods
{
    // Extension methods must live in a non-generic static class, be public static,
    // and mark the first parameter with the 'this' modifier (SG p. 4-34).
    // Note: Intentionally omits IsEven/IsOdd/IsInList/Left/Right so Lab 4.2 (Extenders) remains fresh.
    public static class CustomExtensions
    {
        // From SG p. 4-34
        public static bool IsBetween(this int value, int min, int max)
        {
            return value >= min && value <= max;
        }

        // String extension methods
        public static int WordCount(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return 0;
            }
            return text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
        }

        public static string Truncate(this string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
            {
                return text;
            }
            if (maxLength <= 3)
            {
                return text.Substring(0, maxLength);
            }
            return text.Substring(0, maxLength - 3) + "...";
        }

        // Decimal extension methods
        public static string ToCurrency(this decimal amount, string cultureName = "en-US")
        {
            return amount.ToString("C", new CultureInfo(cultureName));
        }

        public static decimal ApplyDiscount(this decimal price, decimal percentOff)
        {
            return Math.Round(price * (1m - percentOff / 100m), 2);
        }

        // Generic IEnumerable<T> extension method (foreshadows how LINQ works in Module 9!)
        public static string ToDelimitedString<T>(this IEnumerable<T> items, string separator = ", ")
        {
            return string.Join(separator, items);
        }
    }
}
