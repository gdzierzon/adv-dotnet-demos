namespace TaxCalculatorLib;

/// <summary>
/// Public facade exposed by the private assembly TaxCalculatorLib.dll.
/// </summary>
public class SalesTaxCalculator
{
    public TaxBreakdown Calculate(decimal subtotal, string stateCode)
    {
        if (subtotal < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(subtotal), "Subtotal cannot be negative.");
        }

        decimal rate = TaxRateTable.GetRate(stateCode);
        decimal tax = Math.Round(subtotal * rate, 2, MidpointRounding.AwayFromZero);
        return new TaxBreakdown(stateCode.Trim().ToUpperInvariant(), subtotal, rate, tax, subtotal + tax);
    }

    public IReadOnlyCollection<string> GetSupportedStates()
    {
        return TaxRateTable.GetStateCodes();
    }
}
