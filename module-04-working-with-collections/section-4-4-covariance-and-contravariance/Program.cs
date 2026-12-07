using System;
using System.Collections.Generic;
using System.Linq;

namespace CovarianceAndContravariance
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=====================================================================");
            Console.WriteLine("Module 4, Section 4-4: Covariance and Contravariance (.NET 10)");
            Console.WriteLine("=====================================================================");

            // 1. Standard OO "Is-A" Assignment (SG p. 4-37 to 4-38)
            Console.WriteLine("\n--- 1. Base / Derived Class Assignment ---");
            Dog corgi = new Dog("Corgi");
            InspectMammal(corgi); // Derived -> Base is always safe

            // 2. Unsafe Array Covariance (SG p. 4-39)
            Console.WriteLine("\n--- 2. Array Covariance (Compiles, Fails at Runtime!) ---");
            object[] objectArray = new string[5]; // Covariant array reference
            objectArray[0] = "Yipee!";
            Console.WriteLine("  objectArray[0] = \"{0}\" (succeeded because it's a string)", objectArray[0]);

            try
            {
                objectArray[1] = 5; // Compiles, but throws ArrayTypeMismatchException at runtime!
            }
            catch (ArrayTypeMismatchException ex)
            {
                Console.WriteLine("  objectArray[1] = 5 threw ArrayTypeMismatchException: {0}", ex.Message);
            }

            // 3. Safe Generic Interface Covariance: IEnumerable<out T> (SG p. 4-40 to 4-42)
            Console.WriteLine("\n--- 3. Generic Interface Covariance (IEnumerable<out T>) ---");
            List<string> words = ["Covariance", "is", "type-safe", "for", "read-only", "sequences"];
            PrintObjects(words); // List<string> -> IEnumerable<object>

            List<Manager> managers = new List<Manager>
            {
                new Manager { EmployeeId = 101, Name = "Gilly", Department = "Engineering" },
                new Manager { EmployeeId = 102, Name = "Lynn", Department = "Operations" },
                new Manager { EmployeeId = 103, Name = "Paul", Department = "Finance" },
                new Manager { EmployeeId = 101, Name = "Gilly", Department = "Engineering" }
            };
            PrintEmployees(managers); // List<Manager> -> IEnumerable<Employee>

            // 4. Generic Interface Contravariance: IComparer<in T> & Base Comparer on Derived Collection (SG p. 4-45 to 4-46)
            Console.WriteLine("\n--- 4. Contravariance (IComparer<in T> and IEqualityComparer<Employee>) ---");
            // IComparer<in T> is contravariant: an IComparer<Employee> can be assigned to IComparer<Manager>!
            IComparer<Employee> empSorter = new EmployeeNameComparer();
            IComparer<Manager> mgrSorter = empSorter; // Contravariance in action!
            managers.Sort(mgrSorter);
            Console.WriteLine("  Managers sorted using contravariant IComparer<Employee>:");
            foreach (Manager m in managers)
            {
                Console.WriteLine("    {0}", m);
            }

            // Note: In .NET, IEqualityComparer<T> is invariant, so Distinct<Employee> uses covariance on
            // 'managers' (IEnumerable<Employee>) to pass EmployeeComparer (models SG p. 4-46 cleanly).
            IEnumerable<Employee> uniqueManagers = managers.Distinct(new EmployeeComparer());
            Console.WriteLine("  Distinct managers using EmployeeComparer:");
            foreach (Employee e in uniqueManagers)
            {
                Console.WriteLine("    {0}", e);
            }

            // 5. Variance Limitations (SG p. 4-47)
            Console.WriteLine("\n--- 5. Variance Rules to Remember (SG p. 4-47) ---");
            Console.WriteLine("  - Classes like List<T> are INVARIANT: List<Employee> list = new List<Manager>(); // ERROR");
            Console.WriteLine("  - Interfaces like IEnumerable<out T> are COVARIANT: IEnumerable<Employee> seq = new List<Manager>(); // OK");
            Console.WriteLine("  - Variance applies ONLY to reference types: IEnumerable<object> nums = new List<int>(); // ERROR");
        }

        static void InspectMammal(Mammal m)
        {
            Console.WriteLine("  InspectMammal received: {0} (runtime type: {1})", m.Species, m.GetType().Name);
        }

        static void PrintObjects(IEnumerable<object> objects)
        {
            Console.WriteLine("  PrintObjects(IEnumerable<object>): {0}", string.Join(" ", objects));
        }

        static void PrintEmployees(IEnumerable<Employee> employees)
        {
            Console.WriteLine("  PrintEmployees(IEnumerable<Employee>) received {0} items:", employees.Count());
            foreach (Employee emp in employees)
            {
                Console.WriteLine("    {0}", emp);
            }
        }
    }
}
