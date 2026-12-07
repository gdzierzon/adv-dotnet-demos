namespace InheritanceDemo
{
    class Square : Shape
    {
        public int Side { get; set; }

        public Square(int x, int y, int side) : base(x, y)
        {
            Side = side;
        }
    }
}
