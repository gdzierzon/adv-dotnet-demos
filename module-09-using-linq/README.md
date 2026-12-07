# Module 9: Using LINQ

## Overview

This module introduces **Language Integrated Query (LINQ)** across all four major LINQ flavors: LINQ to Objects, standard query operators & extension methods, anonymous methods / lambda expressions (`Func`, `Action`, `Predicate`), LINQ to ADO.NET (**Entity Framework Core 10** + untyped `DataSet`), and LINQ to XML (`System.Xml.Linq`).

## Instructor Demo Projects

| Folder | Student Guide Section | Key Concepts Demonstrated |
| :--- | :--- | :--- |
| [section-9-1-linq](section-9-1-linq/) | §9-1 LINQ | `from`/`where`/`select`, strong typing (`IEnumerable<T>`), deferred vs. immediate execution, `orderby`, anonymous types, `group ... by ... into`, `join ... equals`, LINQ vs. `for`-loop timing comparison |
| [section-9-2-extension-methods-with-linq](section-9-2-extension-methods-with-linq/) | §9-2 Using Extension Methods with LINQ | Custom extension method inside LINQ `where`, `OfType<T>`, `Distinct`, set operators (`Union`, `Intersect`, `Except`, `Zip`), aggregates (`Min`, `Max`, `Count`, `Sum`, `Average`), element operators (`Single`, `SingleOrDefault`, `First`, `FirstOrDefault`), quantifiers (`Any`, `All`), nested LINQ subqueries |
| [section-9-3-anonymous-methods-and-lambdas](section-9-3-anonymous-methods-and-lambdas/) | §9-3 Anonymous Methods and Lambda Expressions | C# 2.0 `delegate(...)` anonymous methods vs. lambda expressions, single-line & multi-line lambdas, custom delegate + lambda, predefined `Func<T, TResult>`, `Action<T>`, `Predicate<T>` (`List<T>.FindAll`), Query Syntax vs. Method Syntax equivalence |
| [section-9-4-linq-to-adonet](section-9-4-linq-to-adonet/) | §9-4 LINQ to ADO.NET (**EF Core 10 Replacement**) | **EF Core 10** replacing legacy LINQ to SQL (`DataContext`/`.dbml`) and Typed DataSets: `DbSet<T>` queries, multi-table LINQ `join` (`Customers` + `Orders` + `Employees`), stored procedure execution via `Database.SqlQuery<T>($"EXEC CustOrderHist ...")`, full CRUD (`Add`/`Remove`/`SaveChanges` inside a rolled-back transaction), plus untyped `DataSet` LINQ (`AsEnumerable()`, `Field<T>()`) |
| [section-9-5-linq-to-xml](section-9-5-linq-to-xml/) | §9-5 LINQ to XML | `XDocument.Load`, `Descendants`, typed casts `(int)`/`(decimal)`/`(string?)`, two-document LINQ to XML `join` (`Departments.xml` + `Staff.xml`), functional XML creation with `new XElement` / `new XAttribute`, in-memory XML updates & `Save()` |

## Demo vs. Lab Alignment

| Lab Exercise | Lab Focus | How These Demos Model the Pattern Without Overlap |
| :--- | :--- | :--- |
| **Mod09 Ex01** (`LINQQueries`) | Queries numbers, names, and `Stock` list | §9-1 & §9-2 use `Book`, `CustomerRecord`, `OrderRecord`, fruits, and player names |
| **Mod09 Ex02** (`StillTimeToPlay`) | Set operations (`Union`, `Intersect`, `Except`) on player lists | §9-2 models `Union`, `Intersect`, `Except`, and `Zip` on course enrollment / topic lists |
| **Mod09 Ex03** (`SalesTool`) | WinForms EF Core `Categories` + `Database.SqlQuery<SalesByCategoryResult>` | §9-4 models `Database.SqlQuery<CustOrderHistResult>($"EXEC CustOrderHist {customerId}")` |
| **Mod09 Ex04** (`ProductMaintenance`) | WinForms EF Core `join` of `Suppliers` & `Products` filtered by max price | §9-4 models EF Core `join` across `Customers`, `Orders`, and `Employees` filtered by freight |
| **Mod09 Ex05** (`ListProducts`) | Console LINQ to XML over `Products.xml` | §9-5 queries `Staff.xml` with `XDocument.Load`, `Descendants`, and typed casts |
| **Mod09 Ex06** (`ProductsByCategory`) | WinForms LINQ to XML joining `Categories.xml` & `Products.xml` | §9-5 joins `Departments.xml` and `Staff.xml` with LINQ to XML |

## Key .NET 10 Migration Notes

- **LINQ to SQL (`System.Data.Linq`, `.dbml`, `sqlmetal.exe`) Does NOT Exist in .NET 10:**
  - Replaced by **Entity Framework Core 10** (`Microsoft.EntityFrameworkCore.SqlServer` v10.0.15).
  - API equivalents shown in `section-9-4-linq-to-adonet`:
    | Legacy LINQ to SQL (Student Guide §9-4) | Modern Entity Framework Core 10 |
    | :--- | :--- |
    | `NorthwindDataContext : DataContext` | `NorthwindLinqContext : DbContext` |
    | `Table<Shipper>` | `DbSet<Shipper>` |
    | `db.Shippers.InsertOnSubmit(s)` | `db.Shippers.Add(s)` |
    | `db.Shippers.DeleteOnSubmit(s)` | `db.Shippers.Remove(s)` |
    | `db.SubmitChanges()` | `db.SaveChanges()` |
    | Generated SP method `db.CustOrderHist("ALFKI")` | `db.Database.SqlQuery<CustOrderHistResult>($"EXEC CustOrderHist {id}")` |
- **LINQ over Untyped `DataSet` Still Works:** `System.Data.DataTableExtensions.AsEnumerable()` and `DataRowExtensions.Field<T>()` are built into .NET 10 (`System.Data.Common`) — no extra NuGet package needed.
- **LINQ to XML (`System.Xml.Linq`) Still Works Identically:** `XDocument`, `XElement`, and `XAttribute` remain first-class APIs in .NET 10.
