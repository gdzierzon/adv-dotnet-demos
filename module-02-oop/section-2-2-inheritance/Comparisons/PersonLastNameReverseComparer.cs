using System;
using System.Collections.Generic;
using System.Text;

namespace InheritanceDemo.Comparisons;

internal class PersonLastNameReverseComparer: IComparer<Person>
{
    public int Compare(Person x, Person y)
    {
        if (x == null && y == null) return 0;
        if (x == null) return 1;
        if (y == null) return -1;

        return -(x.Name.CompareTo(y.Name));
    }
}
