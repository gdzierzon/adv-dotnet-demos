# Module 15: Windows Communication Foundation (CoreWCF on .NET 10)

Instructor demos for **Module 15 — Windows Communication Foundation** (Student Guide pages 15-1 to 15-46), modernized for **.NET 10** using **CoreWCF** and **System.ServiceModel** client libraries.

---

## Key .NET 10 Changes vs. Student Guide

> **IMPORTANT (.NET Framework → .NET 10):**
> 1. **`System.ServiceModel.ServiceHost` (server-side WCF) was NOT ported to .NET Core / .NET 5–10.**
>    - Modern .NET 10 WCF services are hosted using **CoreWCF** (`CoreWCF.Primitives`, `CoreWCF.Http`) running on top of **ASP.NET Core (Kestrel)**.
>    - Note the namespace distinction: server-side service contracts use **`CoreWCF.ServiceContract`** and **`CoreWCF.OperationContract`**, whereas WCF clients use **`System.ServiceModel.ServiceContract`** and **`System.ServiceModel.OperationContract`** (both share `System.Runtime.Serialization` `[DataContract]` DTOs!).
> 2. **Returning `DataSet` / `DataTable` over WCF is replaced by explicit `[DataContract]` DTOs.**
>    - Instead of returning untyped ADO.NET `DataSet` objects across SOAP, .NET 10 services define strongly typed `[DataContract]` / `[DataMember]` classes (such as `CustomerSummary` and `OrderSummary`).
> 3. **Client Proxy Generation & `ChannelFactory<T>`:**
>    - Legacy Visual Studio **Add Service Reference** is replaced in Visual Studio 2026 by **Connected Services → Microsoft WCF Web Service Reference Provider** (which generates an async/sync `*Client` proxy from `http://localhost:9880/CustomerOrderService?wsdl`).
>    - Programmatic clients can also call services directly with `ChannelFactory<T>` using `System.ServiceModel.Primitives` + `System.ServiceModel.Http` (as demonstrated in `section-15-4-calling-wcf-service`).
> 4. **IIS `.svc` Activation Is Gone (`§15-6`):**
>    - Legacy `.svc` files and `<system.serviceModel>` in `Web.config` are no longer supported in .NET 10.
>    - Hosting a CoreWCF service in IIS works like any ASP.NET Core web app using the **ASP.NET Core Hosting Bundle (ANCM)** and an In-Process `web.config` (detailed in `section-15-6-hosting-using-iis/README.md`).

---

## Sections & Demos

### Section 15-1: Introduction to WCF (Concepts)
- Service-Oriented Architecture (SOA), interoperability via SOAP/HTTP, and the **ABC** of WCF endpoints: **A**ddress, **B**inding, **C**ontract.

### Section 15-2: Defining a WCF Service
- **Project:** `section-15-2-defining-wcf-service/OrderServiceContracts.csproj` (`net10.0` Class Library, `CoreWCF.Primitives 1.9.1`)
- **What it defines:**
  - `[ServiceContract(Namespace = "http://hott.demos/CustomerOrders")] public interface ICustomerOrderService`
  - `[OperationContract]` operations: `GetCustomersByCountry`, `GetCustomerById`, `GetOrdersForCustomer`, `GetDataSourceInfo`
  - `[DataContract]` DTOs: `CustomerSummary` and `OrderSummary`

### Section 15-3: Configuring and Hosting a CoreWCF Service
- **Project:** `section-15-3-configuring-and-hosting-corewcf/CustomerOrderHost.csproj` (`Microsoft.NET.Sdk.Web`, `net10.0`, `CoreWCF.Primitives 1.9.1`, `CoreWCF.Http 1.9.1`, `Microsoft.Data.SqlClient 7.1.2`)
- **Endpoint & Metadata:**
  - Base URL: `http://localhost:9880`
  - SOAP Endpoint (`BasicHttpBinding`): `http://localhost:9880/CustomerOrderService`
  - WSDL Metadata (`ServiceMetadataBehavior.HttpGetEnabled = true`): `http://localhost:9880/CustomerOrderService?wsdl`
- **Database & Classroom Fallback:** Queries Northwind (`Customers` and `Orders`) via `Microsoft.Data.SqlClient` when SQL Server (`.\SQLEXPRESS`) is reachable, and automatically falls back to realistic Northwind sample data if SQL Server is unavailable so live demos always work!
- **Run:**
  ```bash
  cd section-15-3-configuring-and-hosting-corewcf
  dotnet run
  ```

### Section 15-4: Calling a WCF Service
- **Project:** `section-15-4-calling-wcf-service/CustomerOrderClient.csproj` (`net10.0` Console, `System.ServiceModel.Primitives 10.1.0`, `System.ServiceModel.Http 10.1.0`)
- **What it demonstrates:**
  - Calling `http://localhost:9880/CustomerOrderService` via `BasicHttpBinding` + `ChannelFactory<ICustomerOrderServiceClient>`
  - Proper channel lifecycle handling (`IClientChannel.Close()` / `Abort()`) and graceful messaging if the host is not running
  - Comments showing the equivalent Visual Studio 2026 **Connected Services → WCF Web Service** generated proxy workflow
- **Run (in a second terminal while `CustomerOrderHost` is running):**
  ```bash
  cd section-15-4-calling-wcf-service
  dotnet run
  ```

### Section 15-5: Defining Data Contracts
- **Project:** `section-15-5-defining-data-contracts/DataContractsDemo.csproj` (`net10.0` Console)
- **What it demonstrates:**
  - `[DataContract]` opt-in serialization semantics (Student Guide pp. 15-29–15-31)
  - `[DataMember(Name = ..., Order = ..., IsRequired = ..., EmitDefaultValue = ...)]`
  - `[IgnoreDataMember]` vs. unannotated properties (both omitted from serialized XML)
  - Inspecting wire XML via `DataContractSerializer` + round-trip deserialization
- **Run:**
  ```bash
  cd section-15-5-defining-data-contracts
  dotnet run
  ```

### Section 15-6: Hosting a Service Using IIS
- **Guide:** `section-15-6-hosting-using-iis/README.md`
- Explains why `.svc` files are gone in .NET 10 and provides the modern ASP.NET Core + CoreWCF IIS In-Process deployment guide and `web.config`.

---

## Demo vs. Lab Comparison

| Aspect | Module 15 Demos (Instructor) | Module 15 Labs (Students) |
|---|---|---|
| **Service Contract** | `ICustomerOrderService` (`CustomerSummary`, `OrderSummary`) | Lab 15.1: `IProductSelector` (`ProductInfo`) |
| **CoreWCF Host** | `CustomerOrderHost` on `http://localhost:9880/CustomerOrderService` (Northwind `Customers`/`Orders` + offline fallback) | Lab 15.1: `WCFProductSelectorHost` on `http://localhost:9876/ProductService` (Northwind `Products`) |
| **WCF Client** | `CustomerOrderClient` (Console via `ChannelFactory<T>`, plus Connected Service guide) | Lab 15.2: `ProductSelectorTester` (WinForms `MainForm` via Connected Service proxy) |
| **Data Contract Deep-Dive** | `DataContractsDemo` (`EmployeeContract`, `ShipmentRecord`, `DataContractSerializer` XML inspection) | `ProductInfo` `[DataContract]` DTO |
