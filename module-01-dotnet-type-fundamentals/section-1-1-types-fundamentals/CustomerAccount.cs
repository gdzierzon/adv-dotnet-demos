namespace TypesFundamentals
{
    // Sample reference type used for Value vs. Reference Type demos (SG p. 1-6)
    class CustomerAccount
    {
        public string Name { get; set; }
        public int YearsActive { get; set; }

        public CustomerAccount(string name, int yearsActive)
        {
            Name = name;
            YearsActive = yearsActive;
        }

        public override string ToString()
        {
            return $"{Name} ({YearsActive} yrs)";
        }
    }
}
