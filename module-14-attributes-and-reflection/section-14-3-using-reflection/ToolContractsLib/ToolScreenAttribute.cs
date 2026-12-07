namespace ToolContractsLib;

/// <summary>
/// Marks a WinForms screen or tool class as discoverable via reflection.
/// Models the same custom-attribute contract pattern students build in Lab 14.1–14.3,
/// using a Utility / Diagnostics domain.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class ToolScreenAttribute : Attribute
{
    public string Title { get; }
    public string Category { get; set; } = "General";
    public string Description { get; set; } = string.Empty;

    public ToolScreenAttribute(string title)
    {
        Title = title;
    }
}
