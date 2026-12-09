using System.Data;
// [NET 10 NOTE]: Use Microsoft.Data.SqlClient (NuGet package) instead of legacy System.Data.SqlClient.
using Microsoft.Data.SqlClient;

namespace Section6_3_ConnectionsAndCommands
{
    class Program
    {
        // [NET 10 NOTE]: Microsoft.Data.SqlClient encrypts connections by default.
        // Local classroom SQL Server instances without a CA-signed certificate require TrustServerCertificate=True.
        // In production .NET 10 apps, store connection strings in appsettings.json (Microsoft.Extensions.Configuration)
        // or user secrets rather than hard-coding them (replaces legacy App.config / ConfigurationManager).
        private const string ConnectionString =
            "Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True";

        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 6, Section 6-3: Using Connections and Commands ===\n");

            try
            {
                //ShowCustomers();
                //DemoConnectionLifecycle();
                //DemoExecuteScalar();
                DemoExecuteReaderByName();
                DemoExecuteReaderTypedAccessors();
                DemoExecuteNonQuerySafe();
            }
            catch (SqlException ex)
            {
                PrintSqlSetupHelp(ex);
            }
        }

        public static void LegacyDemo()
        {
            SqlConnection conn = null;
            SqlCommand command = null;
            SqlDataReader reader = null;

            try
            {

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
            finally
            {
                reader?.Close();
                command?.Dispose();
                conn?.Close();
                conn?.Dispose();
            }
        }

        public static void ShowCustomers()
        {


            // 1. create the connection
            using SqlConnection conn = new SqlConnection(ConnectionString);

            string select = """
                            SELECT CustomerID
                            	, CompanyName
                            	, ContactName
                            	, City
                            	, Country
                            FROM Customers
                            WHERE Country = 'Germany'
                            """;

            using SqlCommand command = new SqlCommand(select, conn);

            // 2. open the connection
            conn.Open();

            // 3. execute the command
            using SqlDataReader reader = command.ExecuteReader();

            // 4. process the results

            while (reader.Read())
            {
                string customerId = reader["CustomerID"].ToString();
                string companyName = reader["CompanyName"].ToString();
                string contactName = reader["ContactName"].ToString();
                string city = reader["City"].ToString();
                string country = reader["Country"].ToString();
                Console.WriteLine($"{customerId} | {companyName} | {contactName} | {city} | {country}");
            }

            Console.WriteLine();

            
        }

        /// <summary>
        /// Demonstrates SqlConnection Open/Close lifecycle, properties, StateChange event, and using disposal.
        /// (Student Guide pp. 6-19 to 6-20)
        /// </summary>
        private static void DemoConnectionLifecycle()
        {
            Console.WriteLine("--- 1. SqlConnection Lifecycle & StateChange Event ---");

            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.StateChange += (sender, e) =>
                {
                    Console.WriteLine($"  [StateChange] {e.OriginalState} -> {e.CurrentState}");
                };

                cn.Open();
                Console.WriteLine($"  Database      : {cn.Database}");
                Console.WriteLine($"  DataSource    : {cn.DataSource}");
                Console.WriteLine($"  ServerVersion : {cn.ServerVersion}");
                Console.WriteLine($"  Timeout (sec) : {cn.ConnectionTimeout}");
            } // Dispose() automatically closes the connection and returns it to the pool.

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates ExecuteScalar() for single-value aggregate queries.
        /// (Student Guide p. 6-24)
        /// </summary>
        private static void DemoExecuteScalar()
        {
            Console.WriteLine("--- 2. ExecuteScalar() ---");

            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.Open();

                using (SqlCommand cmdCount = new SqlCommand("SELECT COUNT(*) FROM Customers", cn))
                {
                    int customerCount = Convert.ToInt32(cmdCount.ExecuteScalar());
                    Console.WriteLine($"  Total Customers in Northwind : {customerCount}");
                }

                using (SqlCommand cmdFreight = new SqlCommand("SELECT SUM(Freight) FROM Orders", cn))
                {
                    decimal totalFreight = Convert.ToDecimal(cmdFreight.ExecuteScalar());
                    Console.WriteLine($"  Total Freight across Orders  : {totalFreight:C}");
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates ExecuteReader() using column-name indexers (dr["ColumnName"]).
        /// (Student Guide pp. 6-25 to 6-26)
        /// </summary>
        private static void DemoExecuteReaderByName()
        {
            Console.WriteLine("--- 3. ExecuteReader() with Column-Name Indexers (Top 5 Customers) ---");

            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.Open();

                string sql = "SELECT TOP 5 CustomerID, CompanyName, ContactName, Country FROM Customers ORDER BY CompanyName";
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.HasRows)
                    {
                        Console.WriteLine("  No rows returned.");
                        return;
                    }

                    Console.WriteLine($"  {"ID",-7} {"Company",-34} {"Contact",-22} {"Country"}");
                    Console.WriteLine($"  {new string('-', 7)} {new string('-', 34)} {new string('-', 22)} {new string('-', 12)}");

                    while (dr.Read())
                    {
                        string id = dr["CustomerID"].ToString() ?? string.Empty;
                        string company = dr["CompanyName"].ToString() ?? string.Empty;
                        string contact = dr["ContactName"].ToString() ?? string.Empty;
                        string country = dr["Country"].ToString() ?? string.Empty;

                        Console.WriteLine($"  {id,-7} {company,-34} {contact,-22} {country}");
                    }
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates ExecuteReader() using GetOrdinal(), strongly-typed Get* methods, and IsDBNull().
        /// (Student Guide p. 6-27)
        /// </summary>
        private static void DemoExecuteReaderTypedAccessors()
        {
            Console.WriteLine("--- 4. ExecuteReader() with Typed Accessors & IsDBNull (Employees) ---");

            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.Open();

                string sql = "SELECT EmployeeID, FirstName, LastName, Title, Region FROM Employees ORDER BY EmployeeID";
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    // Look up column ordinals once before the loop for best performance.
                    int idOrd = dr.GetOrdinal("EmployeeID");
                    int firstOrd = dr.GetOrdinal("FirstName");
                    int lastOrd = dr.GetOrdinal("LastName");
                    int titleOrd = dr.GetOrdinal("Title");
                    int regionOrd = dr.GetOrdinal("Region");

                    while (dr.Read())
                    {
                        int id = dr.GetInt32(idOrd);
                        string fullName = $"{dr.GetString(firstOrd)} {dr.GetString(lastOrd)}";
                        string title = dr.IsDBNull(titleOrd) ? "(No Title)" : dr.GetString(titleOrd);
                        string region = dr.IsDBNull(regionOrd) ? "N/A" : dr.GetString(regionOrd);

                        Console.WriteLine($"  #{id,-2} {fullName,-20} | {title,-28} | Region: {region}");
                    }
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates ExecuteNonQuery() (INSERT/UPDATE/DELETE) inside a rolled-back transaction
        /// so repeated classroom runs never mutate Northwind.
        /// (Student Guide p. 6-23)
        /// </summary>
        private static void DemoExecuteNonQuerySafe()
        {
            Console.WriteLine("--- 5. ExecuteNonQuery() (Safely Rolled Back) ---");

            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.Open();

                // Wrap demo writes in a transaction that rolls back so Northwind stays clean.
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    using (SqlCommand insertCmd = new SqlCommand(
                        "INSERT INTO Shippers (CompanyName, Phone) VALUES ('Classroom Express', '(503) 555-0199')",
                        cn, tx))
                    {
                        int inserted = insertCmd.ExecuteNonQuery();
                        Console.WriteLine($"  INSERT affected {inserted} row(s).");
                    }

                    using (SqlCommand updateCmd = new SqlCommand(
                        "UPDATE Shippers SET Phone = '(503) 555-0142' WHERE CompanyName = 'Classroom Express'",
                        cn, tx))
                    {
                        int updated = updateCmd.ExecuteNonQuery();
                        Console.WriteLine($"  UPDATE affected {updated} row(s).");
                    }

                    using (SqlCommand deleteCmd = new SqlCommand(
                        "DELETE FROM Shippers WHERE CompanyName = 'Classroom Express'",
                        cn, tx))
                    {
                        int deleted = deleteCmd.ExecuteNonQuery();
                        Console.WriteLine($"  DELETE affected {deleted} row(s).");
                    }

                    tx.Rollback();
                    Console.WriteLine("  Transaction rolled back — Northwind remains unchanged.");
                }
            }

            Console.WriteLine();
        }

        private static void PrintSqlSetupHelp(SqlException ex)
        {
            Console.WriteLine("[SQL Server Connection Unavailable]");
            Console.WriteLine($"  Details : {ex.Message}");
            Console.WriteLine("  Note    : This demo connects to the classroom SQL Server Northwind database.");
            Console.WriteLine($"  ConnStr : {ConnectionString}");
            Console.WriteLine("  Ensure SQL Server is running with Northwind installed (Windows classroom environment).");
        }
    }
}
