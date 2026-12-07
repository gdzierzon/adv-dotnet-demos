using System.Diagnostics;
using System.Reflection;

namespace WorkingWithAttributes;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Module 14 (§14-1): Working with Built-in Attributes ===\n");

        // 1. [Obsolete] attribute demonstration
        Console.WriteLine("1. [Obsolete] attribute (Student Guide pp. 14-9 to 14-10):");
        CatalogItem item = new CatalogItem("KB-400", "Mechanical Keyboard", 129.99m);

        // Suppressing CS0618 only so this demo builds with 0 warnings;
        // remove the #pragma in class to show students the compiler warning live!
#pragma warning disable CS0618
        item.Reorder();
#pragma warning restore CS0618

        item.Reorder(25);

        // Inspecting the [Obsolete] metadata programmatically
        MethodInfo? legacyMethod = typeof(CatalogItem).GetMethod(nameof(CatalogItem.Reorder), Type.EmptyTypes);
        ObsoleteAttribute? obsoleteAttr = legacyMethod?.GetCustomAttribute<ObsoleteAttribute>();
        if (obsoleteAttr is not null)
        {
            Console.WriteLine($"  Reflected ObsoleteAttribute -> Message: \"{obsoleteAttr.Message}\", IsError: {obsoleteAttr.IsError}");
        }

        // 2. [Conditional] attribute demonstration
        Console.WriteLine("\n2. [Conditional] attribute:");
        TraceHelper.LogDiagnostic("DIAGNOSTIC_TRACE is defined in .csproj, so this call executes.");
        TraceHelper.LogDisabled("This call is stripped out at compile time.");
        Console.WriteLine("  (Notice LogDisabled produced no output because NEVER_DEFINED_SYMBOL is not defined.)");

        // 3. [DebuggerDisplay] attribute demonstration
        Console.WriteLine("\n3. [DebuggerDisplay] attribute:");
        DebuggerDisplayAttribute? dbgAttr = typeof(CatalogItem).GetCustomAttribute<DebuggerDisplayAttribute>();
        Console.WriteLine($"  DebuggerDisplay format on CatalogItem: \"{dbgAttr?.Value}\"");

        // 4. Assembly-level attributes
        Console.WriteLine("\n4. Assembly-level attributes ([assembly: ...]):");
        Assembly currentAsm = Assembly.GetExecutingAssembly();
        Console.WriteLine($"  Title     : {currentAsm.GetCustomAttribute<AssemblyTitleAttribute>()?.Title}");
        Console.WriteLine($"  Company   : {currentAsm.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company}");
        Console.WriteLine($"  Copyright : {currentAsm.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright}");

        foreach (AssemblyMetadataAttribute meta in currentAsm.GetCustomAttributes<AssemblyMetadataAttribute>())
        {
            Console.WriteLine($"  Metadata  : {meta.Key} = {meta.Value}");
        }
    }
}
