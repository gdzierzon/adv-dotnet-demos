using System;

namespace OopFundamentals
{
    // Demonstrates C# Indexer (SG p. 2-30 to 2-31)
    class ProjectTeam
    {
        private readonly string[] _members = new string[4];
        private int _count = 0;

        public int Count
        {
            get { return _count; }
        }

        public void Add(string name)
        {
            if (_count >= _members.Length)
            {
                throw new InvalidOperationException("No room on team!");
            }
            _members[_count++] = name;
        }

        public string this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                {
                    throw new IndexOutOfRangeException("Index out of range");
                }
                return _members[index];
            }
            set
            {
                if (index < 0 || index >= _count)
                {
                    throw new IndexOutOfRangeException("Index out of range");
                }
                _members[index] = value;
            }
        }
    }
}
