namespace CalculationEngineDemo;

/// <summary>
/// Marks a method as an eligible late-bound calculation operation
/// (adapted from Student Guide §14-4 OperationAttribute, p. 14-45).
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class CalcMethodAttribute : Attribute
{
    public string Summary { get; }

    public CalcMethodAttribute(string summary)
    {
        Summary = summary;
    }
}
