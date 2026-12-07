using System;

namespace EventsDemo
{
    // Derived class demonstrating inherited event invocation via protected OnLaunched (SG p. 5-46)
    public class GuidedMissile : Missile
    {
        public GuidedMissile(string callSign) : base(callSign)
        {
        }

        public void LaunchGuided(int gridRow, int gridCol, string authCode)
        {
            Console.WriteLine("  [{0}] Locking GPS guidance...", CallSign);
            // Cannot invoke 'Launched?.Invoke(...)' directly from a derived class;
            // instead call base.OnLaunched(...)!
            if (authCode == "121212")
            {
                OnLaunched(new MissileLaunchedEventArgs(
                    DateTime.Now, $"GPS Grid ({gridRow}, {gridCol})", authCode));
            }
        }
    }
}
