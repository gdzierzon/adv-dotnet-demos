using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using OrderServiceContracts;

namespace CustomerOrderHost;

class Program
{
    static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        // Listen on port 9880 (distinct from Lab 15.1's port 9876)
        builder.WebHost.UseUrls("http://localhost:9880");

        // Register CoreWCF services and WSDL metadata support
        builder.Services.AddServiceModelServices();
        builder.Services.AddServiceModelMetadata();

        WebApplication app = builder.Build();

        // Configure the CoreWCF service endpoint (replaces legacy System.ServiceModel.ServiceHost)
        app.UseServiceModel(serviceBuilder =>
        {
            serviceBuilder.AddService<CustomerOrderService>(options =>
            {
                options.DebugBehavior.IncludeExceptionDetailInFaults = true;
            });

            serviceBuilder.AddServiceEndpoint<CustomerOrderService, ICustomerOrderService>(
                new BasicHttpBinding(),
                "/CustomerOrderService");
        });

        // Enable HTTP GET for WSDL metadata (Student Guide p. 15-21 equivalent)
        ServiceMetadataBehavior metadataBehavior =
            app.Services.GetRequiredService<ServiceMetadataBehavior>();
        metadataBehavior.HttpGetEnabled = true;

        Console.WriteLine("=================================================================");
        Console.WriteLine("  Module 15 (§15-3): CoreWCF CustomerOrderHost (.NET 10)");
        Console.WriteLine("=================================================================");
        Console.WriteLine("  SOAP Endpoint : http://localhost:9880/CustomerOrderService");
        Console.WriteLine("  WSDL Metadata : http://localhost:9880/CustomerOrderService?wsdl");
        Console.WriteLine("  Press Ctrl+C to stop the host.");
        Console.WriteLine("=================================================================\n");

        app.Run();
    }
}
