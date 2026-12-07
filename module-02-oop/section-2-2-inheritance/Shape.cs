namespace InheritanceDemo
{
    // ------------------------------------------------------------------------
    // 1. Inheritance, Up-Casting, Type Testing, Base Constructors (SG p. 2-38 to 2-46)
    // ------------------------------------------------------------------------
    class Shape
    {
        private int _x;
        private int _y;

        public Shape(int x, int y)
        {
            _x = x;
            _y = y;
        }

        public int X
        {
            get { return _x; }
            set { _x = value; }
        }

        public int Y
        {
            get { return _y; }
            set { _y = value; }
        }
    }
}
