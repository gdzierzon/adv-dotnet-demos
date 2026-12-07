using System;
using System.Threading;

namespace InterfacesDemo
{
    // Unrelated class implementing the same IPowerable contract
    public class SmartThermostat : IPowerable
    {
        public string RoomName { get; }
        public bool IsPowerOn { get; private set; }

        public SmartThermostat(string roomName)
        {
            RoomName = roomName;
        }

        public void On()
        {
            IsPowerOn = true;
            Console.WriteLine("  [Thermostat - {0}] Active.", RoomName);
        }

        public void Off(int delayMs)
        {
            if (delayMs > 0)
            {
                Thread.Sleep(delayMs);
            }
            IsPowerOn = false;
            Console.WriteLine("  [Thermostat - {0}] Standby.", RoomName);
        }
    }
}
