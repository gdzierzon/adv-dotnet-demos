using System.ComponentModel;

namespace Section7_5_BindingControlsEfCore.Models
{
    /// <summary>
    /// EF Core entity for the Northwind Orders table.
    /// </summary>
    public class Order
    {
        public int OrderId { get; set; }

        // Hidden from the grid: every row would show the selected customer's ID anyway.
        [Browsable(false)]
        public string? CustomerId { get; set; }

        public DateTime? OrderDate { get; set; }
        public DateTime? ShippedDate { get; set; }
        public decimal? Freight { get; set; }
        public string? ShipCity { get; set; }

        // Navigation property back to the parent Customer.
        // [Browsable(false)] stops DataGridView from auto-generating a column for it.
        [Browsable(false)]
        public virtual Customer? Customer { get; set; }
    }
}
