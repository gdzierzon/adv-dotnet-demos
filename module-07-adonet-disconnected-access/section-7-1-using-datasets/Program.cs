using System.Data;
// [NET 10 NOTE]: Use Microsoft.Data.SqlClient (NuGet package) instead of legacy System.Data.SqlClient.
using Microsoft.Data.SqlClient;

namespace Section7_1_UsingDataSets
{
    class Program
    {
        // [NET 10 NOTE]: Microsoft.Data.SqlClient encrypts by default; local SQL Server requires TrustServerCertificate=True.
        private const string ConnectionString =
            "Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True";

        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 7, Section 7-1: Using DataSets ===\n");

            // Part 1 runs entirely in memory (no SQL Server required).
            DemoManualDataTable();

            // Parts 2-5 connect to Northwind; caught cleanly if SQL Server is unavailable.
            try
            {
                DemoLoadTableFromDataReader();
                DemoDataAdapterDataViewAndRelation();
                DemoCommandBuilderAndEventsSafe();
            }
            catch (SqlException ex)
            {
                PrintSqlSetupHelp(ex);
            }
        }

        /// <summary>
        /// Builds a DataTable manually in memory with PrimaryKey, AllowDBNull, Expression column,
        /// NewRow(), edits, and Delete() with RowState inspection.
        /// (Student Guide pp. 7-5 to 7-9)
        /// </summary>
        private static void DemoManualDataTable()
        {
            Console.WriteLine("--- 1. Building & Manipulating a DataTable Manually (In-Memory) ---");

            DataSet ds = new DataSet("TrainingPortal");
            DataTable dt = ds.Tables.Add("Users");

            DataColumn idCol = dt.Columns.Add("UserID", typeof(string));
            DataColumn nameCol = dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("HoursLogged", typeof(int));
            dt.Columns.Add("Rate", typeof(decimal));
            // Calculated Expression column automatically recomputes whenever HoursLogged or Rate changes.
            dt.Columns.Add("TotalCost", typeof(decimal), "HoursLogged * Rate");

            dt.PrimaryKey = new DataColumn[] { idCol };
            nameCol.AllowDBNull = false;

            // Add rows via NewRow()
            AddUserRow(dt, "U101", "Alice Carter", 12, 85.00m);
            AddUserRow(dt, "U102", "Brian Cho", 8, 95.00m);
            AddUserRow(dt, "U103", "Carmen Diaz", 15, 90.00m);

            // AcceptChanges() marks all rows as Unchanged (baseline).
            dt.AcceptChanges();

            // Edit a row
            foreach (DataRow dr in dt.Rows)
            {
                dr["Name"] = dr["Name"].ToString()!.ToUpperInvariant();
            }

            // Delete row 0 (marks RowState = Deleted until AcceptChanges/Update)
            dt.Rows[0].Delete();

            Console.WriteLine("  Row states after editing all rows and deleting row 0:");
            foreach (DataRow dr in dt.Rows)
            {
                if (dr.RowState == DataRowState.Deleted)
                {
                    Console.WriteLine(
                        $"    {dr["UserID", DataRowVersion.Original]} | {dr["Name", DataRowVersion.Original],-15} | State: {dr.RowState}");
                }
                else
                {
                    Console.WriteLine(
                        $"    {dr["UserID"]} | {dr["Name"],-15} | Total: {Convert.ToDecimal(dr["TotalCost"]),9:C} | State: {dr.RowState}");
                }
            }

            Console.WriteLine();
        }

        private static void AddUserRow(DataTable dt, string id, string name, int hours, decimal rate)
        {
            DataRow dr = dt.NewRow();
            dr["UserID"] = id;
            dr["Name"] = name;
            dr["HoursLogged"] = hours;
            dr["Rate"] = rate;
            dt.Rows.Add(dr);
        }

        /// <summary>
        /// Loads a DataTable directly from a SqlDataReader using DataTable.Load().
        /// (Student Guide p. 7-7)
        /// </summary>
        private static void DemoLoadTableFromDataReader()
        {
            Console.WriteLine("--- 2. Loading a DataTable from a SqlDataReader (Shippers) ---");

            DataSet ds = new DataSet("NorthwindCache");

            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ShipperID, CompanyName, Phone FROM Shippers", cn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable("Shippers");
                    dt.Load(reader);
                    ds.Tables.Add(dt);
                }
            }

            // Connection is now closed — iterate the disconnected DataTable.
            foreach (DataRow dr in ds.Tables["Shippers"]!.Rows)
            {
                Console.WriteLine($"  #{dr["ShipperID"]} {dr["CompanyName"],-20} | Phone: {dr["Phone"]}");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Uses SqlDataAdapter to fill Customers and Orders into a single DataSet,
        /// demonstrates DataView filtering/sorting, and navigates a DataRelation via GetChildRows().
        /// (Student Guide pp. 7-11 to 7-13, 7-23 to 7-26)
        /// </summary>
        private static void DemoDataAdapterDataViewAndRelation()
        {
            Console.WriteLine("--- 3. SqlDataAdapter, DataView & DataRelation (Customers -> Orders) ---");

            DataSet ds = new DataSet("NorthwindOrders");

            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                // SqlDataAdapter automatically opens and closes the connection when Fill() is called.
                SqlDataAdapter daCustomers = new SqlDataAdapter(
                    "SELECT CustomerID, CompanyName, Country, City FROM Customers", cn);
                daCustomers.Fill(ds, "Customers");

                SqlDataAdapter daOrders = new SqlDataAdapter(
                    "SELECT OrderID, CustomerID, OrderDate, Freight FROM Orders", cn);
                daOrders.Fill(ds, "Orders");
            }

            DataTable dtCustomers = ds.Tables["Customers"]!;
            DataTable dtOrders = ds.Tables["Orders"]!;

            // DataView: filter and sort without copying rows (Student Guide p. 7-23)
            DataView germanyView = dtCustomers.DefaultView;
            germanyView.RowFilter = "Country = 'Germany'";
            germanyView.Sort = "CompanyName ASC";

            Console.WriteLine($"  DataView (Country = 'Germany', sorted by CompanyName) — {germanyView.Count} matches (showing 5):");
            for (int i = 0; i < Math.Min(5, germanyView.Count); i++)
            {
                DataRowView rowView = germanyView[i];
                Console.WriteLine($"    {rowView["CustomerID"]} - {rowView["CompanyName"]} ({rowView["City"]})");
            }

            // DataRelation: 1:M parent/child navigation (Student Guide pp. 7-24 to 7-26)
            DataRelation custToOrders = new DataRelation(
                "Customers2Orders",
                dtCustomers.Columns["CustomerID"]!,
                dtOrders.Columns["CustomerID"]!);
            ds.Relations.Add(custToOrders);

            DataRow[] matches = dtCustomers.Select("CustomerID = 'ALFKI'");
            if (matches.Length == 1)
            {
                DataRow alfki = matches[0];
                DataRow[] childOrders = alfki.GetChildRows("Customers2Orders");
                Console.WriteLine($"\n  DataRelation GetChildRows for ALFKI ({alfki["CompanyName"]}): {childOrders.Length} orders");

                foreach (DataRow order in childOrders.Take(4))
                {
                    DateTime? orderDate = order["OrderDate"] == DBNull.Value ? null : Convert.ToDateTime(order["OrderDate"]);
                    Console.WriteLine(
                        $"    Order #{order["OrderID"]} | Date: {orderDate?.ToString("yyyy-MM-dd") ?? "N/A"} | Freight: {Convert.ToDecimal(order["Freight"]):C}");
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates SqlCommandBuilder, RowUpdated event, and ContinueUpdateOnError
        /// inside a rolled-back transaction so Northwind is never modified.
        /// (Student Guide pp. 7-14 to 7-22)
        /// </summary>
        private static void DemoCommandBuilderAndEventsSafe()
        {
            Console.WriteLine("--- 4. SqlCommandBuilder & RowUpdated Event (Safely Rolled Back) ---");

            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    SqlCommand selectCmd = new SqlCommand("SELECT ShipperID, CompanyName, Phone FROM Shippers", cn, tx);
                    SqlDataAdapter da = new SqlDataAdapter(selectCmd);

                    // SqlCommandBuilder inspects the primary key and generates INSERT, UPDATE, and DELETE commands.
                    using (SqlCommandBuilder cb = new SqlCommandBuilder(da))
                    {
                        Console.WriteLine($"  Generated INSERT SQL: {cb.GetInsertCommand().CommandText}");

                        DataSet ds = new DataSet();
                        da.Fill(ds, "Shippers");

                        // Add a new disconnected row
                        DataTable shippersTable = ds.Tables["Shippers"]!;
                        DataRow newRow = shippersTable.NewRow();
                        newRow["CompanyName"] = "Disconnected Express";
                        newRow["Phone"] = "(503) 555-0188";
                        shippersTable.Rows.Add(newRow);

                        da.ContinueUpdateOnError = true;
                        da.RowUpdated += (sender, args) =>
                        {
                            Console.WriteLine(
                                $"  [RowUpdated] StatementType={args.StatementType}, Status={args.Status}, RowsAffected={args.RecordsAffected}");
                        };

                        // Enlist generated commands in our classroom rollback transaction
                        da.InsertCommand = cb.GetInsertCommand();
                        da.InsertCommand.Transaction = tx;

                        int affected = da.Update(ds, "Shippers");
                        Console.WriteLine($"  DataAdapter.Update() reported {affected} updated row(s).");

                        if (shippersTable.HasErrors)
                        {
                            foreach (DataRow errRow in shippersTable.GetErrors())
                            {
                                Console.WriteLine($"  Row Error: {errRow.RowError}");
                                errRow.ClearErrors();
                            }
                        }
                    }

                    tx.Rollback();
                    Console.WriteLine("  Transaction rolled back — Northwind remains unchanged.");
                }
            }

            Console.WriteLine();
        }

        private static void PrintSqlSetupHelp(SqlException ex)
        {
            Console.WriteLine("[SQL Server Connection Unavailable — Skipped Parts 2-4]");
            Console.WriteLine($"  Details : {ex.Message}");
            Console.WriteLine($"  ConnStr : {ConnectionString}");
        }
    }
}
