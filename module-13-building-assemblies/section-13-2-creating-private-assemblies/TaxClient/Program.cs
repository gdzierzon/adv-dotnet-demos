using System.Reflection;
using TaxCalculatorLib;

namespace TaxClient;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Module 13 (§13-2): Consuming a Private Assembly ===\n");

        // SalesTaxCalculator is public in TaxCalculatorLib.dll.
        // Note: TaxRateTable is marked 'internal' in TaxCalculatorLib, so attempting to
        // reference TaxRateTable here would fail to compile (assembly-level encapsulation).
        SalesTaxCalculator calculator = new SalesTaxCalculator();

        Console.WriteLine("Supported states: " + string.Join(", ", calculator.GetSupportedStates()));
        Console.WriteLine();

        decimal subtotal = 149.99m;
        foreach (string state in new[] { "MA", "NY", "OR", "TX" })
        {
            TaxBreakdown result = calculator.Calculate(subtotal, state);
            Console.WriteLine(
                $"State: {result.StateCode} | Subtotal: {result.Subtotal,8:C} | " +
                $"Rate: {result.TaxRate,6:P2} | Tax: {result.TaxAmount,6:C} | Total: {result.Total,8:C}");
        }

        Console.WriteLine("\n--- Loaded Assembly Metadata (XCOPY / Private Deployment) ---");
        Assembly clientAsm = Assembly.GetExecutingAssembly();
        Assembly libAsm = typeof(SalesTaxCalculator).Assembly;

        PrintAssemblyInfo("Client Assembly", clientAsm);
        PrintAssemblyInfo("Private Library Assembly", libAsm);

        Console.WriteLine("\nReferenced assemblies recorded in TaxClient's manifest:");
        foreach (AssemblyName reference in clientAsm.GetReferencedAssemblies())
        {
            Console.WriteLine($"  - {reference.Name} (v{reference.Version})");
        }
    }

    private static void PrintAssemblyInfo(string label, Assembly asm)
    {
        AssemblyName name = asm.GetName();
        string directory = Path.GetDirectoryName(asm.Location) ?? "(unknown)";

        Console.WriteLine($"\n{label}:");
        Console.WriteLine($"  FullName : {name.FullName}");
        Console.WriteLine($"  Version  : {name.Version}");
        Console.WriteLine($"  Location : {asm.Location}");
        Console.WriteLine($"  Folder   : {directory}");
    }
}
