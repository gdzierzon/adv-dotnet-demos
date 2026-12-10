# Scaffold-DbContext (EF Core 10)

`Scaffold-DbContext` reads an existing database and generates a `DbContext` class plus one entity class per table. This is called **database-first** (or *reverse engineering*). It replaces the Visual Studio Typed DataSet designer (`.xsd`).

Run it in Visual Studio from **Tools → NuGet Package Manager → Package Manager Console**. Set **Default project** to the project that should receive the generated files.

```powershell
Scaffold-DbContext "Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context NorthwindContext
```

---

## Required NuGet packages

Install these in the project you scaffold into:

| Package | Why it's needed |
| :--- | :--- |
| `Microsoft.EntityFrameworkCore.SqlServer` | The database provider. This is the second argument of the command, and the generated code calls `UseSqlServer()`. |
| `Microsoft.EntityFrameworkCore.Tools` | Adds `Scaffold-DbContext`, `Add-Migration`, `Update-Database` and the other EF commands to the Package Manager Console. |
| `Microsoft.EntityFrameworkCore.Design` | The design-time engine that does the scaffolding. **It's installed automatically with `.Tools`**, so you don't need to add it yourself. |

```powershell
Install-Package Microsoft.EntityFrameworkCore.SqlServer
Install-Package Microsoft.EntityFrameworkCore.Tools
```

> **Keep the versions in step.** All `Microsoft.EntityFrameworkCore.*` packages should be the same version (for example, all `10.0.x`). A mismatch causes build or tool errors.
>
> **The project must build.** The command compiles the project first. If the project has build errors, scaffolding fails.

---

## Options

### Required (positional)

| Parameter | Description |
| :--- | :--- |
| `-Connection <String>` | The connection string (first positional argument). It can also be `Name=ConnectionStrings:Northwind` to read a named connection string from configuration (`appsettings.json` or user secrets) instead of typing it in the command. |
| `-Provider <String>` | The provider package name (second positional argument), for example `Microsoft.EntityFrameworkCore.SqlServer`. |

### Output location and naming

| Parameter | Description |
| :--- | :--- |
| `-OutputDir <String>` | Folder for the entity classes, relative to the project. Default: the project root. |
| `-ContextDir <String>` | Folder for the `DbContext` class. Default: same as `-OutputDir`. |
| `-Context <String>` | Name of the generated `DbContext` class. Default: the database name + `Context`, for example `NorthwindContext`. |
| `-Namespace <String>` | Namespace for all generated classes. Default: built from the project's root namespace + the output folder. |
| `-ContextNamespace <String>` | Namespace for the `DbContext` class only. Overrides `-Namespace` for the context. |

### Choosing what to scaffold

| Parameter | Description |
| :--- | :--- |
| `-Tables <String[]>` | Only these tables or views. Comma-separated: `-Tables Customers, Orders`. Use a schema prefix when needed: `-Tables dbo.Customers`. Default: everything. |
| `-Schemas <String[]>` | Every table in these schemas, for example `-Schemas dbo, Sales`. |

### Shape of the generated code

| Parameter | Description |
| :--- | :--- |
| `-DataAnnotations` | Configure the model with attributes (`[Key]`, `[StringLength]`, `[Column]` …) on the entity classes where possible. Default: everything goes in the Fluent API (`OnModelCreating`). |
| `-UseDatabaseNames` | Keep table and column names exactly as they are in the database. Default: names are changed to C# style, for example `customer_id` → `CustomerId`. |
| `-NoPluralize` | Turn off the pluralizer. Default: `DbSet` properties are plural (`Customers`) and entity classes singular (`Customer`). |
| `-NoOnConfiguring` | Don't generate `OnConfiguring()`. Use this when the connection is configured elsewhere, such as dependency injection or a `DbContextOptions` constructor. **Recommended**, because otherwise the connection string is written into the source file (EF adds a `#warning` about it). |
| `-Force` | Overwrite existing files. Needed when you re-scaffold after the database changes. |

### Common parameters (shared by all EF commands)

| Parameter | Description |
| :--- | :--- |
| `-Project <String>` | Project to put the generated files in. Default: the **Default project** chosen in the console. |
| `-StartupProject <String>` | Project to build and run the tools against. Default: the solution's startup project. |
| `-Args <String>` | Arguments passed to the application. |
| `-Verbose` | Show detailed output. Useful when the command fails. |

Run `Get-Help Scaffold-DbContext -Detailed` in the Package Manager Console for the built-in help.

---

## Examples

Scaffold only two tables, with attributes and no connection string in the code:

```powershell
Scaffold-DbContext "Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context NorthwindContext -Tables Customers, Orders -DataAnnotations -NoOnConfiguring
```

Re-scaffold after a schema change, overwriting the old files:

```powershell
Scaffold-DbContext "Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context NorthwindContext -Force
```

Context in its own folder and namespace:

```powershell
Scaffold-DbContext "Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -ContextDir Data -Context NorthwindContext -ContextNamespace Northwind.Data
```

> **Re-scaffolding overwrites your changes.** Don't edit the generated files directly. Put your own code in `partial` classes in separate files (the generated classes are `partial`), so `-Force` doesn't wipe it out.

---

## Same thing from the command line (`dotnet ef`)

Outside Visual Studio, use the .NET CLI. It needs the global `dotnet-ef` tool plus the `.Design` package (`.Tools` is only for the Package Manager Console):

```powershell
dotnet tool install --global dotnet-ef
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design

dotnet ef dbcontext scaffold "Data Source=.;Initial Catalog=Northwind;Integrated Security=SSPI;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer --output-dir Models --context NorthwindContext
```

The options are the same, written in CLI style: `--output-dir`, `--context-dir`, `--context`, `--namespace`, `--context-namespace`, `--table`, `--schema`, `--data-annotations`, `--use-database-names`, `--no-pluralize`, `--no-onconfiguring`, `--force`. One difference: repeat `--table` (and `--schema`) once per name, for example `--table Customers --table Orders`, instead of a comma-separated list.
