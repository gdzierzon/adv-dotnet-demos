using Microsoft.EntityFrameworkCore;

namespace Section9_4_LinqToAdoNet.Models
{
    // [NET 10 NOTE]: LINQ to SQL (System.Data.Linq, .dbml designer, sqlmetal.exe) and Typed DataSets
    // do NOT exist in .NET 10. Entity Framework Core 10 (DbContext + DbSet<T>) replaces both.
    public class NorthwindLinqContext : DbContext
    {
        // [NET 10 NOTE]: EF Core uses Microsoft.Data.SqlClient, which encrypts connections by default.
        // Local classroom SQL Server instances require TrustServerCertificate=True.
        public const string DefaultConnectionString =
            "Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True";

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<Shipper> Shippers => Set<Shipper>();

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
                entity.Property(e => e.City).HasMaxLength(15);
                entity.Property(e => e.Country).HasMaxLength(15);
            });

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("Employees");
                entity.HasKey(e => e.EmployeeId);
                entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
                entity.Property(e => e.FirstName).HasMaxLength(10).IsRequired();
                entity.Property(e => e.LastName).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Title).HasMaxLength(30);
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("Orders");
                entity.HasKey(e => e.OrderId);
                entity.Property(e => e.OrderId).HasColumnName("OrderID");
                entity.Property(e => e.CustomerId).HasColumnName("CustomerID").HasMaxLength(5).IsFixedLength();
                entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
                entity.Property(e => e.Freight).HasColumnType("money");
                entity.Property(e => e.ShipCountry).HasMaxLength(15);

                entity.HasOne(o => o.Customer)
                      .WithMany(c => c.Orders)
                      .HasForeignKey(o => o.CustomerId);

                entity.HasOne(o => o.Employee)
                      .WithMany(e => e.Orders)
                      .HasForeignKey(o => o.EmployeeId);
            });

            modelBuilder.Entity<Shipper>(entity =>
            {
                entity.ToTable("Shippers");
                entity.HasKey(e => e.ShipperId);
                entity.Property(e => e.ShipperId).HasColumnName("ShipperID");
                entity.Property(e => e.CompanyName).HasMaxLength(40).IsRequired();
                entity.Property(e => e.Phone).HasMaxLength(24);
            });
        }
    }
}
