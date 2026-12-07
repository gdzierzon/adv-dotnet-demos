namespace InterfacesDemo
{
    // Single base class (implementation inheritance)
    public class MachineAsset
    {
        public string SerialNumber { get; }

        public MachineAsset(string serialNumber)
        {
            SerialNumber = serialNumber;
        }
    }
}
