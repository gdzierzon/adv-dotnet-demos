using System.Runtime.Serialization;

namespace DataContractsDemo;

/// <summary>
/// Demonstrates advanced [DataContract] / [DataMember] options:
/// custom XML element Name, Order, IsRequired, EmitDefaultValue, and [IgnoreDataMember].
/// </summary>
[DataContract(Name = "Shipment", Namespace = "http://hott.demos/Logistics")]
public class ShipmentRecord
{
    [DataMember(Order = 1, IsRequired = true)]
    public string TrackingNumber { get; set; } = string.Empty;

    [DataMember(Name = "DestinationCity", Order = 2, IsRequired = true)]
    public string City { get; set; } = string.Empty;

    [DataMember(Order = 3)]
    public decimal WeightKg { get; set; }

    // Omitted from XML if left at default (null)
    [DataMember(Order = 4, EmitDefaultValue = false)]
    public string? SpecialHandlingCode { get; set; }

    // Explicitly ignored (redundant when [DataContract] is present, but documents intent clearly)
    [IgnoreDataMember]
    public string InternalWarehouseBin { get; set; } = string.Empty;

    // Also omitted because [DataContract] is strictly opt-in
    public DateTime LocalCacheTimestamp { get; set; } = DateTime.UtcNow;
}
