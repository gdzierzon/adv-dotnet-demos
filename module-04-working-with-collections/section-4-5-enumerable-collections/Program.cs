using System;
using System.Collections;
using System.Collections.Generic;

namespace EnumerableCollections
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=================================================================");
            Console.WriteLine("Module 4, Section 4-5: Enumerable Collections (.NET 10)");
            Console.WriteLine("=================================================================");

            // 1. Under the Hood of foreach: Manual IEnumerator vs. IEnumerator<T> (SG p. 4-50 to 4-52)
            Console.WriteLine("\n--- 1. Manual Enumeration (What foreach Compiles To) ---");
            int[] nums = { 24, 22, 18, 49, 52 };

            Console.Write("  Non-generic IEnumerator (boxes each int): ");
            IEnumerator nonGenericEnum = nums.GetEnumerator();
            while (nonGenericEnum.MoveNext())
            {
                int number = (int)nonGenericEnum.Current;
                Console.Write("{0} ", number);
            }
            Console.WriteLine();

            Console.Write("  Generic IEnumerator<int> (no boxing):     ");
            using (IEnumerator<int> genericEnum = ((IEnumerable<int>)nums).GetEnumerator())
            {
                while (genericEnum.MoveNext())
                {
                    Console.Write("{0} ", genericEnum.Current);
                }
            }
            Console.WriteLine();

            // 2. Custom IEnumerable<string> with Explicit Nested IEnumerator<string> (SG p. 4-57 to 4-59)
            Console.WriteLine("\n--- 2. Custom IEnumerable<string> (Team + Nested TeamEnumerator) ---");
            Team myTeam = new Team();
            myTeam.Add("Cameron");
            myTeam.Add("James T");
            myTeam.Add("Justin");

            Console.WriteLine("  Looping via Count & indexer:");
            for (int i = 0; i < myTeam.Count; i++)
            {
                Console.WriteLine("    [{0}] {1}", i, myTeam[i]);
            }

            Console.WriteLine("  Looping via foreach (uses TeamEnumerator):");
            foreach (string member in myTeam)
            {
                Console.WriteLine("    - {0}", member);
            }

            // 3. Custom IEnumerable<Song> Using Modern 'yield return' Iterator
            Console.WriteLine("\n--- 3. Custom IEnumerable<Song> (Playlist with 'yield return') ---");
            Playlist roadTrip = new Playlist("Coding Focus");
            roadTrip.Add(new Song("Time", "Hans Zimmer", new TimeSpan(0, 4, 35)));
            roadTrip.Add(new Song("Cornfield Chase", "Hans Zimmer", new TimeSpan(0, 2, 6)));
            roadTrip.Add(new Song("Clair de Lune", "Claude Debussy", new TimeSpan(0, 5, 10)));

            Console.WriteLine("  All tracks in \"{0}\":", roadTrip.Name);
            foreach (Song track in roadTrip)
            {
                Console.WriteLine("    * {0}", track);
            }

            Console.WriteLine("  Filtered via yield return (Artist = Hans Zimmer):");
            foreach (Song track in roadTrip.GetSongsByArtist("Hans Zimmer"))
            {
                Console.WriteLine("    * {0}", track);
            }
        }
    }
}
