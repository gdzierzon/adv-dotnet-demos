namespace InheritanceDemo.Portfolio
{
    // ------------------------------------------------------------------------
    // 3. Abstract Base Class & Polymorphic Collection (SG p. 2-59)
    //    Models Lab 2.2 (PortfolioManager) pattern using SG's Asset/House domain.
    // ------------------------------------------------------------------------
    public abstract class Asset
    {
        public Asset(string owner)
        {
            Owner = owner;
        }

        public string Owner { get; set; }

        public abstract double GetValue();
    }
}
