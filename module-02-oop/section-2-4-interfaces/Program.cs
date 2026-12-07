using System;

namespace InterfacesDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("============================================================");
            Console.WriteLine("Module 2, Section 2-4: Working with Interfaces (.NET 10)");
            Console.WriteLine("============================================================");

            Robot atlas = new Robot("RB-9000", "Atlas-IV", 150);
            SmartThermostat thermostat = new SmartThermostat("Server Room");

            // Polymorphism through an interface reference
            Console.WriteLine("\n--- 1. Controlling Diverse Devices via IPowerable ---");
            IPowerable[] devices = new IPowerable[] { atlas, thermostat };
            foreach (IPowerable device in devices)
            {
                device.On();
                Console.WriteLine("    Default interface method status: {0}", device.GetPowerStatus());
            }

            Console.WriteLine("\n--- 2. Querying Additional Capabilities via Interfaces ---");
            foreach (IPowerable device in devices)
            {
                if (device is IIntelligent smart)
                {
                    Console.WriteLine("  Diagnostic: {0}", smart.RunDiagnostic());
                }
                if (device is IPowerful lifter)
                {
                    Console.WriteLine("  Lift Capacity: {0} kg", lifter.LiftCapacityKg);
                }
            }

            Console.WriteLine("\n--- 3. Powering Down All IPowerable Devices ---");
            foreach (IPowerable device in devices)
            {
                device.Off(50);
                Console.WriteLine("    Status now: {0}", device.GetPowerStatus());
            }
        }
    }
}
