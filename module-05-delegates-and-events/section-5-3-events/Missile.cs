using System;

namespace EventsDemo
{
    public class Missile
    {
        public string CallSign { get; }

        public Missile(string callSign)
        {
            CallSign = callSign;
        }

        // [NET 10 NOTE]: Events with no subscribers yet are null, so under <Nullable>enable</Nullable>
        // declare event fields as nullable ('MissileLaunchedHandler?', 'EventHandler?') to prevent CS8618.
        public event MissileLaunchedHandler? Launched;
        public event EventHandler? Aborted;

        public void BeginLaunchSequence(int gridRow, int gridCol, string authCode)
        {
            if (authCode != "121212")
            {
                Console.WriteLine("  [{0}] Launch rejected: invalid authorization code.", CallSign);
                return;
            }

            string dest = $"Grid Coordinates: ({gridRow}, {gridCol})";
            MissileLaunchedEventArgs args = new MissileLaunchedEventArgs(DateTime.Now, dest, authCode);
            OnLaunched(args);
        }

        public void BeginSelfDestruct(string authCode)
        {
            if (authCode != "121212") return;
            OnAborted(EventArgs.Empty);
        }

        // Protected virtual On<Event> methods enable derived classes to raise inherited events (SG p. 5-46)
        protected virtual void OnLaunched(MissileLaunchedEventArgs e)
        {
            // [NET 10 NOTE]: Null-conditional 'Launched?.Invoke(this, e)' is both concise
            // and thread-safe (captures the delegate reference once before the null check).
            Launched?.Invoke(this, e);
        }

        protected virtual void OnAborted(EventArgs e)
        {
            Aborted?.Invoke(this, e);
        }
    }
}
