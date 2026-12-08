using System;
using System.Collections.Generic;
using System.Text;

namespace GenericCollections
{
    public class Athlete: Person
    {
        public string Sport { get; set; } 
        
        public Athlete(string name, string sport) : base(name)
        {
            Sport = sport;
        }

        public override void Play()
        {
            Console.WriteLine($"{Name} is playing {Sport}.");
        }
    }
}
