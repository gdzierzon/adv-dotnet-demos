namespace Section7_4_TypedDataSetsEfCore.Models
{
    /// <summary>
    /// Strongly-typed EF Core entity mapping to the Northwind Customers table.
    /// Replaces legacy Typed DataSet CustomersRow wrapper classes from .NET Framework.
    /// </summary>
    public class Customer
    {
        public string CustomerId { get; set; } = null!;
        public string CompanyName { get; set; } = null!;
        public string? ContactName { get; set; }
        public string? ContactTitle { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? Phone { get; set; }

        // Navigation property: replaces legacy DataRelation / GetOrdersRows()
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
