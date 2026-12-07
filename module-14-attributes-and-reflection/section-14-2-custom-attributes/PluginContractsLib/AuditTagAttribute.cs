namespace PluginContractsLib;

/// <summary>
/// Additional custom attribute showing single-use restriction (AllowMultiple = false by default)
/// restricted to classes and properties.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false)]
public sealed class AuditTagAttribute : Attribute
{
    public string Category { get; }
    public int RetentionDays { get; set; } = 90;

    public AuditTagAttribute(string category)
    {
        Category = category;
    }
}
