namespace InheritanceDemo.Portfolio
{
    public class House : Asset
    {
        public House(string owner, string location) : base(owner)
        {
            Location = location;
        }

        public string Location { get; set; }

        public override double GetValue()
        {
            switch (Location)
            {
                case "Los Angeles, CA": return 750000;
                case "Dallas, TX": return 235000;
                case "Caribou, ME": return 85000;
                default: return 325000;
            }
        }
    }
}
