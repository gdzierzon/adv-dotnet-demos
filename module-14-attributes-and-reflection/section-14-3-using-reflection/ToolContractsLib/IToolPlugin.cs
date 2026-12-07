namespace ToolContractsLib;

/// <summary>
/// Contract for console-runnable utility plugins discovered and instantiated via reflection.
/// </summary>
public interface IToolPlugin
{
    string Name { get; }
    string Description { get; }
    string Run(string input);
}
