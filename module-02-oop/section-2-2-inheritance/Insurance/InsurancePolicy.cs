namespace InheritanceDemo.Insurance
{
    // ------------------------------------------------------------------------
    // 2. Virtual/Override Polymorphism vs. Shadowing with 'new' (SG p. 2-49 to 2-55)
    // ------------------------------------------------------------------------
    class InsurancePolicy
    {
        public InsurancePolicy(string id, string owner)
        {
            PolicyID = id;
            Owner = owner;
        }

        public string PolicyID { get; private set; }
        public string Owner { get; set; }

        public double GetPremium()
        {
            return 100.0;
        }
    }
}
