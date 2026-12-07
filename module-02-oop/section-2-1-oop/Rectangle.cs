using System;

namespace OopFundamentals
{
    // Demonstrates overloaded constructors (SG p. 2-14 to 2-18)
    class Rectangle
    {
        public int X1 { get; set; }
        public int Y1 { get; set; }
        public int X2 { get; set; }
        public int Y2 { get; set; }

        // Explicit parameterless constructor (needed once a parameterized constructor is added)
        public Rectangle()
        {
        }

        // Parameterized constructor using 'this' to disambiguate
        public Rectangle(int x1, int y1, int x2, int y2)
        {
            this.X1 = x1;
            this.Y1 = y1;
            this.X2 = x2;
            this.Y2 = y2;
        }

        public void Display()
        {
            Console.WriteLine("  Top Left: ({0}, {1})  Bottom Right: ({2}, {3})", X1, Y1, X2, Y2);
        }
    }
}
