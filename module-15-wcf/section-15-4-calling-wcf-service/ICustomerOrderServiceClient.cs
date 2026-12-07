using System.ServiceModel;

namespace CustomerOrderClient;

/// <summary>
/// Client-side WCF Service Contract matching CustomerOrderHost's SOAP contract.
///
/// KEY .NET 10 NOTE:
/// - Server-side CoreWCF uses [CoreWCF.ServiceContract] / [CoreWCF.OperationContract].
/// - Client-side ChannelFactory&lt;T&gt; uses [System.ServiceModel.ServiceContract] /
///   [System.ServiceModel.OperationContract].
/// - Both sides interoperate over standard SOAP 1.1 (BasicHttpBinding) because the
///   ServiceContract Name, Namespace, Operation names, and DataContract schemas match.
///
/// VISUAL STUDIO 2026 CONNECTED SERVICE ALTERNATIVE (Lab 15.2 pattern):
/// Instead of writing this contract by hand, right-click the client project in Visual Studio 2026:
///   Add -> Connected Service -> Microsoft WCF Web Service Reference Provider
/// Enter: http://localhost:9880/CustomerOrderService?wsdl
/// Visual Studio generates a proxy class (CustomerOrderServiceClient) that you call like:
///   using var client = new CustomerOrderServiceClient();
///   var customers = await client.GetCustomersByCountryAsync("Germany");
/// </summary>
[ServiceContract(Name = "ICustomerOrderService", Namespace = "http://hott.demos/CustomerOrders")]
public interface ICustomerOrderServiceClient
{
    [OperationContract]
    List<CustomerSummary> GetCustomersByCountry(string country);

    [OperationContract]
    CustomerSummary? GetCustomerById(string customerId);

    [OperationContract]
    List<OrderSummary> GetOrdersForCustomer(string customerId);

    [OperationContract]
    string GetDataSourceInfo();
}
