using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace AppendixASerialization
{
    /// <summary>
    /// Mirrors the Student Guide's EmployeeList collection (Appendix A, pages A-19 to A-20)
    /// demonstrating XmlSerializer's requirement that custom collections implement IEnumerable
    /// and expose a public Add method.
    /// </summary>
    [XmlRoot("StaffDirectory")]
    public class EmployeeList : IEnumerable<Employee>
    {
        // [NET 10 NOTE]: Replaced the legacy non-generic ArrayList from the Student Guide
        // with strongly-typed List<Employee> for type safety and cleaner serialization.
        private readonly List<Employee> _staff = new List<Employee>();

        // XmlSerializer requires a public Add(...) method on custom IEnumerable collections.
        public void Add(Employee employee)
        {
            _staff.Add(employee);
        }

        public int Count => _staff.Count;

        public Employee this[int index] => _staff[index];

        public IEnumerator<Employee> GetEnumerator() => _staff.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
