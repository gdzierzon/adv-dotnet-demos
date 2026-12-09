using System.Data;
using System.Data.Common;
using System.Diagnostics;
// [NET 10 NOTE]: Use Microsoft.Data.SqlClient (NuGet package) instead of legacy System.Data.SqlClient.
using Microsoft.Data.SqlClient;

namespace Section6_7_OptimizingAdoNet
{
    class Program
    {
        // [NET 10 NOTE]: Microsoft.Data.SqlClient encrypts by default; local SQL Server requires TrustServerCertificate=True.
        private const string BaseConnectionString =
            "Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True";

        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Module 6, Section 6-7: Optimizing ADO.NET ===\n");

            try
            {
                DemoDbProviderFactory();
                DemoConnectionPooling();
                DemoMars();
                await DemoAsyncDataAccessAsync();
            }
            catch (SqlException ex)
            {
                PrintSqlSetupHelp(ex);
            }
        }

        /// <summary>
        /// Demonstrates provider-independent ADO.NET code using DbProviderFactories / DbProviderFactory.
        /// (Student Guide pp. 6-58 to 6-60)
        /// </summary>
        private static void DemoDbProviderFactory()
        {
            Console.WriteLine("--- 1. Provider-Independent Code with DbProviderFactory ---");

            const string providerInvariantName = "Microsoft.Data.SqlClient";

            // [NET 10 NOTE]: Unlike .NET Framework's machine.config, .NET 10 does not pre-register providers.
            // Register each ADO.NET provider factory explicitly once at application startup.
            DbProviderFactories.RegisterFactory(providerInvariantName, SqlClientFactory.Instance);

            DbProviderFactory factory = DbProviderFactories.GetFactory(providerInvariantName);

            using (DbConnection cn = factory.CreateConnection()
                ?? throw new InvalidOperationException("Factory failed to create DbConnection."))
            {
                cn.ConnectionString = BaseConnectionString;
                cn.Open();

                using (DbCommand cmd = factory.CreateCommand()
                    ?? throw new InvalidOperationException("Factory failed to create DbCommand."))
                {
                    cmd.Connection = cn;
                    cmd.CommandText = "SELECT ShipperID, CompanyName, Phone FROM Shippers ORDER BY ShipperID";

                    using (DbDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Console.WriteLine($"  Shipper #{dr["ShipperID"]}: {dr["CompanyName"],-20} | {dr["Phone"]}");
                        }
                    }
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates ADO.NET connection pooling configuration, timing reuse, and ClearPool().
        /// (Student Guide pp. 6-61 to 6-63)
        /// </summary>
        private static void DemoConnectionPooling()
        {
            Console.WriteLine("--- 2. Connection Pooling Configuration & Reuse ---");

            string pooledConnStr =
                BaseConnectionString +
                ";Pooling=true;Min Pool Size=2;Max Pool Size=10;Connection Timeout=15;";

            Stopwatch sw = Stopwatch.StartNew();
            using (SqlConnection firstCn = new SqlConnection(pooledConnStr))
            {
                firstCn.Open();
                sw.Stop();
                Console.WriteLine($"  1st Open (initializes pool) : {sw.ElapsedMilliseconds} ms");
            } // Returned to pool on Dispose().

            sw.Restart();
            for (int i = 0; i < 5; i++)
            {
                using (SqlConnection reusedCn = new SqlConnection(pooledConnStr))
                {
                    reusedCn.Open();
                }
            }
            sw.Stop();
            Console.WriteLine($"  Next 5 Opens (from pool)    : {sw.ElapsedMilliseconds} ms total");

            // ClearPool removes idle pooled connections for this exact connection string.
            using (SqlConnection clearCn = new SqlConnection(pooledConnStr))
            {
                SqlConnection.ClearPool(clearCn);
                Console.WriteLine("  Called SqlConnection.ClearPool(...) cleanly.");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates Multiple Active Result Sets (MARS): interleaving two open SqlDataReaders
        /// on a single SqlConnection.
        /// (Student Guide pp. 6-67 to 6-69)
        /// </summary>
        private static void DemoMars()
        {
            Console.WriteLine("--- 3. Multiple Active Result Sets (MARS) ---");

            string marsConnStr = BaseConnectionString + ";MultipleActiveResultSets=true;";

            using (SqlConnection cnMars = new SqlConnection(marsConnStr))
            {
                cnMars.Open();

                string sqlCust = """
                                 SELECT TOP 4 
                                    CustomerID
                                    , CompanyName 
                                 FROM Customers 
                                 ORDER BY CustomerID
                                 """;
                string sqlOrders = """
                                   SELECT TOP 3 
                                        OrderID
                                        , OrderDate 
                                   FROM Orders 
                                   WHERE CustomerID = @p1 
                                   ORDER BY OrderDate DESC
                                   """;

                using (SqlCommand custCmd = new SqlCommand(sqlCust, cnMars))
                using (SqlCommand ordersCmd = new SqlCommand(sqlOrders, cnMars))
                {
                    ordersCmd.Parameters.Add("@p1", SqlDbType.NChar, 5);

                    using (SqlDataReader drCust = custCmd.ExecuteReader())
                    {
                        while (drCust.Read())
                        {
                            string customerId = drCust["CustomerID"].ToString() ?? string.Empty;
                            string company = drCust["CompanyName"].ToString() ?? string.Empty;
                            Console.WriteLine($"  Customer {customerId} ({company}):");

                            ordersCmd.Parameters["@p1"].Value = customerId;

                            // Without MultipleActiveResultSets=true, opening a second reader on cnMars throws InvalidOperationException.
                            using (SqlDataReader drOrders = ordersCmd.ExecuteReader())
                            {
                                while (drOrders.Read())
                                {
                                    int orderId = drOrders.GetInt32(0);
                                    string date = drOrders.IsDBNull(1) ? "N/A" : drOrders.GetDateTime(1).ToString("yyyy-MM-dd");
                                    Console.WriteLine($"    -> Order #{orderId} ({date})");
                                }
                            }
                        }
                    }
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates modern Task-based async ADO.NET using OpenAsync(), ExecuteReaderAsync(), and ReadAsync().
        /// (Student Guide pp. 6-70 to 6-72)
        /// </summary>
        private static async Task DemoAsyncDataAccessAsync()
        {
            Console.WriteLine("--- 4. Asynchronous Data Access (async/await) ---");

            // [NET 10 NOTE]: Legacy BeginExecuteReader/EndExecuteReader (APM) and "Asynchronous Processing=true"
            // in the connection string are obsolete patterns from .NET Framework 2.0.
            // In .NET 10, use OpenAsync(), ExecuteReaderAsync(), and ReadAsync() with async/await.
            using (SqlConnection cn = new SqlConnection(BaseConnectionString))
            {
                await cn.OpenAsync();

                string sql = "SELECT TOP 5 EmployeeID, FirstName, LastName, City FROM Employees ORDER BY LastName";
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                using (SqlDataReader dr = await cmd.ExecuteReaderAsync(CommandBehavior.CloseConnection))
                {
                    while (await dr.ReadAsync())
                    {
                        Console.WriteLine($"  [Async] #{dr.GetInt32(0)} {dr.GetString(1)} {dr.GetString(2)} ({dr.GetString(3)})");
                    }
                }
            }

            Console.WriteLine();
        }

        private static void PrintSqlSetupHelp(SqlException ex)
        {
            Console.WriteLine("[SQL Server Connection Unavailable]");
            Console.WriteLine($"  Details : {ex.Message}");
            Console.WriteLine("  Note    : This demo requires SQL Server with the Northwind database.");
            Console.WriteLine($"  ConnStr : {BaseConnectionString}");
        }
    }
}
