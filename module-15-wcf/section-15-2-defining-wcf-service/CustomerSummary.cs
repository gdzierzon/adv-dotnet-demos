using System.Runtime.Serialization;

namespace OrderServiceContracts;

/// <summary>
/// Strongly typed DataContract DTO representing a customer summary
/// (replaces untyped DataSet/DataTable payloads in .NET 10 CoreWCF).
/// </summary>
[DataContract(Namespace = "http://hott.demos/CustomerOrders")]
public class CustomerSummary
{
    [DataMember(Order = 1)]
    public string CustomerId { get; set; } = string.Empty;

    [DataMember(Order = 2)]
    public string CompanyName { get; set; } = string.Empty;

    [DataMember(Order = 3)]
    public string ContactName { get; set; } = string.Empty;

    [DataMember(Order = 4)]
    public string City { get; set; } = string.Empty;

    [DataMember(Order = 5)]
    public string Country { get; set; } = string.Empty;
}
