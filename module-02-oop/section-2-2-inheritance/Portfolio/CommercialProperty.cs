namespace InheritanceDemo.Portfolio
{
    public class CommercialProperty : Asset
    {
        public CommercialProperty(string owner, int squareFeet, double ratePerSqFt) : base(owner)
        {
            SquareFeet = squareFeet;
            RatePerSqFt = ratePerSqFt;
        }

        public int SquareFeet { get; set; }
        public double RatePerSqFt { get; set; }

        public override double GetValue()
        {
            return SquareFeet * RatePerSqFt;
        }
    }
}
