using Microsoft.EntityFrameworkCore;

namespace Section7_4_TypedDataSetsEfCore.Models
{
    // [NET 10 NOTE]: Typed DataSets (.xsd visual designer & TableAdapters) from Student Guide §7-4
    // do NOT exist in .NET 10. Entity Framework Core 10 (DbContext + DbSet<T>) is the official
    // replacement for strongly-typed, compile-time-checked database access.
    //
    // To scaffold models automatically from an existing SQL Server database in .NET 10, run:
    //   dotnet ef dbcontext scaffold "Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -o Models -t Customers -t Orders
    public class NorthwindDemoContext : DbContext
    {
        // [NET 10 NOTE]: EF Core uses Microsoft.Data.SqlClient under the hood, which encrypts by default.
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
                entity.Property(e => e.ContactTitle).HasMaxLength(30);
                entity.Property(e => e.City).HasMaxLength(15);
                entity.Property(e => e.Country).HasMaxLength(15);
                entity.Property(e => e.Phone).HasMaxLength(24);
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("Orders");
                entity.HasKey(e => e.OrderId);
                entity.Property(e => e.OrderId).HasColumnName("OrderID");
                entity.Property(e => e.CustomerId).HasColumnName("CustomerID").HasMaxLength(5).IsFixedLength();
                entity.Property(e => e.Freight).HasColumnType("money");
                entity.Property(e => e.ShipCity).HasMaxLength(15);
                entity.Property(e => e.ShipCountry).HasMaxLength(15);

                entity.HasOne(o => o.Customer)
                      .WithMany(c => c.Orders)
                      .HasForeignKey(o => o.CustomerId);
            });
        }
    }
}
