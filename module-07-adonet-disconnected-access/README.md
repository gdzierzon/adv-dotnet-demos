# Module 7: ADO.NET – Part II: Disconnected Access

## Overview

This module covers disconnected data access in ADO.NET: populating and manipulating in-memory `DataSet` / `DataTable` / `DataView` / `DataRelation` structures via `SqlDataAdapter`, moving XML schemas and data into and out of a `DataSet`, binding WinForms controls (`ComboBox`, `BindingSource`, `DataGridView`), and transitioning from legacy Typed DataSets to **Entity Framework Core 10**.

## Instructor Demo Projects

| Folder | Student Guide Section | Key Concepts Demonstrated |
| :--- | :--- | :--- |
| [section-7-1-using-datasets](section-7-1-using-datasets/) | §7-1 Using DataSets | Manual `DataTable` creation (`DataColumn`, `PrimaryKey`, `Expression`), `NewRow`/`Delete`, `DataTable.Load(reader)`, `SqlDataAdapter.Fill`, `DataTable.Select`, `DataView` (`RowFilter`, `Sort`), `DataRelation` (`GetChildRows`/`GetParentRow`), `SqlCommandBuilder`, `RowUpdated` event & `ContinueUpdateOnError` (rolled back) |
| [section-7-2-processing-xml-with-dataset](section-7-2-processing-xml-with-dataset/) | §7-2 Processing XML Data using a DataSet | `WriteXmlSchema`, `DataTable.WriteXml(..., XmlWriteMode.IgnoreSchema / WriteSchema / DiffGram)`, `GetXml()`, `ReadXmlSchema`, `ReadXml(..., XmlReadMode.ReadSchema / IgnoreSchema / InferSchema)` using `Employees` and `Shippers` |
| [section-7-3-binding-controls](section-7-3-binding-controls/) | §7-3 Binding Controls | WinForms (`net10.0-windows`) `ComboBox` (`DataSource`, `DisplayMember`, `ValueMember`), simple `TextBox` binding, `BindingSource`, master-detail `Customers` → `Orders` in `DataGridView` (with offline sample-data fallback) |
| [section-7-4-efcore](section-7-4-efcore/) | §7-4 Typed Datasets (**EF Core 10 Replacement**) | Entity Framework Core 10 (`NorthwindDemoContext : DbContext`, `Customer`, `Order`), compile-time-safe `DbSet<T>` queries (`Find`, `Where`, `OrderBy`, `Include`), change tracking, and `SaveChanges()` inside a rolled-back transaction |
| [section-7-5-binding-controls-efcore](section-7-5-binding-controls-efcore/) | §7-3 Binding Controls (**EF Core 10 version**) | Same form as §7-3, bound to EF Core entities instead of a `DataSet`: `DbSet<T>.Local.ToBindingList()` as the master source, `Include` + `Load()` replacing `SqlDataAdapter.Fill`, and the `Customer.Orders` navigation property replacing the `DataRelation` as the detail `BindingSource.DataMember` (with offline `Attach` fallback) |

## Demo vs. Lab Alignment

| Lab Exercise | Lab Focus | How These Demos Model the Pattern Without Overlap |
| :--- | :--- | :--- |
| **Mod07 Ex01** (`XMLBuilder`) | Exports `Products` and `Categories` to `Products.xml` / `Categories.xml` with `XmlWriteMode.IgnoreSchema` | §7-2 exports `Employees.xml` and `Shippers.xml` using `DataTable.WriteXml(..., XmlWriteMode.IgnoreSchema)` plus schema & DiffGram modes |
| **Mod07 Ex02** (`ProductMaintenance`) | WinForms EF Core `NorthwindContext` with `Suppliers` (`ComboBox`) and `Products` (`DataGridView`) + `SaveChanges()` | §7-3 models WinForms master-detail binding with `Customers` & `Orders`; §7-4 models EF Core 10 `NorthwindDemoContext` with `Customer` & `Order` entities and `SaveChanges()` |

## Key .NET 10 Migration Notes

- **Typed DataSets Are Replaced by Entity Framework Core 10:**
  - The Visual Studio `.xsd` Typed DataSet Designer and generated `TableAdapter` classes are legacy .NET Framework technologies and are **not supported** in modern .NET 10 projects.
  - In .NET 10, strongly-typed database access is provided by **Entity Framework Core 10** (`Microsoft.EntityFrameworkCore.SqlServer` v10.0.15).
  - Instead of dragging tables onto a `.xsd` designer, developers scaffold entity classes and a `DbContext` with the EF Core CLI:
    ```bash
    dotnet ef dbcontext scaffold "Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -o Models -t Customers -t Orders
    ```
- **Untyped `DataSet` / `DataTable` / `SqlDataAdapter` Still Work:** All classic disconnected ADO.NET classes in `System.Data` work unchanged in .NET 10, paired with `Microsoft.Data.SqlClient` (v7.1.2) and `TrustServerCertificate=True`.
- **WinForms Cross-Platform Build:** `demos/Directory.Build.props` sets `<EnableWindowsTargeting>true</EnableWindowsTargeting>` so `section-7-3-binding-controls` compiles cleanly on macOS/Linux and runs natively on the Windows classroom machine.
