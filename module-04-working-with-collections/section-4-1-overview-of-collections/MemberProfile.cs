namespace OverviewOfCollections
{
    class MemberProfile
    {
        public string Name { get; }
        public int Level { get; }

        public MemberProfile(string name, int level)
        {
            Name = name;
            Level = level;
        }

        public override string ToString() => $"{Name} (Level {Level})";
    }
}
