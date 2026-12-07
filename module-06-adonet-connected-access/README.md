# Module 6: ADO.NET – Part I: Connected Access

## Overview

This module introduces the ADO.NET connected data-access model using `Microsoft.Data.SqlClient` against the **Northwind** SQL Server database. Students learn how to open and dispose connections, execute scalar/non-query/reader commands, call parameterized queries and stored procedures, manage transactions and isolation levels, and optimize data access with provider factories, connection pooling, MARS, and `async`/`await`.

## Conceptual Sections (No Standalone Project Required)

### Section 6-1: Introduction to ADO.NET
- **Connected vs. Disconnected Access:**
  - **Connected (`SqlDataReader`):** Forward-only, read-only stream requiring an open connection while iterating rows; lowest memory overhead.
  - **Disconnected (`DataSet` / `DataAdapter`):** In-memory cache of tables and relations populated and updated offline (covered in Module 7).
- **Provider Object Model:** Provider-specific classes (`SqlConnection`, `SqlCommand`, `SqlDataReader`, `SqlParameter`, `SqlTransaction`, `SqlDataAdapter`) inherit from provider-neutral base classes in `System.Data.Common` (`DbConnection`, `DbCommand`, `DbDataReader`, `DbParameter`, `DbTransaction`, `DbDataAdapter`).
- **Connection Strings:** Specify server (`Data Source`), database (`Initial Catalog`), authentication (`Integrated Security=SSPI` or SQL auth), and encryption settings (`TrustServerCertificate=True` for local SQL Server).

### Section 6-2: Using Server Explorer & SQL Server Object Explorer
- In Visual Studio, **View → Server Explorer** and **View → SQL Server Object Explorer** allow developers to test connection strings, inspect table schemas and data, and view or execute stored procedures directly from the IDE.
- Students can inspect Northwind tables (`Customers`, `Employees`, `Orders`, `Shippers`, `Products`, `Categories`) and copy verified connection strings from the **Properties** window.

### Section 6-4: Stored Procedures Overview
- A stored procedure is a named, precompiled batch of T-SQL statements stored inside SQL Server.
- Stored procedures encapsulate business/data logic, reduce network round trips, support `INPUT` and `OUTPUT` parameters, and help guard against SQL injection when invoked with `CommandType.StoredProcedure` and `SqlParameter`.

## Instructor Demo Projects

| Folder | Student Guide Section | Key Concepts Demonstrated |
| :--- | :--- | :--- |
| [section-6-3-connections-and-commands](section-6-3-connections-and-commands/) | §6-3 Using Connections and Commands | `SqlConnection`, `StateChange`, `using` disposal, `ExecuteScalar`, `ExecuteReader` (indexer & typed `Get*` accessors + `IsDBNull`), `ExecuteNonQuery` (rolled back) |
| [section-6-5-working-with-stored-procedures](section-6-5-working-with-stored-procedures/) | §6-5 Working with Stored Procedures | `CommandType.StoredProcedure`, no-param SP (`Ten Most Expensive Products`), parameterized SPs (`CustOrderHist`, `CustOrdersOrders`), parameterized SQL queries (`Employees`, `Orders`), `ParameterDirection.Output` |
| [section-6-6-transactions](section-6-6-transactions/) | §6-6 Transactions | `SqlTransaction`, `IsolationLevel` reference table, `Save()` savepoints, `Rollback()`, `TransactionScope` automatic rollback vs. `Complete()` |
| [section-6-7-optimizing-adonet](section-6-7-optimizing-adonet/) | §6-7 Optimizing ADO.NET | `DbProviderFactories.RegisterFactory` + provider-independent code, connection pooling (`Min/Max Pool Size`, `ClearPool`), MARS (`MultipleActiveResultSets=true`), modern `async`/`await` (`OpenAsync`, `ExecuteReaderAsync`) |

## Demo vs. Lab Alignment

| Lab Exercise | Lab Focus | How These Demos Model the Pattern Without Overlap |
| :--- | :--- | :--- |
| **Mod06 Ex01** (`NorthwindProducts`) | WinForms query of `Products` by min/max `UnitPrice` | §6-3 & §6-5 query `Customers`, `Employees`, `Shippers`, and `Orders` (with a parameterized `Freight` range query) |
| **Mod06 Ex02** (`SalesTool`) | WinForms list of `Categories` + `SalesByCategory` stored proc | §6-5 demonstrates `Ten Most Expensive Products`, `CustOrderHist`, and `CustOrdersOrders` stored procedures |

## .NET 10 Migration Notes

- **`Microsoft.Data.SqlClient` replaces `System.Data.SqlClient`:** In .NET 10, install the `Microsoft.Data.SqlClient` NuGet package (v7.1.2 in the offline course feed). `System.Data.SqlClient` is deprecated and not included by default.
- **Encryption by Default (`TrustServerCertificate=True`):** `Microsoft.Data.SqlClient` enables TLS encryption by default. Local classroom SQL Server instances without a trusted CA certificate require `TrustServerCertificate=True` in the connection string:
  ```text
  Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True
  ```
- **`DbProviderFactories` Registration:** .NET 10 has no `machine.config`, so you must explicitly call `DbProviderFactories.RegisterFactory("Microsoft.Data.SqlClient", SqlClientFactory.Instance)` before calling `DbProviderFactories.GetFactory(...)`.
- **Async ADO.NET:** Legacy `BeginExecuteReader`/`EndExecuteReader` (APM) and `Asynchronous Processing=true` are replaced by Task-based `OpenAsync()`, `ExecuteReaderAsync()`, and `ReadAsync()` with `async`/`await`.
- **Safe Classroom Execution:** All write/transaction demos roll back their changes so repeated runs never mutate Northwind. If SQL Server is unavailable, each demo catches `SqlException` and prints a friendly classroom setup message.
