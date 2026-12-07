using System.Runtime.Serialization;

namespace OrderServiceContracts;

/// <summary>
/// Strongly typed DataContract DTO representing a customer order summary.
/// </summary>
[DataContract(Namespace = "http://hott.demos/CustomerOrders")]
public class OrderSummary
{
    [DataMember(Order = 1)]
    public int OrderId { get; set; }

    [DataMember(Order = 2)]
    public string CustomerId { get; set; } = string.Empty;

    [DataMember(Order = 3)]
    public DateTime OrderDate { get; set; }

    [DataMember(Order = 4)]
    public string ShipCity { get; set; } = string.Empty;

    [DataMember(Order = 5)]
    public decimal Freight { get; set; }

    [DataMember(Order = 6)]
    public decimal OrderTotal { get; set; }
}
