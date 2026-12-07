namespace InterfacesDemo
{
    // Interfaces from SG p. 2-73 to 2-75
    public interface IPowerable
    {
        bool IsPowerOn { get; }
        void On();
        void Off(int delayMs);

        // [NET 10 NOTE]: C# 8+ / .NET 10 supports default interface method implementations,
        // allowing interfaces to add new helper members without breaking existing implementers.
        string GetPowerStatus() => IsPowerOn ? "ON" : "OFF";
    }
}
