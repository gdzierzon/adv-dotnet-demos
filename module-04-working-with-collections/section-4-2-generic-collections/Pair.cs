namespace GenericCollections
{
    // Custom generic class adapted from SG p. 4-25
    public class Pair<T> 
    {
        public T Left { get; set; }
        public T Right { get; set; }

        public Pair(T left, T right)
        {
            Left = left;
            Right = right;
        }

        public void Swap()
        {
            (Left, Right) = (Right, Left);
        }

        public override string ToString()
        {
            return $"Left: {Left} || Right: {Right}";
        }
    }
}
