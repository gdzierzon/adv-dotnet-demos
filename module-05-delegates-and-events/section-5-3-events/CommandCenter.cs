using System;

namespace EventsDemo
{
    // Subscriber class modeled on SG p. 5-43 & 5-45
    class CommandCenter
    {
        public void LogLaunch(object? sender, MissileLaunchedEventArgs e)
        {
            var m = sender as Missile;
            Console.WriteLine("  [Log]      {0} launched at {1:HH:mm:ss} -> {2}",
                m?.CallSign, e.LaunchTime, e.DestinationGridCoords);
        }

        public void NotifyCommand(object? sender, MissileLaunchedEventArgs e)
        {
            var m = sender as Missile;
            Console.WriteLine("  [Command]  ALERT: {0} authorized ({1})!", m?.CallSign, e.AuthorizationCode);
        }

        public void OnAborted(object? sender, EventArgs e)
        {
            string name = (sender as Missile)?.CallSign ?? "Unknown";
            Console.WriteLine("  [Command]  ABORT confirmed for {0}.", name);
        }
    }
}
