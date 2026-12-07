namespace Section9_2_ExtensionMethodsWithLinq
{
    /// <summary>
    /// Custom extension methods usable directly inside LINQ queries.
    /// (Student Guide p. 9-28)
    /// </summary>
    static class NumberExtensions
    {
        public static bool IsEven(this int value) => value % 2 == 0;
        public static bool IsDivisibleBy(this int value, int divisor) => divisor != 0 && value % divisor == 0;
    }
}
