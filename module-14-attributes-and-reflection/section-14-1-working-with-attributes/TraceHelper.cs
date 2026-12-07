using System.Diagnostics;

namespace WorkingWithAttributes;

public static class TraceHelper
{
    // Calls to [Conditional] methods are omitted completely by the C# compiler unless
    // the specified compilation symbol is defined.
    [Conditional("DIAGNOSTIC_TRACE")]
    public static void LogDiagnostic(string message)
    {
        Console.WriteLine($"  [DIAGNOSTIC_TRACE] {DateTime.Now:HH:mm:ss} - {message}");
    }

    [Conditional("NEVER_DEFINED_SYMBOL")]
    public static void LogDisabled(string message)
    {
        Console.WriteLine($"  This line is never emitted into IL: {message}");
    }
}
