using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Section7_4_EfCore.Models;

namespace Section7_4_EfCore
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 7, Section 7-4: Typed DataSets -> Entity Framework Core 10 ===\n");
            Console.WriteLine("  [NET 10 NOTE]: Visual Studio Typed DataSets (.xsd) and TableAdapters");
            Console.WriteLine("  are .NET Framework-only. EF Core 10 (DbContext + DbSet<T>) provides");
            Console.WriteLine("  compile-time-safe entities, navigation properties, and change tracking.\n");

            try
            {
                DemoStronglyTypedQueries();
                //DemoFindAndNavigation();
                //DemoChangeTrackingAndSaveChangesSafe();
            }
            catch (SqlException ex)
            {
                PrintSqlSetupHelp(ex);
            }
        }

        /// <summary>
        /// Demonstrates strongly-typed Where + OrderBy queries (replaces untyped ds.Tables["Customers"]
        /// and legacy Typed DataSet ds.Customers).
        /// (Student Guide pp. 7-51 to 7-53)
        /// </summary>
        private static void DemoStronglyTypedQueries()
        {
            Console.WriteLine("--- 1. Strongly-Typed Queries (Where & OrderBy) ---");

            using (NorthwindDemoContext db = new NorthwindDemoContext())
            {
                // Untyped DataSet (error-prone strings): dr["CompanyName"]
                // Legacy Typed DataSet (.NET Framework): foreach (CustomersRow dr in ds.Customers) ...
                // Modern EF Core 10: compile-time checked properties translated directly to SQL!

                var customers = (from c in db.Customers
                                 where c.Country == "Germany"
                                 select c).ToList();
              

                foreach (var customer in customers)
                {
                    Console.WriteLine(customer.CompanyName);
                }

                List<Customer> ukCustomers = db.Customers
                                               .Where(c => c.Country == "UK")
                                               .OrderBy(c => c.CompanyName)
                                               .ToList();

                Console.WriteLine($"  Found {ukCustomers.Count} UK customers:");
                foreach (Customer c in ukCustomers)
                {
                    Console.WriteLine($"    {c.CustomerId} | {c.CompanyName,-32} | {c.City}");
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates Find() (replaces FindByCustomerID) and eager-loading navigation properties
        /// with Include() (replaces DataRelation.GetChildRows).
        /// (Student Guide p. 7-53)
        /// </summary>
        private static void DemoFindAndNavigation()
        {
            Console.WriteLine("--- 2. Primary-Key Lookup & Navigation Properties (Include) ---");

            using (NorthwindDemoContext db = new NorthwindDemoContext())
            {
                // Replaces legacy ds.Customers.FindByCustomerID("ALFKI")
                Customer? alfki = db.Customers.Find("ALFKI");
                if (alfki != null)
                {
                    Console.WriteLine($"  Find(\"ALFKI\"): {alfki.CompanyName} — Contact: {alfki.ContactName}");
                }

                // Eagerly load related Orders via navigation property
                Customer? withOrders = db.Customers
                    .Include(c => c.Orders)
                    .SingleOrDefault(c => c.CustomerId == "ALFKI");

                if (withOrders != null)
                {
                    Console.WriteLine($"  Orders for {withOrders.CustomerId} ({withOrders.Orders.Count} total, showing latest 4):");
                    foreach (Order o in withOrders.Orders.OrderByDescending(o => o.OrderDate).Take(4))
                    {
                        Console.WriteLine(
                            $"    Order #{o.OrderId} | Date: {o.OrderDate:yyyy-MM-dd} | Freight: {o.Freight:C}");
                    }
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates EF Core Change Tracking and SaveChanges() (replaces TableAdapter.Update()),
        /// wrapped in a rolled-back transaction so Northwind is never permanently modified.
        /// (Student Guide p. 7-55)
        /// </summary>
        private static void DemoChangeTrackingAndSaveChangesSafe()
        {
            Console.WriteLine("--- 3. Change Tracking & SaveChanges() (Safely Rolled Back) ---");

            using (NorthwindDemoContext db = new NorthwindDemoContext())
            using (var tx = db.Database.BeginTransaction())
            {
                Customer? customer = db.Customers.Find("ALFKI");
                if (customer != null)
                {
                    Console.WriteLine($"  Before edit : {customer.CompanyName} | Phone: {customer.Phone} | State: {db.Entry(customer).State}");

                    customer.Phone = "030-0074321 (Demo)";
                    Console.WriteLine($"  After edit  : {customer.CompanyName} | Phone: {customer.Phone} | State: {db.Entry(customer).State}");

                    // Replaces legacy ta.Update(ds.Customers)
                    int savedRows = db.SaveChanges();
                    Console.WriteLine($"  SaveChanges() persisted {savedRows} row(s) inside transaction.");
                    Console.WriteLine($"  Post-save state: {db.Entry(customer).State}");
                }

                // Roll back so repeated classroom demos leave Northwind untouched.
                tx.Rollback();
                Console.WriteLine("  Transaction rolled back — Northwind remains unchanged.");
            }

            Console.WriteLine();
        }

        private static void PrintSqlSetupHelp(SqlException ex)
        {
            Console.WriteLine("[SQL Server Connection Unavailable]");
            Console.WriteLine($"  Details : {ex.Message}");
            Console.WriteLine("  Note    : This demo requires SQL Server with the Northwind database.");
            Console.WriteLine($"  ConnStr : {NorthwindDemoContext.DefaultConnectionString}");
        }
    }
}
