namespace Section7_5_BindingControlsEfCore.Models
{
    /// <summary>
    /// EF Core entity for the Northwind Customers table.
    /// Only the columns the form displays are mapped (same as the SELECT list in Section 7-3).
    /// </summary>
    public class Customer
    {
        public string CustomerId { get; set; } = null!;
        public string CompanyName { get; set; } = null!;
        public string? ContactName { get; set; }
        public string? Country { get; set; }

        // Navigation property: replaces the "Customers2Orders" DataRelation from Section 7-3.
        // Its NAME ("Orders") is what the detail BindingSource uses as its DataMember.
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
