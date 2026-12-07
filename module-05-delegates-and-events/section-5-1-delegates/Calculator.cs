namespace DelegatesDemo
{
    // Instance target class for delegate demonstration
    class Calculator
    {
        public int Offset { get; }
        public Calculator(int offset) { Offset = offset; }

        public int AddWithOffset(int a, int b) => a + b + Offset;
        public static int Multiply(int a, int b) => a * b;
    }
}
