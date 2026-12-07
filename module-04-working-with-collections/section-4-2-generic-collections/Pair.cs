namespace GenericCollections
{
    // Custom generic class adapted from SG p. 4-25
    public class Pair<T>
    {
        private T _left;
        private T _right;

        public Pair(T left, T right)
        {
            _left = left;
            _right = right;
        }

        public void Swap()
        {
            T temp = _left;
            _left = _right;
            _right = temp;
        }

        public override string ToString()
        {
            return $"Left: {_left} || Right: {_right}";
        }
    }
}
