namespace InheritanceDemo.shapes
{
    class Circle : Shape
    {
        public float Radius { get; set; }

        // Explicitly calls base class constructor (SG p. 2-46)
        public Circle(int x, int y, float radius) : base(x, y)
        {
            Radius = radius;
        }

        public override double Area => Math.PI * Radius * Radius;
    }
}
