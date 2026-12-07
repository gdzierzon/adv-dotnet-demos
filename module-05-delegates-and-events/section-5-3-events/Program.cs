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

            // 1. Custom Events, Multiple Subscribers (+=) and Unsubscribing (-=) (SG p. 5-40 to 5-45)
            Console.WriteLine("\n--- 1. Missile Publisher & CommandCenter Subscribers ---");
            Missile m1 = new Missile("SILO-ALPHA");
            CommandCenter center = new CommandCenter();

            // Wire two handlers to Launched, and one to Aborted
            m1.Launched += center.LogLaunch;
            m1.Launched += center.NotifyCommand;
            m1.Aborted += center.OnAborted;

            Console.WriteLine("  Attempt with invalid auth code:");
            m1.BeginLaunchSequence(73, 33, "000000");

            Console.WriteLine("  Launch with valid auth code (2 subscribers):");
            m1.BeginLaunchSequence(73, 33, "121212");

            // Unsubscribe one handler (-=)
            m1.Launched -= center.NotifyCommand;
            Console.WriteLine("  After unsubscribing NotifyCommand (1 subscriber):");
            m1.BeginLaunchSequence(116, 39, "121212");

            Console.WriteLine("  Triggering Aborted event:");
            m1.BeginSelfDestruct("121212");

            // 2. Raising Inherited Events from a Derived Class (SG p. 5-46)
            Console.WriteLine("\n--- 2. Inherited Event Pattern (GuidedMissile : Missile) ---");
            GuidedMissile gm = new GuidedMissile("GPS-BRAVO");
            gm.Launched += center.LogLaunch;
            gm.LaunchGuided(42, 88, "121212");

            // 3. Modern EventHandler<TEventArgs> Pattern (StockTicker)
            Console.WriteLine("\n--- 3. Standard Generic EventHandler<PriceChangedEventArgs> ---");
            StockTicker ticker = new StockTicker("CONTOSO", 142.50m);

            ticker.PriceChanged += (sender, e) =>
            {
                string direction = e.Change >= 0 ? "UP" : "DOWN";
                Console.WriteLine("  [Ticker] {0}: {1:C} -> {2:C} ({3} {4:+0.00;-0.00})",
                    e.Symbol, e.OldPrice, e.NewPrice, direction, e.Change);
            };

            ticker.PriceChanged += (sender, e) =>
            {
                if (Math.Abs(e.Change) >= 5.00m)
                {
                    Console.WriteLine("  [Alert]  Large price move detected on {0}!", e.Symbol);
                }
            };

            ticker.UpdatePrice(144.25m);
            ticker.UpdatePrice(151.00m);
            ticker.UpdatePrice(151.00m); // No change -> event not raised
        }
    }
}
