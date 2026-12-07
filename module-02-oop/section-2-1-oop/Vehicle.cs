namespace OopFundamentals
{
    // Demonstrates readonly fields initialized in constructor (SG p. 2-27)
    class Vehicle
    {
        private readonly int _vin;

        public Vehicle(int vin, string model)
        {
            _vin = vin; // Allowed inside constructor; read-only everywhere else
            Model = model;
        }

        public int Vin
        {
            get { return _vin; }
        }

        public string Model { get; set; }
    }
}
