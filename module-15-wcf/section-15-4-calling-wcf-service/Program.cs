using System.ServiceModel;

namespace CustomerOrderClient;

class Program
{
    private const string EndpointUrl = "http://localhost:9880/CustomerOrderService";

    static void Main(string[] args)
    {
        Console.WriteLine("=== Module 15 (§15-4): Calling a CoreWCF Service via ChannelFactory<T> ===\n");
        Console.WriteLine($"Target Endpoint: {EndpointUrl}\n");

        BasicHttpBinding binding = new BasicHttpBinding();
        EndpointAddress address = new EndpointAddress(EndpointUrl);

        using ChannelFactory<ICustomerOrderServiceClient> factory =
            new ChannelFactory<ICustomerOrderServiceClient>(binding, address);

        ICustomerOrderServiceClient proxy = factory.CreateChannel();
        IClientChannel channel = (IClientChannel)proxy;

        try
        {
            // 1. Check which data source the host is using (Live Northwind SQL vs. Fallback Sample Data)
            string dataSource = proxy.GetDataSourceInfo();
            Console.WriteLine($"Host Data Source: {dataSource}\n");

            // 2. Query customers by country
            string country = args.Length > 0 ? args[0] : "Germany";
            Console.WriteLine($"Customers in '{country}':");
            List<CustomerSummary> customers = proxy.GetCustomersByCountry(country);

            foreach (CustomerSummary c in customers)
            {
                Console.WriteLine($"  {c.CustomerId,-6} | {c.CompanyName,-28} | {c.ContactName,-18} | {c.City}");
            }

            // 3. Look up a specific customer and their orders
            string targetId = customers.Count > 0 ? customers[0].CustomerId : "ALFKI";
            CustomerSummary? selected = proxy.GetCustomerById(targetId);

            if (selected is not null)
            {
                Console.WriteLine($"\nOrders for {selected.CompanyName} ({selected.CustomerId}):");
                List<OrderSummary> orders = proxy.GetOrdersForCustomer(selected.CustomerId);
                foreach (OrderSummary order in orders)
                {
                    Console.WriteLine(
                        $"  Order #{order.OrderId} | Date: {order.OrderDate:yyyy-MM-dd} | " +
                        $"ShipCity: {order.ShipCity,-12} | Freight: {order.Freight,7:C} | Total: {order.OrderTotal,9:C}");
                }
            }

            channel.Close();
        }
        catch (EndpointNotFoundException)
        {
            channel.Abort();
            Console.WriteLine("Could not connect to CustomerOrderHost at " + EndpointUrl);
            Console.WriteLine("Start the host first in another terminal:");
            Console.WriteLine("  cd ../section-15-3-configuring-and-hosting-corewcf && dotnet run");
        }
        catch (CommunicationException ex)
        {
            channel.Abort();
            Console.WriteLine($"WCF communication error: {ex.Message}");
        }
    }
}
