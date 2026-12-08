using System;
using System.Collections.Generic;
using System.Text;

namespace InheritanceDemo.Comparisons;

public class Person: IComparable<Person>, IDisposable
{
    public string Name { get; set; }
    public int Age { get; set; }

    public int CompareTo(Person other)
    {
        if (other == null) return 1;
        // Compare by Age first, then by Name
        int ageComparison = this.Age.CompareTo(other.Age);
        if (ageComparison != 0)
        {
            return ageComparison;
        }
        else
        {
            return this.Name.CompareTo(other.Name);
        }
    }

    public void Dispose()
    {
        
    }
}
