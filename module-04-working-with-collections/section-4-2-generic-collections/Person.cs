using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace GenericCollections
{
    public class Person
    {
        public string Name { get; set; }

        public Person(string name)
        {
            Name = name;
        }

        public virtual void Play()
        {
            Console.WriteLine($" {Name} is playing.");
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
