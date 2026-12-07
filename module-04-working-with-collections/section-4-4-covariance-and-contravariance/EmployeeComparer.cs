using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace CovarianceAndContravariance
{
    // Implements IEqualityComparer<Employee> (contravariant in T via 'in T' on generic comparers,
    // or passed where an IEqualityComparer<Manager> is needed via LINQ Distinct).
    // Adapted from SG p. 4-45.
    public class EmployeeComparer : IEqualityComparer<Employee>
    {
        // [NET 10 NOTE]: IEqualityComparer<T>.Equals uses nullable parameters (Employee? x, Employee? y)
        // under <Nullable>enable</Nullable>, and GetHashCode uses [DisallowNull] to match the interface contract.
        public bool Equals(Employee? x, Employee? y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (x is null || y is null) return false;
            return x.Name == y.Name && x.EmployeeId == y.EmployeeId;
        }

        public int GetHashCode([DisallowNull] Employee obj)
        {
            return HashCode.Combine(obj.Name, obj.EmployeeId);
        }
    }
}
