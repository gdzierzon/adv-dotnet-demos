namespace CalculationEngineDemo;

/// <summary>
/// Marks a class as an eligible calculation category for the reflection engine
/// (adapted from Student Guide §14-4 CalculationClassAttribute, p. 14-45).
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class CalcCategoryAttribute : Attribute
{
    public string DisplayName { get; }

    public CalcCategoryAttribute(string displayName)
    {
        DisplayName = displayName;
    }
}
