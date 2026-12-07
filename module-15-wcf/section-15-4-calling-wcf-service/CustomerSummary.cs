using System.Runtime.Serialization;

namespace CustomerOrderClient;

/// <summary>
/// Client-side [DataContract] DTOs matching the SOAP XML schema exposed by CustomerOrderHost
/// (same contract Name and Namespace = "http://hott.demos/CustomerOrders").
/// Notice that the client has NO compile-time dependency on server-side CoreWCF packages!
/// </summary>
[DataContract(Name = "CustomerSummary", Namespace = "http://hott.demos/CustomerOrders")]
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
