using InheritanceDemo.Finance;
using InheritanceDemo.Insurance;
using InheritanceDemo.Portfolio;
using InheritanceDemo.shapes;
using System;
using InheritanceDemo.Comparisons;

namespace InheritanceDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            using (Person p = new Person())
            {

            }

            List<Person> people = new List<Person>
            {
                new Person { Name = "Alice", Age = 30 },
                new Person { Name = "Bob", Age = 25 },
                new Person { Name = "Charlie", Age = 35 }
            };

            people.Sort(new PersonLastNameReverseComparer());

            foreach (var person in people)
            {
                Console.WriteLine(person.Name);
            }

            //Console.WriteLine("============================================================");
            //Console.WriteLine("Module 2, Section 2-2: Inheritance & Polymorphism (.NET 10)");
            //Console.WriteLine("============================================================");

            //// 1. Inheritance & Type Testing (SG p. 2-38 to 2-46)
            //Console.WriteLine("\n--- 1. Inheritance & Type Testing (Shape Hierarchy) ---");
            //Shape[] shapes = new Shape[]
            //{
            //    new Circle(25, 25, 125.5f),
            //    new Square(10, 20, 15)
            //};
            //foreach (Shape s in shapes)
            //{
            //    DescribeShape(s);
            //}

            //// 2. Virtual/Override Polymorphism (SG p. 2-49 to 2-51)
            //Console.WriteLine("\n--- 2. Virtual/Override Polymorphism ---");
            //InsurancePolicy[] policies = new InsurancePolicy[]
            //{
            //    new InsurancePolicy("1-P", "Jennifer"),
            //    //new AutoPolicy("2-P", "Jason", 24),
            //    new AutoPolicy("3-P", "Maria", 38)
            //};
            //foreach (InsurancePolicy policy in policies)
            //{
            //    if (policy is AutoPolicy autoPolicy)
            //    {
            //        Console.WriteLine("Is AutoPolicy: Premium {0}", autoPolicy.GetPremium());

            //    }
            //    // Runtime type determines which GetPremium() runs
            //    Console.WriteLine("  [{0}] {1} ({2}) -> Premium: {3:C}",
            //        policy.PolicyID, policy.Owner, policy.GetType().Name, policy.GetPremium());
            //}

            //// 3. Method Shadowing with 'new' (SG p. 2-54 to 2-55)
            //Console.WriteLine("\n--- 3. Shadowing ('new') vs. Polymorphism ---");
            //ShadowedAutoPolicy directAuto = new ShadowedAutoPolicy("Jason", 24);
            //LegacyPolicy baseRef = directAuto; // Same object, base reference
            //Console.WriteLine("  Called via ShadowedAutoPolicy ref: {0:C}", directAuto.GetPremium());
            //Console.WriteLine("  Called via LegacyPolicy base ref:  {0:C} (NOT polymorphic!)", baseRef.GetPremium());

            //// 4. Abstract Classes & Polymorphic Valuation (SG p. 2-59)
            //Console.WriteLine("\n--- 4. Abstract Base Class (Asset / House / CommercialProperty) ---");
            //// Asset a = new Asset("Natalie"); // Compile error: cannot instantiate abstract class
            //Asset[] assets = new Asset[]
            //{
            //    new House("Natalie", "Dallas, TX"),
            //    new House("Trevor", "Los Angeles, CA"),
            //    new CommercialProperty("Harbor LLC", 2500, 180.0)
            //};
            //double totalAssetValue = 0;
            //foreach (Asset asset in assets)
            //{
            //    double val = asset.GetValue();
            //    totalAssetValue += val;
            //    Console.WriteLine("  Owner: {0,-12} Type: {1,-18} Value: {2,12:C}",
            //        asset.Owner, asset.GetType().Name, val);
            //}
            //Console.WriteLine("  Combined Asset Value: {0:C}", totalAssetValue);

            //// 5. Sealed Classes & Sealed Methods (SG p. 2-61 to 2-63)
            //Console.WriteLine("\n--- 5. Sealed Class & Sealed Override Method ---");
            //AuditStamp stamp = new AuditStamp("MOD2-VERIFIED");
            //Console.WriteLine("  Sealed AuditStamp: {0} @ {1:u}", stamp.Tag, stamp.CreatedUtc);

            //Account savings = new Account(1000m);
            //Account cd = new CertificateOfDeposit(1000m);
            //savings.Withdraw(100m);
            //cd.Withdraw(100m);

            //// 6. Partial Classes (SG p. 2-65)
            //Console.WriteLine("\n--- 6. Partial Class (SalesSummary split across 2 files) ---");
            //SalesSummary summary = new SalesSummary { Region = "Southwest", TotalSales = 482500.75m };
            //Console.WriteLine("  {0}", summary.FormatReport());
        }

        static void DescribeShape(Shape someShape)
        {
            if (someShape is Circle )
            {
                Circle aCircle = (Circle)someShape;

                Console.WriteLine("  Circle with radius {0} located at ({1}, {2}) - Area: {3}",
                    aCircle.Radius, aCircle.X, aCircle.Y, someShape.Area);
            }
            else if (someShape is Square aSquare)
            {
                Console.WriteLine("  Square with perimeter {0} located at ({1}, {2}) - Area: {3}",
                    aSquare.Side * 4, aSquare.X, aSquare.Y, someShape.Area);
            }
            else
            {
                Console.WriteLine("  Generic Shape located at ({0}, {1})",
                    someShape.X, someShape.Y);
            }
        }
    }
}
