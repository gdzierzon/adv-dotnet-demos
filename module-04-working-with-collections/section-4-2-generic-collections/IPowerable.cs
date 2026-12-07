namespace GenericCollections
{
    // Generic interface constraint adapted from SG p. 4-28
    public interface IPowerable
    {
        void On();
        void Off(int delayMs);
    }
}
