using System.Data;
// [NET 10 NOTE]: Use Microsoft.Data.SqlClient (NuGet package) instead of legacy System.Data.SqlClient.
using Microsoft.Data.SqlClient;

namespace Section6_5_WorkingWithStoredProcedures
{
    class Program
    {
        // [NET 10 NOTE]: TrustServerCertificate=True is required for local SQL Server instances because
        // Microsoft.Data.SqlClient encrypts connections by default.
        private const string ConnectionString =
            "Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True";

        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 6, Section 6-5: Working with Stored Procedures & Parameters ===\n");

            try
            {
                DemoStoredProcedureNoParameters();
                DemoStoredProcedureExplicitParameter();
                DemoStoredProcedureAddWithValue();
                DemoParameterizedSqlQueries();
                DemoOutputParameter();
            }
            catch (SqlException ex)
            {
                PrintSqlSetupHelp(ex);
            }
        }

        /// <summary>
        /// Calls the built-in Northwind stored procedure [Ten Most Expensive Products] (no parameters).
        /// (Student Guide pp. 6-41 to 6-42)
        /// </summary>
        private static void DemoStoredProcedureNoParameters()
        {
            Console.WriteLine("--- 1. Stored Procedure with No Parameters: [Ten Most Expensive Products] ---");

            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.Open();

                using (SqlCommand cmd = new SqlCommand("Ten Most Expensive Products", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string name = dr["TenMostExpensiveProducts"].ToString() ?? string.Empty;
                            decimal price = Convert.ToDecimal(dr["UnitPrice"]);
                            Console.WriteLine($"  {name,-35} {price,10:C}");
                        }
                    }
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Calls Northwind's CustOrderHist stored procedure using an explicitly typed SqlParameter.
        /// (Student Guide p. 6-39)
        /// </summary>
        private static void DemoStoredProcedureExplicitParameter()
        {
            Console.WriteLine("--- 2. Stored Procedure with Explicit SqlParameter: CustOrderHist ('ALFKI') ---");

            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.Open();

                using (SqlCommand cmd = new SqlCommand("CustOrderHist", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Explicitly specifying SqlDbType and Size avoids implicit conversions on SQL Server.
                    cmd.Parameters.Add(new SqlParameter("@CustomerID", SqlDbType.NChar, 5));
                    cmd.Parameters["@CustomerID"].Value = "ALFKI";

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        Console.WriteLine($"  {"Product",-36} {"Total Qty",10}");
                        Console.WriteLine($"  {new string('-', 36)} {new string('-', 10)}");

                        while (dr.Read())
                        {
                            string productName = dr["ProductName"].ToString() ?? string.Empty;
                            int total = Convert.ToInt32(dr["Total"]);
                            Console.WriteLine($"  {productName,-36} {total,10}");
                        }
                    }
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Calls Northwind's CustOrdersOrders stored procedure using Parameters.AddWithValue().
        /// (Student Guide pp. 6-40 & 6-44)
        /// </summary>
        private static void DemoStoredProcedureAddWithValue()
        {
            Console.WriteLine("--- 3. Stored Procedure with AddWithValue(): CustOrdersOrders ('BONAP') ---");

            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.Open();

                using (SqlCommand cmd = new SqlCommand("CustOrdersOrders", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CustomerID", "BONAP");

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        int count = 0;
                        while (dr.Read())
                        {
                            count++;
                            if (count <= 6)
                            {
                                int orderId = dr.GetInt32(0);
                                string orderDate = dr.IsDBNull(1) ? "N/A" : dr.GetDateTime(1).ToString("yyyy-MM-dd");
                                string shipped = dr.IsDBNull(3) ? "Pending" : dr.GetDateTime(3).ToString("yyyy-MM-dd");
                                Console.WriteLine($"  Order #{orderId} | Ordered: {orderDate} | Shipped: {shipped}");
                            }
                        }

                        Console.WriteLine($"  (Showing up to 6 of {count} orders for customer BONAP)");
                    }
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates parameterized ad-hoc SQL queries (safe from SQL injection).
        /// (Student Guide pp. 6-45 to 6-46)
        /// </summary>
        private static void DemoParameterizedSqlQueries()
        {
            Console.WriteLine("--- 4. Parameterized SQL Queries (Employees by Country & Orders by Freight Range) ---");

            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.Open();

                // Example A: Single parameter on Employees (Student Guide p. 6-45)
                string empSql = "SELECT FirstName, LastName, City FROM Employees WHERE Country = @country ORDER BY LastName";
                using (SqlCommand empCmd = new SqlCommand(empSql, cn))
                {
                    empCmd.Parameters.AddWithValue("@country", "USA");

                    Console.WriteLine("  Employees in USA:");
                    using (SqlDataReader dr = empCmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Console.WriteLine($"    {dr["FirstName"]} {dr["LastName"]} ({dr["City"]})");
                        }
                    }
                }

                // Example B: Range query with two typed parameters on Orders (models multi-parameter filtering)
                string orderSql =
                    "SELECT TOP 5 OrderID, CustomerID, Freight " +
                    "FROM Orders " +
                    "WHERE Freight >= @minFreight AND Freight <= @maxFreight " +
                    "ORDER BY Freight DESC";

                using (SqlCommand orderCmd = new SqlCommand(orderSql, cn))
                {
                    orderCmd.Parameters.Add("@minFreight", SqlDbType.Money).Value = 150.00m;
                    orderCmd.Parameters.Add("@maxFreight", SqlDbType.Money).Value = 250.00m;

                    Console.WriteLine("\n  Top 5 Orders with Freight between $150 and $250:");


                    DataTable table = new DataTable();
                    using (SqlDataReader dr = orderCmd.ExecuteReader())
                    {
                        table.Load(dr);

                        //while (dr.Read())
                        //{
                        //    Console.WriteLine(
                        //        $"    Order #{dr["OrderID"]} | Customer: {dr["CustomerID"]} | Freight: {Convert.ToDecimal(dr["Freight"]):C}");
                        //}
                    }

                    foreach (DataRow row in table.Rows)
                    {
                        Console.WriteLine(
                            $"    Order #{row["OrderID"]} | Customer: {row["CustomerID"]} | Freight: {Convert.ToDecimal(row["Freight"]):C}");
                    }
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates ParameterDirection.Output using SQL Server's built-in sp_executesql
        /// so the demo runs on a stock Northwind database without creating custom stored procedures.
        /// (Student Guide p. 6-40)
        /// </summary>
        private static void DemoOutputParameter()
        {
            Console.WriteLine("--- 5. Output Parameter Pattern (ParameterDirection.Output) ---");

            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.Open();

                using (SqlCommand cmd = new SqlCommand("sp_executesql", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@stmt",
                        "SELECT @Count = COUNT(*) FROM Customers WHERE Country = @Country");
                    cmd.Parameters.AddWithValue(
                        "@params",
                        "@Country nvarchar(15), @Count int OUTPUT");
                    cmd.Parameters.AddWithValue("@Country", "Germany");

                    SqlParameter countParam = new SqlParameter("@Count", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(countParam);

                    cmd.ExecuteNonQuery();

                    int germanyCustomers = Convert.ToInt32(countParam.Value);
                    Console.WriteLine($"  Output parameter @Count for Country='Germany': {germanyCustomers} customer(s)");
                }
            }

            Console.WriteLine();
        }

        private static void PrintSqlSetupHelp(SqlException ex)
        {
            Console.WriteLine("[SQL Server Connection Unavailable]");
            Console.WriteLine($"  Details : {ex.Message}");
            Console.WriteLine("  Note    : This demo requires SQL Server with the Northwind database.");
            Console.WriteLine($"  ConnStr : {ConnectionString}");
        }
    }
}
