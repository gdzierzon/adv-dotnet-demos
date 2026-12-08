namespace InheritanceDemo.Insurance
{
    // Non-virtual base class illustrating method shadowing with 'new' (SG p. 2-54 to 2-55)
    class LegacyPolicy
    {
        public string Owner { get; set; }

        public LegacyPolicy(string owner)
        {
            Owner = owner;
        }

        // NOT virtual
        public double GetPremium()
        {
            return 100.0;
        }
    }
}
