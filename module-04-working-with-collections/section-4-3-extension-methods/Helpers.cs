using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ExtensionMethods
{
    public static class Helpers
    {
        // From SG p. 4-34
        public static bool IsBetween(int value, int min, int max)
        {
            return value >= min && value <= max;
        }

        // String extension methods
        public static int WordCount(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return 0;
            }
            return text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
        }

        public static string Truncate(string text, int maxLength)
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
        public static string ToCurrency(decimal amount, string cultureName = "en-US")
        {
            var culture = new CultureInfo(cultureName);
            return amount.ToString("C", culture);
        }

        public static decimal ApplyDiscount(decimal price, decimal percentOff)
        {
            return Math.Round(price * (1m - percentOff / 100m), 2);
        }

        // Generic IEnumerable<T> extension method (foreshadows how LINQ works in Module 9!)
        public static string ToDelimitedString<T>(IEnumerable<T> items, string separator = ", ")
        {
            return string.Join(separator, items);
        }
    }
}
