namespace AppendixBWebServices.Models
{
    /// <summary>
    /// Modern JSON DTO replacement for the Student Guide's GetStores() DataSet example (page B-22).
    /// </summary>
    // [NET 10 NOTE]: Returning ADO.NET DataSet objects over web services is an anti-pattern in modern .NET
    // because DataSet is .NET-specific and verbose in XML/JSON. Return clean DTOs instead.
    public sealed record StoreDto(string StoreId, string StoreName, string City, string State);
}
