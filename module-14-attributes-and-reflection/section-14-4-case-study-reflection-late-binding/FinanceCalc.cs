namespace CalculationEngineDemo;

/// <summary>
/// Answers Student Guide §14-4 Thought Question #2 (pp. 14-59 to 14-61):
/// adding a new [CalcCategory] class automatically plugs into the reflection engine
/// with zero changes to the discovery/invocation code!
/// </summary>
[CalcCategory("Finance")]
public class FinanceCalc
{
    [CalcMethod("Computes simple interest (principal * annualRate * years)")]
    public double SimpleInterest(double principal, double annualRate, double years)
    {
        return principal * annualRate * years;
    }

    [CalcMethod("Computes compound future value (principal * (1 + annualRate)^years)")]
    public double CompoundFutureValue(double principal, double annualRate, double years)
    {
        return principal * Math.Pow(1.0 + annualRate, years);
    }
}
