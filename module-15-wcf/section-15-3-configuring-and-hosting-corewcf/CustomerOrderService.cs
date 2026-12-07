using Microsoft.Data.SqlClient;
using OrderServiceContracts;

namespace CustomerOrderHost;

/// <summary>
/// Implements ICustomerOrderService.
/// Queries Northwind Customers/Orders via Microsoft.Data.SqlClient when SQL Server is reachable,
/// and falls back seamlessly to realistic Northwind sample data if SQL Server is unavailable.
/// </summary>
public class CustomerOrderService : ICustomerOrderService
{
    private static readonly string ConnectionString =
        Environment.GetEnvironmentVariable("NORTHWIND_CONNECTION_STRING")
        ?? @"Server=.\SQLEXPRESS;Database=Northwind;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=2;";

    private static readonly List<CustomerSummary> SampleCustomers = new()
    {
        new CustomerSummary { CustomerId = "ALFKI", CompanyName = "Alfreds Futterkiste", ContactName = "Maria Anders", City = "Berlin", Country = "Germany" },
        new CustomerSummary { CustomerId = "BLAUS", CompanyName = "Blauer See Delikatessen", ContactName = "Hanna Moos", City = "Mannheim", Country = "Germany" },
        new CustomerSummary { CustomerId = "QUICK", CompanyName = "QUICK-Stop", ContactName = "Horst Kloss", City = "Cunewalde", Country = "Germany" },
        new CustomerSummary { CustomerId = "BONAP", CompanyName = "Bon app'", ContactName = "Laurence Lebihan", City = "Marseille", Country = "France" },
        new CustomerSummary { CustomerId = "SAVEA", CompanyName = "Save-a-lot Markets", ContactName = "Jose Pavarotti", City = "Boise", Country = "USA" }
    };

    private static readonly List<OrderSummary> SampleOrders = new()
    {
        new OrderSummary { OrderId = 10643, CustomerId = "ALFKI", OrderDate = new DateTime(1997, 8, 25), ShipCity = "Berlin", Freight = 29.46m, OrderTotal = 814.50m },
        new OrderSummary { OrderId = 10692, CustomerId = "ALFKI", OrderDate = new DateTime(1997, 10, 3), ShipCity = "Berlin", Freight = 61.02m, OrderTotal = 878.00m },
        new OrderSummary { OrderId = 10835, CustomerId = "ALFKI", OrderDate = new DateTime(1998, 1, 15), ShipCity = "Berlin", Freight = 69.53m, OrderTotal = 845.80m },
        new OrderSummary { OrderId = 10545, CustomerId = "QUICK", OrderDate = new DateTime(1997, 5, 22), ShipCity = "Cunewalde", Freight = 11.92m, OrderTotal = 210.00m },
        new OrderSummary { OrderId = 10324, CustomerId = "SAVEA", OrderDate = new DateTime(1996, 10, 8), ShipCity = "Boise", Freight = 214.27m, OrderTotal = 5275.72m }
    };

    public string GetDataSourceInfo()
    {
        if (TryCanConnectSqlServer())
        {
            return "Live SQL Server (Northwind database)";
        }

        return "Built-in Northwind Sample Data (SQL Server not reachable — offline demo mode)";
    }

    public List<CustomerSummary> GetCustomersByCountry(string country)
    {
        string normalized = (country ?? string.Empty).Trim();

        try
        {
            using SqlConnection conn = new SqlConnection(ConnectionString);
            conn.Open();

            const string sql = """
                SELECT CustomerID, CompanyName, ISNULL(ContactName, ''), ISNULL(City, ''), ISNULL(Country, '')
                FROM Customers
                WHERE Country = @Country
                ORDER BY CompanyName;
                """;

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Country", normalized);

            List<CustomerSummary> results = new();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                results.Add(new CustomerSummary
                {
                    CustomerId = reader.GetString(0).Trim(),
                    CompanyName = reader.GetString(1),
                    ContactName = reader.GetString(2),
                    City = reader.GetString(3),
                    Country = reader.GetString(4)
                });
            }

            return results;
        }
        catch (SqlException)
        {
            return SampleCustomers
                .Where(c => c.Country.Equals(normalized, StringComparison.OrdinalIgnoreCase))
                .OrderBy(c => c.CompanyName)
                .ToList();
        }
    }

    public CustomerSummary? GetCustomerById(string customerId)
    {
        string normalized = (customerId ?? string.Empty).Trim();

        try
        {
            using SqlConnection conn = new SqlConnection(ConnectionString);
            conn.Open();

            const string sql = """
                SELECT CustomerID, CompanyName, ISNULL(ContactName, ''), ISNULL(City, ''), ISNULL(Country, '')
                FROM Customers
                WHERE CustomerID = @CustomerId;
                """;

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CustomerId", normalized);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new CustomerSummary
                {
                    CustomerId = reader.GetString(0).Trim(),
                    CompanyName = reader.GetString(1),
                    ContactName = reader.GetString(2),
                    City = reader.GetString(3),
                    Country = reader.GetString(4)
                };
            }

            return null;
        }
        catch (SqlException)
        {
            return SampleCustomers.FirstOrDefault(
                c => c.CustomerId.Equals(normalized, StringComparison.OrdinalIgnoreCase));
        }
    }

    public List<OrderSummary> GetOrdersForCustomer(string customerId)
    {
        string normalized = (customerId ?? string.Empty).Trim();

        try
        {
            using SqlConnection conn = new SqlConnection(ConnectionString);
            conn.Open();

            const string sql = """
                SELECT o.OrderID,
                       o.CustomerID,
                       ISNULL(o.OrderDate, '1900-01-01'),
                       ISNULL(o.ShipCity, ''),
                       ISNULL(o.Freight, 0),
                       ISNULL(SUM(od.UnitPrice * od.Quantity * (1 - od.Discount)), 0) AS OrderTotal
                FROM Orders o
                LEFT JOIN [Order Details] od ON o.OrderID = od.OrderID
                WHERE o.CustomerID = @CustomerId
                GROUP BY o.OrderID, o.CustomerID, o.OrderDate, o.ShipCity, o.Freight
                ORDER BY o.OrderDate DESC;
                """;

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CustomerId", normalized);

            List<OrderSummary> orders = new();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                orders.Add(new OrderSummary
                {
                    OrderId = reader.GetInt32(0),
                    CustomerId = reader.GetString(1).Trim(),
                    OrderDate = reader.GetDateTime(2),
                    ShipCity = reader.GetString(3),
                    Freight = reader.GetDecimal(4),
                    OrderTotal = Math.Round(Convert.ToDecimal(reader.GetValue(5)), 2)
                });
            }

            return orders;
        }
        catch (SqlException)
        {
            return SampleOrders
                .Where(o => o.CustomerId.Equals(normalized, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(o => o.OrderDate)
                .ToList();
        }
    }

    private static bool TryCanConnectSqlServer()
    {
        try
        {
            using SqlConnection conn = new SqlConnection(ConnectionString);
            conn.Open();
            return true;
        }
        catch (SqlException)
        {
            return false;
        }
    }
}
