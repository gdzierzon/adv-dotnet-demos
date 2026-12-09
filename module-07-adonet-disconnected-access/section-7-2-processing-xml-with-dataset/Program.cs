using System.Data;
// [NET 10 NOTE]: Use Microsoft.Data.SqlClient (NuGet package) instead of legacy System.Data.SqlClient.
using Microsoft.Data.SqlClient;

namespace Section7_2_ProcessingXmlWithDataSet
{
    class Program
    {
        // [NET 10 NOTE]: Microsoft.Data.SqlClient encrypts by default; local SQL Server requires TrustServerCertificate=True.
        private const string ConnectionString =
            "Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True";

        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 7, Section 7-2: Processing XML Data using a DataSet ===\n");

            string outputDir = Path.Combine(AppContext.BaseDirectory, "XmlOutput");
            Directory.CreateDirectory(outputDir);


            // Load Employees & Shippers from Northwind (falls back to sample data if SQL Server isn't reachable)
            DataSet sourceDs = LoadDataSetFromNorthwindOrFallback();

            // 1. Export XML Schema (.xsd) — Student Guide pp. 7-29 to 7-30
            string schemaPath = Path.Combine(outputDir, "Employees.xsd");
            sourceDs.Tables["Employees"]!.WriteXmlSchema(schemaPath);
            Console.WriteLine($"1. Exported XML Schema   : {schemaPath}");

            // 2. Export individual DataTables using XmlWriteMode.IgnoreSchema (Student Guide p. 7-32)
            //    Models exporting clean data-only XML files per table.
            string employeesXmlPath = Path.Combine(outputDir, "Employees.xml");
            string shippersXmlPath = Path.Combine(outputDir, "Shippers.xml");

            sourceDs.Tables["Employees"]!.WriteXml(employeesXmlPath, XmlWriteMode.IgnoreSchema);
            sourceDs.Tables["Shippers"]!.WriteXml(shippersXmlPath, XmlWriteMode.IgnoreSchema);
            Console.WriteLine($"2. Exported IgnoreSchema : {employeesXmlPath}");
            Console.WriteLine($"   Exported IgnoreSchema : {shippersXmlPath}");

            // 3. Export entire DataSet with inline schema (WriteSchema) & DiffGram (Student Guide p. 7-32)
            string withSchemaPath = Path.Combine(outputDir, "NorthwindWithSchema.xml");
            sourceDs.WriteXml(withSchemaPath, XmlWriteMode.WriteSchema);
            Console.WriteLine($"3. Exported WriteSchema  : {withSchemaPath}");

            // Make a sample edit so the DiffGram captures original vs. current values
            DataSet diffSource = sourceDs.Copy();
            diffSource.AcceptChanges();
            diffSource.Tables["Shippers"]!.Rows[0]["Phone"] = "(503) 555-9999";

            string diffGramPath = Path.Combine(outputDir, "ShippersDiffGram.xml");
            diffSource.WriteXml(diffGramPath, XmlWriteMode.DiffGram);
            Console.WriteLine($"4. Exported DiffGram     : {diffGramPath}\n");

            // 4. Preview GetXml() output (first 18 lines)
            Console.WriteLine("--- Preview of Shippers.xml (IgnoreSchema) ---");
            string[] previewLines = File.ReadAllLines(shippersXmlPath);
            foreach (string line in previewLines.Take(18))
            {
                Console.WriteLine("  " + line);
            }
            if (previewLines.Length > 18)
            {
                Console.WriteLine("  ...");
            }
            Console.WriteLine();

            // 5. Read XML Schema + IgnoreSchema data back into a new DataSet (Student Guide pp. 7-31 & 7-34)
            Console.WriteLine("--- Importing Back: ReadXmlSchema() + ReadXml(IgnoreSchema) ---");
            DataSet importedFromSchema = new DataSet();
            importedFromSchema.ReadXmlSchema(schemaPath);
            importedFromSchema.ReadXml(employeesXmlPath, XmlReadMode.IgnoreSchema);

            DataTable empTable = importedFromSchema.Tables["Employees"]!;
            Console.WriteLine($"  Loaded {empTable.Rows.Count} Employee rows with strongly-typed columns:");
            Console.WriteLine($"  EmployeeID column CLR type: {empTable.Columns["EmployeeID"]!.DataType.Name}");
            foreach (DataRow row in empTable.Rows.Cast<DataRow>().Take(4))
            {
                Console.WriteLine($"    #{row["EmployeeID"]} {row["FirstName"]} {row["LastName"]} - {row["Title"]} ({row["City"]})");
            }
            Console.WriteLine();

            // 6. Read WriteSchema file back directly with ReadXml(ReadSchema) (Student Guide p. 7-34)
            Console.WriteLine("--- Importing Back: ReadXml(ReadSchema) ---");
            DataSet roundTripDs = new DataSet();
            roundTripDs.ReadXml(withSchemaPath, XmlReadMode.ReadSchema);
            foreach (DataTable table in roundTripDs.Tables)
            {
                Console.WriteLine($"  Table '{table.TableName}': {table.Rows.Count} row(s), {table.Columns.Count} column(s)");
            }
        }

        private static DataSet LoadDataSetFromNorthwindOrFallback()
        {
            DataSet ds = new DataSet("NorthwindExport");

            try
            {
                using (SqlConnection cn = new SqlConnection(ConnectionString))
                {
                    SqlDataAdapter daEmp = new SqlDataAdapter(
                        "SELECT EmployeeID, FirstName, LastName, Title, City, Country FROM Employees ORDER BY EmployeeID",
                        cn);
                    daEmp.Fill(ds, "Employees");

                    SqlDataAdapter daShip = new SqlDataAdapter(
                        "SELECT ShipperID, CompanyName, Phone FROM Shippers ORDER BY ShipperID",
                        cn);
                    daShip.Fill(ds, "Shippers");
                }

                Console.WriteLine("[Connected to SQL Server Northwind: loaded Employees & Shippers]\n");
                return ds;
            }
            catch (SqlException ex)
            {
                Console.WriteLine("[SQL Server Unavailable — Using In-Memory Sample Employees & Shippers]");
                Console.WriteLine($"  (Reason: {ex.Message})\n");

                DataTable emp = ds.Tables.Add("Employees");
                emp.Columns.Add("EmployeeID", typeof(int));
                emp.Columns.Add("FirstName", typeof(string));
                emp.Columns.Add("LastName", typeof(string));
                emp.Columns.Add("Title", typeof(string));
                emp.Columns.Add("City", typeof(string));
                emp.Columns.Add("Country", typeof(string));
                emp.Rows.Add(1, "Nancy", "Davolio", "Sales Representative", "Seattle", "USA");
                emp.Rows.Add(2, "Andrew", "Fuller", "Vice President, Sales", "Tacoma", "USA");
                emp.Rows.Add(3, "Janet", "Leverling", "Sales Representative", "Kirkland", "USA");

                DataTable ship = ds.Tables.Add("Shippers");
                ship.Columns.Add("ShipperID", typeof(int));
                ship.Columns.Add("CompanyName", typeof(string));
                ship.Columns.Add("Phone", typeof(string));
                ship.Rows.Add(1, "Speedy Express", "(503) 555-9831");
                ship.Rows.Add(2, "United Package", "(503) 555-3199");
                ship.Rows.Add(3, "Federal Shipping", "(503) 555-9931");

                return ds;
            }
        }
    }
}
