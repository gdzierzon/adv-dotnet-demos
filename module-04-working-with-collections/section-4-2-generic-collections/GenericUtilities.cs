namespace GenericCollections
{
    // Generic method adapted from SG p. 4-30
    public static class GenericUtilities
    {
        public static void Swap<T>(ref T item1, ref T item2)
        {
            T temp = item1;
            item1 = item2;
            item2 = temp;
        }
    }
}
