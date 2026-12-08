using System;

namespace OopFundamentals
{
    class Program
    {
        static void Main(string[] args)
        {

            //var triangle = new Triangle(4,12);
            //Console.WriteLine(triangle.Area);

            //var tri = new Triangle()
            //          {
            //              Base = 6, 
            //              Height = 8
            //          };

            //var emp = new Employee(1, "Gregor", 20);
            //Console.WriteLine(emp.Name);
            //Console.WriteLine(Employee.GetCompanyName());

            var team = new ProjectTeam();
            team.Add("Alice");
            team.Add("Bob");
            team.Add("Charlie");

            for (int i = 0; i < team.Count; i++)
            {
                Console.WriteLine(team[i]);
            }

            //Console.WriteLine("============================================================");
            //Console.WriteLine("Module 2, Section 2-1: Object-Oriented Programming (.NET 10)");
            //Console.WriteLine("============================================================");

            //// 1. Classes, Properties, Static Members & Static Constructor (SG p. 2-8 to 2-25)
            //Console.WriteLine("\n--- 1. Employee Class, Properties & Static Constructor ---");
            //Console.WriteLine("Company (loaded in static ctor): {0}", Employee.GetCompanyName());
            //Console.WriteLine("Initial Employee Count: {0}", Employee.GetEmpCount());

            //Employee e1 = new Employee(10);
            //e1.Name = "Brenda";
            //e1.Pay = 58500f;
            //e1.JobTitle = "Senior Developer";

            //Employee e2 = new Employee(20, "Jean", 43750f);
            //e1.Display();
            //e2.Display();
            //Console.WriteLine("Employee Count after creating 2 employees: {0}", Employee.GetEmpCount());

            //// 2. Overloaded Constructors (SG p. 2-14 to 2-18)
            //Console.WriteLine("\n--- 2. Overloaded Constructors (Rectangle) ---");
            //Rectangle r1 = new Rectangle(10, 10, 100, 100);
            //Rectangle r2 = new Rectangle();
            //r1.Display();
            //r2.Display();

            //// 3. Constructor Chaining (SG p. 2-20)
            //Console.WriteLine("\n--- 3. Constructor Chaining (Circle) ---");
            //Circle c1 = new Circle(5, 10, 4.5f);
            //Circle c2 = new Circle(20, 30); // default radius 1.0
            //Circle c3 = new Circle(7.5f);   // default center (0, 0)
            //c1.Display();
            //c2.Display();
            //c3.Display();

            //try
            //{
            //    Circle invalid = new Circle(-3.0f);
            //    invalid.Display();
            //}
            //catch (ArgumentOutOfRangeException ex)
            //{
            //    Console.WriteLine("  Validation caught invalid radius: {0}", ex.Message);
            //}

            //// 4. Readonly Fields (SG p. 2-27)
            //Console.WriteLine("\n--- 4. Readonly Fields (Vehicle) ---");
            //Vehicle v = new Vehicle(100482, "Sedan LX");
            //Console.WriteLine("  Vehicle VIN={0} (readonly), Model={1}", v.Vin, v.Model);

            //// 5. Indexers (SG p. 2-30 to 2-31)
            //Console.WriteLine("\n--- 5. Indexers (ProjectTeam) ---");
            //ProjectTeam myTeam = new ProjectTeam();
            //myTeam.Add("Brenda");
            //myTeam.Add("Marcus");
            //myTeam.Add("Priya");
            //Console.WriteLine("  Original myTeam[0] = {0}", myTeam[0]);
            //myTeam[0] = "Kay";
            //for (int i = 0; i < myTeam.Count; i++)
            //{
            //    Console.WriteLine("  myTeam[{0}] = {1}", i, myTeam[i]);
            //}

            //// 6. Object Initializers (SG p. 2-34)
            //Console.WriteLine("\n--- 6. Object Initializers (Book) ---");
            //Book b = new Book
            //{
            //    Title = "CLR via C#",
            //    Author = "Jeffrey Richter",
            //    PublishedDate = new DateTime(2012, 11, 20)
            //};
            //Console.WriteLine("  \"{0}\" by {1} (Published {2:MMM d, yyyy})",
            //    b.Title, b.Author, b.PublishedDate);
        }
    }
}
