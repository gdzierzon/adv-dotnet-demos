namespace AppendixBWebServices.Models
{
    /// <summary>
    /// JSON response payload for calculator operations (replaces raw SOAP XML scalar response).
    /// </summary>
    public sealed record CalculationResult(string Operation, double X, double Y, double Result);
}
