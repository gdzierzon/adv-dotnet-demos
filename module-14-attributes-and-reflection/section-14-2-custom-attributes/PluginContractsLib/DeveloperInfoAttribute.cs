namespace PluginContractsLib;

/// <summary>
/// Custom attribute adapted directly from Student Guide §14-2 (pp. 14-12 to 14-17).
/// Demonstrates AttributeUsage, AttributeTargets bitflags, AllowMultiple = true,
/// positional (constructor) parameters, and named (public field/property) parameters.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class DeveloperInfoAttribute : Attribute
{
    private readonly string _developerName;

    // Named (optional) parameters
    public string Description { get; set; } = "n/a";
    public bool Tested { get; set; } = false;
    public string ReviewedDate { get; set; } = "unscheduled";

    // Positional (required) parameter
    public DeveloperInfoAttribute(string developerName)
    {
        _developerName = developerName;
    }

    public string DeveloperName => _developerName;
}
