using System;
using System.IO;

namespace OopFundamentals
{
    // Demonstrates fields, constructors, traditional & auto-implemented properties,
    // 'this', static fields/methods, static constructor, and const fields (SG p. 2-8 to 2-25)
    class Employee
    {
        // Constant field: implicitly static, must be initialized at compile time (SG p. 2-25)
        private const string DefaultCompanyFallback = "ACME";

        // Static fields shared across all instances (SG p. 2-22, 2-24)
        private static string _companyName;
        private static int _countOfEmployees;


        // Static constructor: runs automatically once before any static member or instance is accessed (SG p. 2-24)
        static Employee()
        {
            string licensePath = Path.Combine(AppContext.BaseDirectory, "license.txt");
            if (File.Exists(licensePath))
            {
                using (StreamReader sr = new StreamReader(licensePath))
                {
                    // [NET 10 NOTE]: StreamReader.ReadLine() returns 'string?' under <Nullable>enable</Nullable>,
                    // so we coalesce with '??' to satisfy non-nullable '_companyName'.
                    _companyName = sr.ReadLine() ?? DefaultCompanyFallback;
                }
            }
            else
            {
                _companyName = DefaultCompanyFallback;
            }

            _countOfEmployees = 0;
        }

        // Constructor overloads using constructor chaining with ': this(...)'
        public Employee(int id) : this(id, "Unnamed", 0f)
        {
        }

        public Employee(int id, string name, float pay)
        {
            _id = id;
            _name = name;
            _pay = pay;
            JobTitle = "Staff";
            _countOfEmployees += 1;
        }



        // Private instance backing fields (SG p. 2-8)
        private int _id;
        private string _name;
        private float _pay;

        // Read-only traditional property (SG p. 2-8)
        public int ID
        {
            get { return _id; }
        }

        // Read/write traditional properties (SG p. 2-8)
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public float Pay
        {
            get { return _pay; }
            set { _pay = value; }
        }

        // Auto-implemented properties (SG p. 2-10)
        // [NET 10 NOTE]: Non-nullable reference properties should be initialized in constructors
        // or with a default initializer (e.g., = "") to prevent compiler warning CS8618.
        public string JobTitle { get; set; }
        public DateTime HireDate { get; private set; } = DateTime.Today;

        public void Display()
        {
            Console.WriteLine("  [{0}] {1} ({2}) — Company: {3} — Pay: {4:C}",
                _id, _name, JobTitle, _companyName, _pay);
        }

        public static int GetEmpCount()
        {
            return _countOfEmployees;
        }

        public static string GetCompanyName()
        {
            return _companyName;
        }
    }
}
