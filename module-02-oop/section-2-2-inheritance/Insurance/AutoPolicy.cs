namespace InheritanceDemo.Insurance
{
    class AutoPolicy : InsurancePolicy
    {
        public AutoPolicy(string id, string owner, int age) : base(id, owner)
        {
            DriverAge = age;
        }

        public int DriverAge { get; set; }

        public  double GetPremium()
        {
            if (DriverAge < 25 || DriverAge > 70)
            {
                return 900.0;
            }
            return 750.0;
        }
    }
}
