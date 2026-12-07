using System;

namespace EnumerableCollections
{
    // Second custom enumerable collection (Playlist / Song) showing BOTH explicit IEnumerator<T>
    // AND a modern C# 'yield return' iterator method (distinct from Lab 4.3's PreciousMetals).
    public class Song
    {
        public string Title { get; }
        public string Artist { get; }
        public TimeSpan Duration { get; }

        public Song(string title, string artist, TimeSpan duration)
        {
            Title = title;
            Artist = artist;
            Duration = duration;
        }

        public override string ToString()
        {
            return $"\"{Title}\" — {Artist} ({Duration:mm\\:ss})";
        }
    }
}
