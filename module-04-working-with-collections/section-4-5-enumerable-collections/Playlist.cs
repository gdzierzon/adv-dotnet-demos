using System;
using System.Collections;
using System.Collections.Generic;

namespace EnumerableCollections
{
    public class Playlist : IEnumerable<Song>
    {
        private readonly List<Song> _tracks = new List<Song>();

        public string Name { get; }
        public int Count => _tracks.Count;

        public Playlist(string name)
        {
            Name = name;
        }

        public void Add(Song song) => _tracks.Add(song);

        public Song this[int index] => _tracks[index];

        // [NET 10 NOTE]: Using 'yield return' lets the C# compiler auto-generate the entire
        // IEnumerator<T> state machine class (MoveNext, Current, Dispose) for you!
        public IEnumerator<Song> GetEnumerator()
        {
            foreach (Song track in _tracks)
            {
                yield return track;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        // Filtered iterator method using 'yield return'
        public IEnumerable<Song> GetSongsByArtist(string artist)
        {
            foreach (Song track in _tracks)
            {
                if (string.Equals(track.Artist, artist, StringComparison.OrdinalIgnoreCase))
                {
                    yield return track;
                }
            }
        }
    }
}
