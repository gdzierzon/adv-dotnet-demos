namespace InheritanceDemo.Insurance
{
    class ShadowedAutoPolicy : LegacyPolicy
    {
        public int DriverAge { get; set; }

        public ShadowedAutoPolicy(string owner, int age) : base(owner)
        {
            DriverAge = age;
        }

        // 'new' hides base method — dispatch depends on VARIABLE type, not OBJECT type!
        public new double GetPremium()
        {
            return (DriverAge < 25 || DriverAge > 70) ? 900.0 : 750.0;
        }
    }
}
