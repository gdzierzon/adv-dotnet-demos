using System.Reflection;
using UnitConverterLib;

namespace UnitConverterClient;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Module 13 (§13-3): Consuming a Shared NuGet Package ===\n");

        UnitConverter converter = new UnitConverter();

        Console.WriteLine($"25.0 °C  -> {converter.CelsiusToFahrenheit(25.0):F2} °F");
        Console.WriteLine($"68.0 °F  -> {converter.FahrenheitToCelsius(68.0):F2} °C");
        Console.WriteLine($"26.2 mi  -> {converter.MilesToKilometers(26.2):F2} km");
        Console.WriteLine($"10.0 km  -> {converter.KilometersToMiles(10.0):F2} mi");
        Console.WriteLine($"150.0 lb -> {converter.PoundsToKilograms(150.0):F2} kg");
        Console.WriteLine($"70.0 kg  -> {converter.KilogramsToPounds(70.0):F2} lb");

        Console.WriteLine("\n--- Shared Package Assembly Metadata ---");
        Assembly sharedAsm = typeof(UnitConverter).Assembly;
        AssemblyName asmName = sharedAsm.GetName();
        AssemblyInformationalVersionAttribute? infoVer =
            sharedAsm.GetCustomAttribute<AssemblyInformationalVersionAttribute>();

        Console.WriteLine($"Assembly Name         : {asmName.Name}");
        Console.WriteLine($"Assembly Version      : {asmName.Version}");
        Console.WriteLine($"Informational Version : {infoVer?.InformationalVersion ?? "(none)"}");
        Console.WriteLine($"Runtime Location      : {sharedAsm.Location}");
        Console.WriteLine();
        Console.WriteLine("Note: In .NET 10, shared libraries are distributed as versioned NuGet");
        Console.WriteLine("packages (.nupkg) rather than installed into a machine-wide GAC.");
    }
}
