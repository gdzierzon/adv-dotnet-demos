using System;

namespace ObjectMethodsDemo
{
    // Adapted directly from SG p. 2-69 to 2-70
    class Employee
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public float Pay { get; set; }

        public Employee(int id, string name, float pay)
        {
            ID = id;
            Name = name;
            Pay = pay;
        }

        public override string ToString()
        {
            return string.Format("[{0}] {1} Pay: {2:C}", ID, Name, Pay);
        }

        // [NET 10 NOTE]: In .NET 10 with <Nullable>enable</Nullable>, Object.Equals has the signature
        // 'public virtual bool Equals(object? obj)'. Omitting '?' causes warning CS8765.
        // Using pattern matching 'rhs is Employee e' also safely returns false if rhs is null or another type.
        public override bool Equals(object? rhs)
        {
            if (rhs is not Employee e)
            {
                return false;
            }

            return (ID == e.ID) &&
                   (Name == e.Name) &&
                   (Pay == e.Pay);
        }

        public override int GetHashCode()
        {
            // [NET 10 NOTE]: HashCode.Combine (introduced in .NET Core 2.1+) produces well-distributed
            // hash codes consistent with Equals() across multiple fields.
            return HashCode.Combine(ID, Name, Pay);
        }

        // Demonstrates protected Object.MemberwiseClone() (SG p. 2-67)
        public Employee ShallowCopy()
        {
            return (Employee)this.MemberwiseClone();
        }
    }
}
