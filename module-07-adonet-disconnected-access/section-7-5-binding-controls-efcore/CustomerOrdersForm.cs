// [NET 10 NOTE]: Use Microsoft.Data.SqlClient (NuGet package) instead of legacy System.Data.SqlClient.
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Section7_5_BindingControlsEfCore.Models;

namespace Section7_5_BindingControlsEfCore
{
    /// <summary>
    /// Same WinForms data binding as Section 7-3, but backed by EF Core entities instead of a DataSet:
    ///   - Complex list binding: ComboBox with DataSource, DisplayMember, ValueMember
    ///   - Master-detail BindingSource navigation: Customers -> Orders in DataGridView
    ///   - Simple binding: SelectedValue and TextBox bindings
    /// </summary>
    //
    // DataSet (Section 7-3)                 EF Core (this demo)
    // ------------------------------------  ---------------------------------------------
    // DataSet                               NorthwindBindingContext (DbContext)
    // DataTable "Customers"                 DbSet<Customer> -> Local.ToBindingList()
    // SqlDataAdapter.Fill                   LINQ query + Load()
    // DataRelation "Customers2Orders"       Customer.Orders navigation property
    // DataMember = "Customers2Orders"       DataMember = "Orders"
    public partial class CustomerOrdersForm : Form
    {
        // WinForms pattern: one DbContext for the lifetime of the form, disposed when the form closes.
        // It keeps tracking the loaded entities, just like the DataSet held its rows in memory.
        private readonly NorthwindBindingContext _db = new NorthwindBindingContext();
        private readonly BindingSource _customersBindingSource = new BindingSource();
        private readonly BindingSource _ordersBindingSource = new BindingSource();

        public CustomerOrdersForm()
        {
            InitializeComponent();
        }

        private void CustomerOrdersForm_Load(object? sender, EventArgs e)
        {
            LoadDataOrFallback();

            // 1. No DataRelation to build: the Customer -> Orders relationship lives in the model
            //    (NorthwindBindingContext.OnModelCreating) and the Customer.Orders navigation property.

            // 2. Wire master BindingSource -> the context's local Customers.
            //    Local.ToBindingList() is a live BindingList<Customer> kept in sync with the change tracker
            //    (an entity added or removed through either side shows up in the other).
            _customersBindingSource.DataSource = _db.Customers.Local.ToBindingList();

            // 3. Wire detail BindingSource -> master BindingSource + navigation property name.
            //    Selecting a customer automatically shows that customer's Orders collection!
            //_ordersBindingSource.DataSource = _db.Orders.Local.ToBindingList();
            _ordersBindingSource.DataSource = _customersBindingSource;
            _ordersBindingSource.DataMember = nameof(Customer.Orders);

            // 4. Complex list binding on ComboBox. Property names replace column names,
            //    so nameof() gives compile-time checking that DataSet strings never had.
            //    Set DisplayMember/ValueMember BEFORE DataSource to avoid intermediate SelectedIndexChanged events.
            cboCustomers.DisplayMember = nameof(Customer.CompanyName);
            cboCustomers.ValueMember = nameof(Customer.CustomerId);
            cboCustomers.DataSource = _customersBindingSource;

            // 5. Simple data binding on TextBoxes (binds one property of the current entity).
            txtContactName.DataBindings.Add("Text", _customersBindingSource, nameof(Customer.ContactName));
            txtCountry.DataBindings.Add("Text", _customersBindingSource, nameof(Customer.Country));

            // 6. Complex grid binding on DataGridView.
            //    Columns are generated from Order's public properties; [Browsable(false)] hides the navigation property.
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

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _db.Dispose();
            base.OnFormClosed(e);
        }

        private void LoadDataOrFallback()
        {
            try
            {
                // One query replaces both SqlDataAdapter.Fill calls.
                // Include() loads each customer's orders (sorted newest first) into Customer.Orders.
                // Load() runs the query and starts tracking the results without returning a list:
                // they go into _db.Customers.Local, which the form binds to.
                _db.Customers
                   .Include(c => c.Orders.OrderByDescending(o => o.OrderDate))
                   .OrderBy(c => c.CompanyName)
                   .Load();

                lblStatus.Text = "Data Source: Live SQL Server (Northwind) via EF Core";
            }
            catch (SqlException ex)
            {
                // Graceful fallback so the instructor can still demonstrate WinForms binding offline.
                lblStatus.Text = $"Data Source: Offline Sample Data ({ex.Message})";

                // No database needed: build the object graph in memory and Attach it.
                // Attach tracks the customers AND their orders as Unchanged, so they appear in Local.
                _db.ChangeTracker.Clear();
                _db.Customers.AttachRange(
                    new Customer
                    {
                        CustomerId = "ALFKI", CompanyName = "Alfreds Futterkiste", ContactName = "Maria Anders", Country = "Germany",
                        Orders =
                        {
                            new Order { OrderId = 10692, OrderDate = new DateTime(1997, 10, 3), Freight = 61.02m, ShipCity = "Berlin" },
                            new Order { OrderId = 10643, OrderDate = new DateTime(1997, 8, 25), Freight = 29.46m, ShipCity = "Berlin" }
                        }
                    },
                    new Customer
                    {
                        CustomerId = "ANATR", CompanyName = "Ana Trujillo Emparedados", ContactName = "Ana Trujillo", Country = "Mexico",
                        Orders =
                        {
                            new Order { OrderId = 10308, OrderDate = new DateTime(1996, 9, 18), Freight = 1.61m, ShipCity = "México D.F." }
                        }
                    },
                    new Customer
                    {
                        CustomerId = "BONAP", CompanyName = "Bon app'", ContactName = "Laurence Lebihan", Country = "France",
                        Orders =
                        {
                            new Order { OrderId = 10340, OrderDate = new DateTime(1996, 10, 29), Freight = 166.31m, ShipCity = "Marseille" },
                            new Order { OrderId = 10331, OrderDate = new DateTime(1996, 10, 16), Freight = 10.19m, ShipCity = "Marseille" }
                        }
                    });
            }
        }
    }
}
