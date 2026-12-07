namespace UnitConverterLib;

/// <summary>
/// Provides temperature, distance, and mass conversions.
/// Packaged as a versioned NuGet package (UnitConverterLib 1.2.0) to demonstrate
/// how .NET 10 shares libraries across applications without a Global Assembly Cache (GAC).
/// </summary>
public class UnitConverter
{
    private const double KilometersPerMile = 1.609344;
    private const double KilogramsPerPound = 0.45359237;

    /// <summary>Converts degrees Celsius to degrees Fahrenheit.</summary>
    public double CelsiusToFahrenheit(double celsius) => (celsius * 9.0 / 5.0) + 32.0;

    /// <summary>Converts degrees Fahrenheit to degrees Celsius.</summary>
    public double FahrenheitToCelsius(double fahrenheit) => (fahrenheit - 32.0) * 5.0 / 9.0;

    /// <summary>Converts miles to kilometers.</summary>
    public double MilesToKilometers(double miles) => miles * KilometersPerMile;

    /// <summary>Converts kilometers to miles.</summary>
    public double KilometersToMiles(double kilometers) => kilometers / KilometersPerMile;

    /// <summary>Converts pounds to kilograms.</summary>
    public double PoundsToKilograms(double pounds) => pounds * KilogramsPerPound;

    /// <summary>Converts kilograms to pounds.</summary>
    public double KilogramsToPounds(double kilograms) => kilograms / KilogramsPerPound;
}
