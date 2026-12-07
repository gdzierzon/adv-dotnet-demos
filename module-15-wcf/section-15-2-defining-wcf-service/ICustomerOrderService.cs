using CoreWCF;

namespace OrderServiceContracts;

/// <summary>
/// Server-side CoreWCF Service Contract (Student Guide §15-2, modernized for .NET 10).
/// Uses CoreWCF.ServiceContract and CoreWCF.OperationContract.
/// </summary>
[ServiceContract(Namespace = "http://hott.demos/CustomerOrders")]
public interface ICustomerOrderService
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
