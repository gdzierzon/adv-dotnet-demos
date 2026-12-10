using System.Data;
// [NET 10 NOTE]: Use Microsoft.Data.SqlClient (NuGet package) instead of legacy System.Data.SqlClient.
using Microsoft.Data.SqlClient;
// [NET 10 NOTE]: Entity Framework Core 10 replaces legacy LINQ to SQL (System.Data.Linq) and Typed DataSets.
using Microsoft.EntityFrameworkCore;
using Section9_4_LinqToAdoNet.Models;

namespace Section9_4_LinqToAdoNet
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 9, Section 9-4: LINQ to ADO.NET (EF Core 10 & Untyped DataSet) ===\n");
            Console.WriteLine("  [NET 10 NOTE]: System.Data.Linq (.dbml / DataContext) and Typed DataSets do NOT");
            Console.WriteLine("  exist in .NET 10. Parts 1-4 show EF Core 10 equivalents; Part 5 shows LINQ");
            Console.WriteLine("  over an untyped DataSet (AsEnumerable() + Field<T>()), which still works.\n");

            try
            {
                DemoEfCoreQuery();
                // DemoEfCoreMultiTableJoin();
                // DemoEfCoreStoredProcedure();
                // DemoEfCoreCrudSafe();
            }
            catch (SqlException ex)
            {
                Console.WriteLine("[SQL Server Connection Unavailable — Skipped EF Core Demos 1-4]");
                Console.WriteLine($"  Details : {ex.Message}");
                Console.WriteLine($"  ConnStr : {NorthwindLinqContext.DefaultConnectionString}\n");
            }

            // Part 5 connects to Northwind if available, or falls back to an in-memory DataSet
            DemoLinqOverUntypedDataSet();
        }

        /// <summary>
        /// Replaces LINQ to SQL DataContext query (Student Guide p. 9-64) with EF Core 10 DbContext.
        /// </summary>
        private static void DemoEfCoreQuery()
        {
            Console.WriteLine("--- 1. EF Core 10 LINQ Query (Replaces LINQ to SQL DataContext) ---");

            using (NorthwindLinqContext db = new NorthwindLinqContext())
            {
                var frenchCustomers = db.Customers
                                        .Where(c => c.Country == "France")
                                        .Join(db.Orders, c => c.CustomerId, o => o.CustomerId, (c, o) => new { Customer = c, Order = o })
                                        .OrderBy(co => co.Customer.CompanyName)
                                        .Select(c => new { c.Customer.CustomerId, c.Customer.CompanyName, c.Customer.City, c.Order.OrderId });

                Console.WriteLine();
                Console.WriteLine(frenchCustomers);
                Console.WriteLine(frenchCustomers.ToQueryString());
                Console.WriteLine();

                foreach (var c in frenchCustomers.Take(6))
                {
                    Console.WriteLine($"  {c.CustomerId} | {c.CompanyName,-30} | {c.City}");
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates a 3-table LINQ join in EF Core across Customers, Orders, and Employees.
        /// (Models multi-table EF Core join pattern without overlapping lab tables.)
        /// </summary>
        private static void DemoEfCoreMultiTableJoin()
        {
            Console.WriteLine("--- 2. EF Core 10 Multi-Table LINQ Join (Customers + Orders + Employees) ---");

            decimal minFreight = 500m;

            using (NorthwindLinqContext db = new NorthwindLinqContext())
            {
                var highFreightOrders =
                    from o in db.Orders
                    join c in db.Customers on o.CustomerId equals c.CustomerId
                    join e in db.Employees on o.EmployeeId equals e.EmployeeId
                    where o.Freight >= minFreight
                    orderby o.Freight descending
                    select new
                    {
                        o.OrderId,
                        Customer = c.CompanyName,
                        SalesRep = e.FirstName + " " + e.LastName,
                        o.Freight
                    };

                Console.WriteLine($"  High-freight orders (>= {minFreight:C}):");
                foreach (var item in highFreightOrders.Take(6))
                {
                    Console.WriteLine(
                        $"    Order #{item.OrderId} | {item.Customer,-28} | Rep: {item.SalesRep,-16} | {item.Freight:C}");
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates calling a stored procedure in EF Core 10 using Database.SqlQuery&lt;T&gt;
        /// with an interpolated FormattableString (automatically parameterized against SQL injection!).
        /// Replaces legacy LINQ to SQL generated stored-proc methods (Student Guide p. 9-65).
        /// </summary>
        private static void DemoEfCoreStoredProcedure()
        {
            Console.WriteLine("--- 3. Calling a Stored Procedure via EF Core 10 Database.SqlQuery<T> ---");

            string customerId = "ALFKI";

            using (NorthwindLinqContext db = new NorthwindLinqContext())
            {
                // [NET 10 NOTE]: EF Core's SqlQuery<T> converts interpolated variables into SQL parameters.
                List<CustOrderHistResult> history = db.Database
                    .SqlQuery<CustOrderHistResult>($"EXEC CustOrderHist {customerId}")
                    .ToList();

                Console.WriteLine($"  CustOrderHist('{customerId}') returned {history.Count} product(s):");
                foreach (CustOrderHistResult row in history.Take(6))
                {
                    Console.WriteLine($"    {row.ProductName,-34} Total Ordered: {row.Total}");
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates Insert (Add), Update (property edit), and Delete (Remove) + SaveChanges()
        /// in EF Core 10 — replaces InsertOnSubmit / DeleteOnSubmit / SubmitChanges (SG pp. 9-66 to 9-71).
        /// Wrapped in a rolled-back transaction so Northwind is never permanently modified.
        /// </summary>
        private static void DemoEfCoreCrudSafe()
        {
            Console.WriteLine("--- 4. EF Core 10 CRUD: Add / Update / Remove + SaveChanges() (Rolled Back) ---");

            using (NorthwindLinqContext db = new NorthwindLinqContext())
            using (var tx = db.Database.BeginTransaction())
            {
                // INSERT (replaces db.Shippers.InsertOnSubmit + SubmitChanges)
                Shipper newShipper = new Shipper
                {
                    CompanyName = "Zippy Packages",
                    Phone = "(503) 555-2222"
                };
                db.Shippers.Add(newShipper);
                db.SaveChanges();
                Console.WriteLine($"  Inserted Shipper #{newShipper.ShipperId}: {newShipper.CompanyName} ({newShipper.Phone})");

                // UPDATE (modify tracked entity + SaveChanges)
                Shipper toUpdate = db.Shippers.Single(s => s.ShipperId == newShipper.ShipperId);
                toUpdate.Phone = "(503) 555-1111";
                db.SaveChanges();
                Console.WriteLine($"  Updated  Shipper #{toUpdate.ShipperId}: Phone -> {toUpdate.Phone}");

                // DELETE (replaces db.Shippers.DeleteOnSubmit + SubmitChanges)
                db.Shippers.Remove(toUpdate);
                db.SaveChanges();
                Console.WriteLine($"  Deleted  Shipper #{toUpdate.ShipperId} cleanly.");

                // Roll back transaction so Northwind identity/state remains untouched.
                tx.Rollback();
                Console.WriteLine("  Transaction rolled back — Northwind remains unchanged.");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates LINQ over an untyped DataSet using DataTable.AsEnumerable() and DataRow.Field&lt;T&gt;().
        /// (Student Guide pp. 9-76 to 9-78)
        /// </summary>
        private static void DemoLinqOverUntypedDataSet()
        {
            Console.WriteLine("--- 5. LINQ over an Untyped DataSet (AsEnumerable() + Field<T>()) ---");

            DataSet ds = new DataSet();

            try
            {
                using (SqlConnection cn = new SqlConnection(NorthwindLinqContext.DefaultConnectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT CustomerID, CompanyName, ContactName, Country FROM Customers", cn);
                    da.Fill(ds, "Customers");
                }
                Console.WriteLine("  [Loaded untyped DataSet from SQL Server Northwind]");
            }
            catch (SqlException)
            {
                Console.WriteLine("  [SQL Server unavailable — using in-memory untyped DataSet fallback]");
                DataTable dt = ds.Tables.Add("Customers");
                dt.Columns.Add("CustomerID", typeof(string));
                dt.Columns.Add("CompanyName", typeof(string));
                dt.Columns.Add("ContactName", typeof(string));
                dt.Columns.Add("Country", typeof(string));
                dt.Rows.Add("GREAL", "Great Lakes Food Market", "Howard Snyder", "USA");
                dt.Rows.Add("LAZYK", "Lazy K Kountry Store", "John Steel", "USA");
                dt.Rows.Add("ALFKI", "Alfreds Futterkiste", "Maria Anders", "Germany");
                dt.Rows.Add("SAVEA", "Save-a-lot Markets", "Jose Pavarotti", "USA");
            }

            // DataTable does not implement IEnumerable<DataRow>, so AsEnumerable() is required.
            var usaCustomers =
                from c in ds.Tables["Customers"]!.AsEnumerable()
                where c.Field<string>("Country") == "USA"
                orderby c.Field<string>("CompanyName")
                select new
                {
                    CustomerID = c.Field<string>("CustomerID"),
                    CompanyName = c.Field<string>("CompanyName"),
                    ContactName = c.Field<string>("ContactName")
                };

            foreach (var item in usaCustomers.Take(6))
            {
                Console.WriteLine($"  {item.CustomerID} - {item.CompanyName,-28} ({item.ContactName})");
            }

            Console.WriteLine();
        }
    }
}
