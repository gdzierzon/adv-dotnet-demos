using System.Collections.Generic;
using System.Runtime.Serialization;

namespace AppendixASerialization
{
    /// <summary>
    /// Demonstrates DataContractSerializer capabilities that XmlSerializer lacks:
    ///   1. Serializing private fields (via [DataMember])
    ///   2. Preserving circular object references (via IsReference = true)
    ///   3. Deserializing without requiring a public parameterless constructor.
    /// </summary>
    [DataContract(Name = "StaffMember", Namespace = "http://schemas.hott.com/advnet/appendixa", IsReference = true)]
    public class StaffMember
    {
        [DataMember(Order = 1)]
        public int EmpId { get; set; }

        [DataMember(Order = 2)]
        public string Name { get; set; }

        [DataMember(Order = 3)]
        public decimal Salary { get; set; }

        // Private field serialized automatically because it carries [DataMember].
        [DataMember(Name = "BadgeCode", Order = 4)]
        private string _internalBadgeCode;

        // Circular reference: Manager -> DirectReports -> Manager.
        [DataMember(Order = 5)]
        public StaffMember? Manager { get; set; }

        [DataMember(Order = 6)]
        public List<StaffMember> DirectReports { get; set; } = new List<StaffMember>();

        // Not marked with [DataMember] -> excluded from serialization automatically.
        public string TransientSessionTag { get; set; } = "InMemoryOnly";

        public StaffMember(int empId, string name, decimal salary, string badgeCode)
        {
            EmpId = empId;
            Name = name;
            Salary = salary;
            _internalBadgeCode = badgeCode;
        }

        public string GetBadgeCode() => _internalBadgeCode;

        public override string ToString()
        {
            string managerName = Manager?.Name ?? "(none)";
            return $"[{EmpId}] {Name} | Salary: {Salary:C} | Private Badge: {_internalBadgeCode} | Manager: {managerName}";
        }
    }
}
