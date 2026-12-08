namespace InheritanceDemo.shapes
{
    class Square : Shape
    {
        public int Side { get; set; }

        public Square(int x, int y, int side) : base(x, y)
        {
            Side = side;
        }

        public override double Area => Math.Pow(Side, 2);
    }
}
