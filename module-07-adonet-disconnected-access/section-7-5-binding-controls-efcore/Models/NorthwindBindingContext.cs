using Microsoft.EntityFrameworkCore;

namespace Section7_5_BindingControlsEfCore.Models
{
    /// <summary>
    /// DbContext for the binding demo. Plays the role the DataSet played in Section 7-3:
    /// it holds the loaded Customers/Orders in memory and knows how they relate.
    /// </summary>
    public class NorthwindBindingContext : DbContext
    {
        // [NET 10 NOTE]: EF Core uses Microsoft.Data.SqlClient, which encrypts by default.
        // Local classroom SQL Server instances require TrustServerCertificate=True.
        public const string DefaultConnectionString =
            "Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True";

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Order> Orders => Set<Order>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(DefaultConnectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customers");
                entity.HasKey(e => e.CustomerId);
                entity.Property(e => e.CustomerId).HasColumnName("CustomerID").HasMaxLength(5).IsFixedLength();
                entity.Property(e => e.CompanyName).HasMaxLength(40).IsRequired();
                entity.Property(e => e.ContactName).HasMaxLength(30);
                entity.Property(e => e.Country).HasMaxLength(15);
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("Orders");
                entity.HasKey(e => e.OrderId);
                entity.Property(e => e.OrderId).HasColumnName("OrderID");
                entity.Property(e => e.CustomerId).HasColumnName("CustomerID").HasMaxLength(5).IsFixedLength();
                entity.Property(e => e.Freight).HasColumnType("money");
                entity.Property(e => e.ShipCity).HasMaxLength(15);

                // The EF Core equivalent of: new DataRelation("Customers2Orders", Customers.CustomerID, Orders.CustomerID)
                entity.HasOne(o => o.Customer)
                      .WithMany(c => c.Orders)
                      .HasForeignKey(o => o.CustomerId);
            });
        }
    }
}
