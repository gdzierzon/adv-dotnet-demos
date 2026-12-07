using System;

namespace ObjectMethodsDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("============================================================");
            Console.WriteLine("Module 2, Section 2-3: Working with Object Methods (.NET 10)");
            Console.WriteLine("============================================================");

            Employee e1 = new Employee(13, "Tyne", 70000);
            Employee e2 = new Employee(13, "Tyne", 70000);
            Employee e3 = new Employee(14, "Sharon", 70000);

            Console.WriteLine("\n--- 1. ToString() ---");
            Console.WriteLine("  e1.ToString() = {0}", e1.ToString());
            Console.WriteLine("  e3 (implicit) = {0}", e3);

            Console.WriteLine("\n--- 2. Equals() vs. object.ReferenceEquals() ---");
            Console.WriteLine("  e1.Equals(e2):               {0} (value equality via override)", e1.Equals(e2));
            Console.WriteLine("  e1.Equals(e3):               {0}", e1.Equals(e3));
            object? missing = null;
            Console.WriteLine("  e1.Equals(null):             {0} (safe null handling)", e1.Equals(missing));
            // Note: ReferenceEquals is a static method on System.Object (SG p. 2-70)
            Console.WriteLine("  object.ReferenceEquals(e1, e2): {0} (different heap instances)",
                object.ReferenceEquals(e1, e2));
            Console.WriteLine("  object.ReferenceEquals(e1, e1): {0} (same heap instance)",
                object.ReferenceEquals(e1, e1));

            Console.WriteLine("\n--- 3. GetHashCode() ---");
            Console.WriteLine("  e1.GetHashCode() = {0}", e1.GetHashCode());
            Console.WriteLine("  e2.GetHashCode() = {0} (matches e1 because e1.Equals(e2) is true)", e2.GetHashCode());
            Console.WriteLine("  e3.GetHashCode() = {0}", e3.GetHashCode());

            Console.WriteLine("\n--- 4. GetType() & MemberwiseClone() ---");
            Console.WriteLine("  e1.GetType().FullName = {0}", e1.GetType().FullName);
            Employee copy = e3.ShallowCopy();
            Console.WriteLine("  ShallowCopy equals e3?          {0}", copy.Equals(e3));
            Console.WriteLine("  ShallowCopy ReferenceEquals e3? {0}", object.ReferenceEquals(copy, e3));
        }
    }
}
