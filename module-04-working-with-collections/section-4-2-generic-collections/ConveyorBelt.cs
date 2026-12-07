using System;

namespace GenericCollections
{
    public class ConveyorBelt : IPowerable
    {
        public string LineId { get; }
        public ConveyorBelt(string lineId) { LineId = lineId; }

        public void On() => Console.WriteLine("  [ConveyorBelt {0}] Started.", LineId);
        public void Off(int delayMs) => Console.WriteLine("  [ConveyorBelt {0}] Stopped (delay={1}ms).", LineId, delayMs);
    }
}
