using System;
using System.Threading;

namespace InterfacesDemo
{
    // Class inherits from one base class AND implements multiple interfaces (SG p. 2-74 to 2-75)
    public class Robot : MachineAsset, IPowerable, IIntelligent, IPowerful
    {
        private bool _powerOn = false;

        public Robot(string serialNumber, string model, int liftCapacityKg) : base(serialNumber)
        {
            Model = model;
            LiftCapacityKg = liftCapacityKg;
        }

        public string Model { get; }
        public bool IsPowerOn => _powerOn;
        public int LiftCapacityKg { get; }

        public void On()
        {
            _powerOn = true;
            Console.WriteLine("  [Robot {0}] Powered ON.", Model);
        }

        public void Off(int delayMs)
        {
            if (delayMs > 0)
            {
                Thread.Sleep(delayMs);
            }
            _powerOn = false;
            Console.WriteLine("  [Robot {0}] Powered OFF (after {1}ms delay).", Model, delayMs);
        }

        public string RunDiagnostic()
        {
            return $"Robot {Model} ({SerialNumber}): all sensors nominal.";
        }
    }
}
