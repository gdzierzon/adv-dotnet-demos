using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace AppendixASerialization
{
    /// <summary>
    /// Mirrors the Student Guide's Employee class (Appendix A, pages A-6 through A-21),
    /// enhanced with modern System.Text.Json attributes.
    /// </summary>
    // [NET 10 NOTE]: [Serializable] is NO LONGER required for System.Text.Json or XmlSerializer.
    // BinaryFormatter (which required [Serializable]) was permanently removed in .NET 9+ (SYSLIB0011).
    public class Employee
    {
        [JsonPropertyName("employeeId")]
        [XmlAttribute("id")]
        public int EmpId { get; set; }

        [JsonPropertyName("fullName")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("hourlyPay")]
        public float Pay { get; set; }

        // [NET 10 NOTE]: Use [JsonIgnore] / [XmlIgnore] instead of [NonSerialized]
        // to exclude computed or sensitive properties from serialization.
        [JsonIgnore]
        [XmlIgnore]
        public string InternalAuditNote { get; set; } = "Do not serialize";

        // Default parameterless constructor is required by XmlSerializer.
        public Employee()
        {
        }

        public Employee(int id, string name, float pay = 6.00f)
        {
            EmpId = id;
            Name = name;
            Pay = pay;
        }

        public override string ToString()
        {
            return $"[{EmpId}] {Name} Pay: {Pay:C}";
        }
    }
}
