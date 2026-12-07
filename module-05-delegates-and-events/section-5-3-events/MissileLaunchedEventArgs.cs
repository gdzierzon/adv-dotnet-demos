using System;

namespace EventsDemo
{
    // ------------------------------------------------------------------------
    // Part 1: Student Guide Missile Event Example (SG p. 5-35 to 5-46)
    // ------------------------------------------------------------------------
    public class MissileLaunchedEventArgs : EventArgs
    {
        public DateTime LaunchTime { get; }
        public string DestinationGridCoords { get; }
        public string AuthorizationCode { get; }

        public MissileLaunchedEventArgs(DateTime when, string whereTo, string authorization)
        {
            LaunchTime = when;
            DestinationGridCoords = whereTo;
            AuthorizationCode = authorization;
        }
    }
}
