namespace AppendixBWebServices.Models
{
    /// <summary>
    /// Mirrors the Student Guide's Employee user-defined type (Appendix B, page B-33).
    /// </summary>
    // [NET 10 NOTE]: Instead of XML serialization inside a SOAP envelope generated from WSDL,
    // ASP.NET Core Web API automatically serializes DTOs/records to JSON via System.Text.Json.
    public sealed record EmployeeDto(int Id, string Name, float Pay);
}
