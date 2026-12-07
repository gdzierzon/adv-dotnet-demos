namespace TaxCalculatorLib;

/// <summary>
/// Internal lookup helper demonstrating assembly scope (Student Guide §13-1, p. 13-11).
/// Because this class is marked <c>internal</c>, code inside TaxCalculatorLib can use it,
/// while external assemblies such as TaxClient cannot see or instantiate it.
/// </summary>
internal static class TaxRateTable
{
    private static readonly Dictionary<string, decimal> StateRates =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["CA"] = 0.0725m,
            ["MA"] = 0.0625m,
            ["NY"] = 0.0800m,
            ["OR"] = 0.0000m,
            ["TX"] = 0.0625m,
            ["WA"] = 0.0650m
        };

    internal static decimal GetRate(string stateCode)
    {
        if (StateRates.TryGetValue(stateCode.Trim(), out decimal rate))
        {
            return rate;
        }

        throw new ArgumentException($"Unsupported state code '{stateCode}'.", nameof(stateCode));
    }

    internal static IReadOnlyCollection<string> GetStateCodes() => StateRates.Keys;
}
