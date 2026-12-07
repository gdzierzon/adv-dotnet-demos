using System.Runtime.Serialization;
using System.Text;
using System.Xml;

namespace DataContractsDemo;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Module 15 (§15-5): Defining Data Contracts & XML Serialization ===\n");

        // 1. Student Guide Employee DataContract (p. 15-29 & p. 15-31)
        EmployeeContract originalEmp = new EmployeeContract
        {
            EmployeeID = 1042,
            Name = "Jordan Avery",
            Pay = 98500.00,
            InternalReviewNotes = "CONFIDENTIAL — not marked [DataMember], so never transmitted!"
        };

        Console.WriteLine("1. EmployeeContract serialized via DataContractSerializer:");
        string empXml = SerializeToPrettyXml(originalEmp);
        Console.WriteLine(empXml);

        EmployeeContract roundTrippedEmp = DeserializeFromXml<EmployeeContract>(empXml);
        Console.WriteLine($"   After deserialization -> ID={roundTrippedEmp.EmployeeID}, Name={roundTrippedEmp.Name}, Pay={roundTrippedEmp.Pay:C}");
        Console.WriteLine($"   InternalReviewNotes after wire transfer: \"{roundTrippedEmp.InternalReviewNotes}\" (omitted because opt-in!)");

        // 2. ShipmentRecord with Name, Order, IsRequired, EmitDefaultValue, and [IgnoreDataMember]
        Console.WriteLine("\n2. ShipmentRecord with Name, Order, IsRequired, EmitDefaultValue=false, [IgnoreDataMember]:");
        ShipmentRecord shipment = new ShipmentRecord
        {
            TrackingNumber = "TRK-2026-88412",
            City = "Boston",
            WeightKg = 4.75m,
            SpecialHandlingCode = null, // EmitDefaultValue = false -> omitted when null
            InternalWarehouseBin = "AISLE-14-BIN-9",
            LocalCacheTimestamp = DateTime.UtcNow
        };

        string shipmentXml = SerializeToPrettyXml(shipment);
        Console.WriteLine(shipmentXml);

        ShipmentRecord restored = DeserializeFromXml<ShipmentRecord>(shipmentXml);
        Console.WriteLine($"   After deserialization -> Tracking={restored.TrackingNumber}, City={restored.City}, Weight={restored.WeightKg} kg");
        Console.WriteLine($"   InternalWarehouseBin after wire transfer: \"{restored.InternalWarehouseBin}\" (excluded)");
        Console.WriteLine($"   LocalCacheTimestamp after wire transfer : {restored.LocalCacheTimestamp:O} (default DateTime, excluded)");
    }

    private static string SerializeToPrettyXml<T>(T value)
    {
        DataContractSerializer serializer = new DataContractSerializer(typeof(T));
        StringBuilder sb = new StringBuilder();
        XmlWriterSettings settings = new XmlWriterSettings
        {
            Indent = true,
            OmitXmlDeclaration = false
        };

        using (XmlWriter writer = XmlWriter.Create(sb, settings))
        {
            serializer.WriteObject(writer, value);
        }

        return sb.ToString();
    }

    private static T DeserializeFromXml<T>(string xml)
    {
        DataContractSerializer serializer = new DataContractSerializer(typeof(T));
        using StringReader sr = new StringReader(xml);
        using XmlReader reader = XmlReader.Create(sr);
        return (T)(serializer.ReadObject(reader)
            ?? throw new SerializationException($"Failed to deserialize {typeof(T).Name}."));
    }
}
