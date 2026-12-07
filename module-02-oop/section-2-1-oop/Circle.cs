using System;

namespace OopFundamentals
{
    // Demonstrates constructor chaining via ': this(...)' with centralized validation (SG p. 2-20)
    class Circle
    {
        private int _x;
        private int _y;
        private float _radius;

        public Circle(int x, int y, float radius)
        {
            if (radius < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(radius), "A circle's radius must be >= 0");
            }
            _x = x;
            _y = y;
            _radius = radius;
        }

        public Circle(int x, int y) : this(x, y, 1.0F)
        {
        }

        public Circle(float radius) : this(0, 0, radius)
        {
        }

        public void Display()
        {
            Console.WriteLine("  Circle center=({0}, {1}), radius={2:F1}", _x, _y, _radius);
        }
    }
}
