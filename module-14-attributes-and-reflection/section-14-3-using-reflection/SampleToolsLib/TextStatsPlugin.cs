using ToolContractsLib;

namespace SampleToolsLib;

/// <summary>
/// Console-runnable reflection plugin that inspects word and character statistics.
/// Also exposes a multi-parameter method and a private field so ReflectionHostConsole
/// can demonstrate BindingFlags.NonPublic, MethodInfo.Invoke, and C# dynamic late binding.
/// </summary>
public class TextStatsPlugin : IToolPlugin
{
    private int _invocationCount;

    public string Name => "Text Statistics";
    public string Description => "Counts characters, words, and unique tokens in a string.";

    public string Run(string input)
    {
        _invocationCount++;
        return AnalyzeWords(input, caseSensitive: false);
    }

    public string AnalyzeWords(string text, bool caseSensitive)
    {
        string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        StringComparer comparer = caseSensitive ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase;
        int uniqueCount = words.Distinct(comparer).Count();
        return $"Chars={text.Length}, Words={words.Length}, Unique({(caseSensitive ? "CS" : "CI")})={uniqueCount}, Runs={_invocationCount}";
    }
}
