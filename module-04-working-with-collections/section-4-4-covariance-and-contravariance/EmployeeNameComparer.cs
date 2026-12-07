using System;
using System.Collections.Generic;

namespace CovarianceAndContravariance
{
    // IComparer<in T> IS explicitly contravariant in .NET!
    public class EmployeeNameComparer : IComparer<Employee>
    {
        public int Compare(Employee? x, Employee? y)
        {
            if (ReferenceEquals(x, y)) return 0;
            if (x is null) return -1;
            if (y is null) return 1;
            return string.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
        }
    }
}
