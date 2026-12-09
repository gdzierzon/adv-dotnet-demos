using System;

namespace EventsDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("============================================================");
            Console.WriteLine("Module 5, Section 5-3: Events (.NET 10)");
            Console.WriteLine("============================================================");
            Console.WriteLine();

            // 1. Custom Events, Multiple Subscribers (+=) and Unsubscribing (-=) (SG p. 5-40 to 5-45)
            Console.WriteLine("\n--- 1. Missile Publisher & CommandCenter Subscribers ---");
            Console.WriteLine()
                ;
            Missile m1 = new Missile("SILO-ALPHA");
            CommandCenter center = new CommandCenter();

            // Wire two handlers to Launched, and one to Aborted
            m1.Launched += center.LogLaunch;
            m1.Launched += center.NotifyCommand;
            m1.Aborted += center.OnAborted;

            Console.WriteLine("  Attempt with invalid auth code:");
            m1.Launch(73, 33, "000000");

            Console.WriteLine("  Launch with valid auth code (2 subscribers):");
            m1.Launch(73, 33, "121212");

            // Unsubscribe one handler (-=)
            m1.Launched -= center.NotifyCommand;
            Console.WriteLine("  After unsubscribing NotifyCommand (1 subscriber):");
            m1.Launch(116, 39, "121212");

            Console.WriteLine("  Triggering Aborted event:");
            m1.Abort("121212");
        }
    }
}
