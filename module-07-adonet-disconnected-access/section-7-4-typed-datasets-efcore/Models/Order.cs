namespace Section7_4_TypedDataSetsEfCore.Models
{
    /// <summary>
    /// Strongly-typed EF Core entity mapping to the Northwind Orders table.
    /// </summary>
    public class Order
    {
        public int OrderId { get; set; }
        public string? CustomerId { get; set; }
        public DateTime? OrderDate { get; set; }
        public DateTime? ShippedDate { get; set; }
        public decimal? Freight { get; set; }
        public string? ShipCity { get; set; }
        public string? ShipCountry { get; set; }

        // Navigation property back to parent Customer
        public virtual Customer? Customer { get; set; }
    }
}
