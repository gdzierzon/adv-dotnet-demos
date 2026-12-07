using System;
using System.Collections;
using System.Collections.Generic;

namespace EnumerableCollections
{
    // Adapted directly from SG p. 4-57 to 4-59, updated cleanly for .NET 10 nullable reference types.
    public class Team : IEnumerable<string>
    {
        private readonly string[] _list = new string[20];
        private int _count = 0;

        public void Add(string name)
        {
            if (_count < _list.Length)
            {
                _list[_count] = name;
                _count++;
            }
        }

        public int Count => _count;

        public string this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                {
                    throw new IndexOutOfRangeException("Team index out of range.");
                }
                return _list[index];
            }
        }

        public IEnumerator<string> GetEnumerator()
        {
            return new TeamEnumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // Nested custom enumerator (mirrors Lab 4.3 CommoditiesMarket pattern!)
        private class TeamEnumerator : IEnumerator<string>
        {
            private readonly Team _teamToIterate;
            private int _currentPosition;

            // [NET 10 NOTE]: Before MoveNext() is called (and after Reset()), there is no current element,
            // so _currentItem is nullable ('string?'). Current guards against reading before MoveNext()
            // and satisfies IEnumerator<string>.Current without CS8603/CS8618 warnings.
            private string? _currentItem;

            public TeamEnumerator(Team teamToIterate)
            {
                _teamToIterate = teamToIterate;
                _currentPosition = -1;
                _currentItem = null;
            }

            public void Reset()
            {
                _currentPosition = -1;
                _currentItem = null;
            }

            public string Current
            {
                get
                {
                    if (_currentItem is null)
                    {
                        throw new InvalidOperationException("Enumeration has not started or has finished.");
                    }
                    return _currentItem;
                }
            }

            object IEnumerator.Current => Current;

            public bool MoveNext()
            {
                _currentPosition++;
                if (_currentPosition >= _teamToIterate._count)
                {
                    _currentItem = null;
                    return false;
                }

                _currentItem = _teamToIterate[_currentPosition];
                return true;
            }

            public void Dispose()
            {
                // No unmanaged resources to release
            }
        }
    }
}
