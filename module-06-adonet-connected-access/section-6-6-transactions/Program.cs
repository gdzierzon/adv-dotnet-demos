using System.Data;
using System.Transactions;
// [NET 10 NOTE]: Use Microsoft.Data.SqlClient (NuGet package) instead of legacy System.Data.SqlClient.
using Microsoft.Data.SqlClient;
// Resolve ambiguity between System.Data.IsolationLevel and System.Transactions.IsolationLevel.
using DataIsolationLevel = System.Data.IsolationLevel;
using TxIsolationLevel = System.Transactions.IsolationLevel;

namespace Section6_6_Transactions
{
    class Program
    {
        // [NET 10 NOTE]: Microsoft.Data.SqlClient encrypts by default; local SQL Server requires TrustServerCertificate=True.
        private const string ConnectionString =
            "Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True";

        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 6, Section 6-6: Transactions ===\n");

            PrintIsolationLevelReference();

            try
            {
                DemoExplicitSqlTransactionWithSavepoint();
                DemoTransactionScopeAutoRollback();
            }
            catch (SqlException ex)
            {
                PrintSqlSetupHelp(ex);
            }
        }

        /// <summary>
        /// Prints the transaction isolation level trade-off matrix from Student Guide p. 6-51.
        /// Runs even without a SQL Server connection.
        /// </summary>
        private static void PrintIsolationLevelReference()
        {
            Console.WriteLine("--- Isolation Level Reference (Student Guide p. 6-51) ---");
            Console.WriteLine($"  {"IsolationLevel",-18} {"Dirty Read",-12} {"Non-Repeat.",-13} {"Phantom",-10} {"Concurrency"}");
            Console.WriteLine($"  {new string('-', 18)} {new string('-', 12)} {new string('-', 13)} {new string('-', 10)} {new string('-', 12)}");
            Console.WriteLine($"  {"ReadUncommitted",-18} {"Yes",-12} {"Yes",-13} {"Yes",-10} {"Excellent"}");
            Console.WriteLine($"  {"ReadCommitted*",-18} {"No",-12} {"Yes",-13} {"Yes",-10} {"Good (default)"}");
            Console.WriteLine($"  {"RepeatableRead",-18} {"No",-12} {"No",-13} {"Yes",-10} {"Poor"}");
            Console.WriteLine($"  {"Serializable",-18} {"No",-12} {"No",-13} {"No",-10} {"Lowest"}");
            Console.WriteLine("  (* ReadCommitted is the default for SqlConnection.BeginTransaction())\n");
        }

        /// <summary>
        /// Demonstrates SqlTransaction with IsolationLevel.ReadCommitted, Save() savepoints,
        /// partial rollback to savepoint, and final Rollback() so Northwind stays clean.
        /// (Student Guide pp. 6-48 & 6-52)
        /// </summary>
        private static void DemoExplicitSqlTransactionWithSavepoint()
        {
            Console.WriteLine("--- 1. Explicit SqlTransaction & Savepoint Demo ---");

            using (SqlConnection cn = new SqlConnection(ConnectionString))
            {
                cn.Open();

                SqlTransaction tx = cn.BeginTransaction(DataIsolationLevel.ReadCommitted);

                try
                {
                    // Step 1: Insert a temporary shipper within the transaction.
                    using (SqlCommand insertCmd = new SqlCommand(
                        "INSERT INTO Shippers (CompanyName, Phone) VALUES ('Demo Freight Co.', '(503) 555-0100')",
                        cn, tx))
                    {
                        insertCmd.ExecuteNonQuery();
                        Console.WriteLine("  Step 1: Inserted 'Demo Freight Co.' inside transaction.");
                    }

                    // Step 2: Create a SQL Server savepoint before a risky update.
                    tx.Save("AfterInsert");
                    Console.WriteLine("  Step 2: Created savepoint 'AfterInsert'.");

                    // Step 3: Perform a second modification.
                    using (SqlCommand updateCmd = new SqlCommand(
                        "UPDATE Shippers SET Phone = '(999) 000-0000' WHERE CompanyName = 'Demo Freight Co.'",
                        cn, tx))
                    {
                        updateCmd.ExecuteNonQuery();
                        Console.WriteLine("  Step 3: Updated phone to '(999) 000-0000'.");
                    }

                    // Step 4: Roll back ONLY to the savepoint — keeps Step 1, undoes Step 3.
                    tx.Rollback("AfterInsert");
                    Console.WriteLine("  Step 4: Rolled back to savepoint 'AfterInsert'.");

                    using (SqlCommand verifyCmd = new SqlCommand(
                        "SELECT Phone FROM Shippers WHERE CompanyName = 'Demo Freight Co.'",
                        cn, tx))
                    {
                        string? phone = verifyCmd.ExecuteScalar()?.ToString();
                        Console.WriteLine($"  Verified phone inside transaction: {phone}");
                    }

                    // In production code, you would commit here:
                    // tx.Commit();

                    // Classroom safety: roll back the entire demo transaction so Northwind is never mutated.
                    tx.Rollback();
                    Console.WriteLine("  Final Rollback() executed — Northwind remains unchanged.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  Error occurred ({ex.Message}); rolling back transaction.");
                    tx.Rollback();
                }
                finally
                {
                    tx.Dispose();
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates TransactionScope (System.Transactions), which automatically enlists
        /// connections opened inside the scope and rolls back if Complete() is not called.
        /// (Student Guide pp. 6-53 to 6-56)
        /// </summary>
        private static void DemoTransactionScopeAutoRollback()
        {
            Console.WriteLine("--- 2. TransactionScope Demo (Automatic Rollback Without Complete()) ---");

            // [NET 10 NOTE]: System.Transactions is built into .NET 10 (no separate assembly reference needed).
            // Default TransactionScope isolation is Serializable; overriding with ReadCommitted avoids excess locking.
            // Distributed transactions (MSDTC) are Windows-only and opt-in via TransactionManager.ImplicitDistributedTransactions = true.
            TransactionOptions options = new TransactionOptions
            {
                IsolationLevel = TxIsolationLevel.ReadCommitted,
                Timeout = TimeSpan.FromSeconds(30)
            };

            string originalPhone;
            using (SqlConnection checkCn = new SqlConnection(ConnectionString))
            {
                checkCn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Phone FROM Shippers WHERE ShipperID = 1", checkCn))
                {
                    originalPhone = cmd.ExecuteScalar()?.ToString() ?? string.Empty;
                }
            }
            Console.WriteLine($"  Shipper #1 phone before TransactionScope : {originalPhone}");

            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, options))
            {
                // Any SqlConnection opened inside the TransactionScope is automatically enlisted.
                using (SqlConnection cn = new SqlConnection(ConnectionString))
                {
                    cn.Open();

                    using (SqlCommand updateCmd = new SqlCommand(
                        "UPDATE Shippers SET Phone = '(503) 555-9999' WHERE ShipperID = 1", cn))
                    {
                        updateCmd.ExecuteNonQuery();
                    }

                    using (SqlCommand readCmd = new SqlCommand(
                        "SELECT Phone FROM Shippers WHERE ShipperID = 1", cn))
                    {
                        Console.WriteLine($"  Shipper #1 phone inside TransactionScope : {readCmd.ExecuteScalar()}");
                    }
                }

                // To commit a TransactionScope in production, call:
                // scope.Complete();
                Console.WriteLine("  Leaving TransactionScope WITHOUT calling scope.Complete()...");
            } // Automatically aborts/rolls back on Dispose() because Complete() was not called!

            using (SqlConnection verifyCn = new SqlConnection(ConnectionString))
            {
                verifyCn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Phone FROM Shippers WHERE ShipperID = 1", verifyCn))
                {
                    Console.WriteLine($"  Shipper #1 phone after TransactionScope  : {cmd.ExecuteScalar()} (restored!)");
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
