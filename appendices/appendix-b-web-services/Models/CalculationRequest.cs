namespace AppendixBWebServices.Models
{
    /// <summary>
    /// JSON request payload for POST /api/calculator/calculate.
    /// </summary>
    public sealed record CalculationRequest(string Operation, double X, double Y);
}
