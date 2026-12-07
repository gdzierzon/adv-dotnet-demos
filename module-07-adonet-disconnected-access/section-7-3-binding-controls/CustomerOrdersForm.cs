using System.Data;
// [NET 10 NOTE]: Use Microsoft.Data.SqlClient (NuGet package) instead of legacy System.Data.SqlClient.
using Microsoft.Data.SqlClient;

namespace Section7_3_BindingControls
{
    /// <summary>
    /// Demonstrates WinForms data binding (Student Guide Section 7-3):
    ///   - Complex list binding: ComboBox with DataSource, DisplayMember, ValueMember
    ///   - Master-detail BindingSource navigation: Customers -> Orders in DataGridView
    ///   - Simple binding: SelectedValue and TextBox bindings
    /// </summary>
    public partial class CustomerOrdersForm : Form
    {
        // [NET 10 NOTE]: Microsoft.Data.SqlClient encrypts by default; local SQL Server requires TrustServerCertificate=True.
        private const string ConnectionString =
            "Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True";

        private readonly DataSet _ds = new DataSet("NorthwindMasterDetail");
        private readonly BindingSource _customersBindingSource = new BindingSource();
        private readonly BindingSource _ordersBindingSource = new BindingSource();

        public CustomerOrdersForm()
        {
            InitializeComponent();
        }

        private void CustomerOrdersForm_Load(object? sender, EventArgs e)
        {
            LoadDataOrFallback();

            // 1. Define a 1:M DataRelation between Customers and Orders in the DataSet.
            DataTable customersTable = _ds.Tables["Customers"]!;
            DataTable ordersTable = _ds.Tables["Orders"]!;

            DataRelation custOrdersRel = new DataRelation(
                "Customers2Orders",
                customersTable.Columns["CustomerID"]!,
                ordersTable.Columns["CustomerID"]!);
            _ds.Relations.Add(custOrdersRel);

            // 2. Wire master BindingSource -> Customers table.
            _customersBindingSource.DataSource = _ds;
            _customersBindingSource.DataMember = "Customers";

            // 3. Wire detail BindingSource -> master BindingSource + DataRelation name.
            //    Selecting a customer automatically filters the detail DataGridView!
            _ordersBindingSource.DataSource = _customersBindingSource;
            _ordersBindingSource.DataMember = "Customers2Orders";

            // 4. Complex list binding on ComboBox (Student Guide pp. 7-37 to 7-39).
            //    Set DisplayMember/ValueMember BEFORE DataSource to avoid intermediate SelectedIndexChanged events.
            cboCustomers.DisplayMember = "CompanyName";
            cboCustomers.ValueMember = "CustomerID";
            cboCustomers.DataSource = _customersBindingSource;

            // 5. Simple data binding on TextBoxes (binds single column from current row).
            txtContactName.DataBindings.Add("Text", _customersBindingSource, "ContactName");
            txtCountry.DataBindings.Add("Text", _customersBindingSource, "Country");

            // 6. Complex grid binding on DataGridView.
            dgvOrders.DataSource = _ordersBindingSource;

            UpdateSelectionSummary();
        }

        private void cboCustomers_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateSelectionSummary();
        }

        private void UpdateSelectionSummary()
        {
            if (cboCustomers.SelectedValue is string customerId)
            {
                txtCustomerId.Text = customerId;
                lblOrdersHeader.Text = $"Orders for {cboCustomers.Text} ({_ordersBindingSource.Count} order(s)):";
            }
        }

        private void LoadDataOrFallback()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(ConnectionString))
                {
                    SqlDataAdapter daCustomers = new SqlDataAdapter(
                        "SELECT CustomerID, CompanyName, ContactName, Country FROM Customers ORDER BY CompanyName",
                        cn);
                    daCustomers.Fill(_ds, "Customers");

                    SqlDataAdapter daOrders = new SqlDataAdapter(
                        "SELECT OrderID, CustomerID, OrderDate, ShippedDate, Freight, ShipCity FROM Orders ORDER BY OrderDate DESC",
                        cn);
                    daOrders.Fill(_ds, "Orders");
                }

                lblStatus.Text = "Data Source: Live SQL Server (Northwind)";
            }
            catch (SqlException ex)
            {
                // Graceful fallback so the instructor can still demonstrate WinForms binding offline.
                lblStatus.Text = $"Data Source: Offline Sample Data ({ex.Message})";

                DataTable customers = _ds.Tables.Add("Customers");
                customers.Columns.Add("CustomerID", typeof(string));
                customers.Columns.Add("CompanyName", typeof(string));
                customers.Columns.Add("ContactName", typeof(string));
                customers.Columns.Add("Country", typeof(string));
                customers.Rows.Add("ALFKI", "Alfreds Futterkiste", "Maria Anders", "Germany");
                customers.Rows.Add("ANATR", "Ana Trujillo Emparedados", "Ana Trujillo", "Mexico");
                customers.Rows.Add("BONAP", "Bon app'", "Laurence Lebihan", "France");

                DataTable orders = _ds.Tables.Add("Orders");
                orders.Columns.Add("OrderID", typeof(int));
                orders.Columns.Add("CustomerID", typeof(string));
                orders.Columns.Add("OrderDate", typeof(DateTime));
                orders.Columns.Add("Freight", typeof(decimal));
                orders.Columns.Add("ShipCity", typeof(string));
                orders.Rows.Add(10643, "ALFKI", new DateTime(1997, 8, 25), 29.46m, "Berlin");
                orders.Rows.Add(10692, "ALFKI", new DateTime(1997, 10, 3), 61.02m, "Berlin");
                orders.Rows.Add(10308, "ANATR", new DateTime(1996, 9, 18), 1.61m, "México D.F.");
                orders.Rows.Add(10331, "BONAP", new DateTime(1996, 10, 16), 10.19m, "Marseille");
                orders.Rows.Add(10340, "BONAP", new DateTime(1996, 10, 29), 166.31m, "Marseille");
            }
        }
    }
}
