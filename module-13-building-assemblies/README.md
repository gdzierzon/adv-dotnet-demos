# Module 13: Building Assemblies (.NET 10)

Instructor demos for **Module 13 — Building Assemblies** (Student Guide pages 13-1 to 13-41), updated for **.NET 10**.

---

## Key .NET 10 Changes vs. Student Guide

> **IMPORTANT (.NET Framework → .NET 10):**
> - **The Global Assembly Cache (GAC) and `gacutil.exe` do NOT exist in .NET Core / .NET 5–10.**
> - Legacy `app.config` `<probing privatePath="...">`, `<bindingRedirect>`, `<codeBase>`, and Publisher Policy Assemblies (`al.exe`) are **not used** by the .NET 10 runtime. Instead, .NET 10 uses the generated `<AppName>.deps.json` manifest and `AssemblyLoadContext`.
> - **Strong-naming (`.snk`) is no longer required** for sharing assemblies across applications.
> - **Modern replacement for the GAC:** **NuGet packages (`.nupkg`)** published to a private or local NuGet feed (such as `LocalFeed/` in this module, Azure Artifacts, GitHub Packages, or a network file share).
> - **NuGet Global Packages Cache Gotcha (Classroom Tip):** When you consume a package from a local feed, `dotnet restore` copies the `.nupkg` into the machine's global NuGet cache (`%USERPROFILE%\.nuget\packages\<packageId>\<version>`). If you edit and re-pack `UnitConverterLib` **without changing `<Version>`**, clients will keep using the cached copy! Always either **bump `<Version>`** (e.g., `1.2.0` → `1.2.1`) or clear the cached version (`dotnet nuget locals global-packages --clear` or delete the package folder in `~/.nuget/packages/`).
> - **Inspecting assemblies (`§13-1`):** `ildasm.exe` (from the Developer Command Prompt for Visual Studio) still works on .NET 10 `.dll` files, and modern free cross-platform alternatives include **ILSpy** (`ilspycmd`) and **JetBrains dotPeek**.

---

## Sections & Demos

### Section 13-1: Assemblies (Concepts)
- Every .NET application consists of one or more assemblies containing a **manifest**, **type metadata**, **CIL (IL) code**, and optional **resources**.
- Access modifiers (`public`, `internal`, `protected`, `private`, `protected internal`) control visibility across assembly boundaries.
- Demonstrated directly in `section-13-2-creating-private-assemblies`, where `TaxRateTable` is `internal` to `TaxCalculatorLib` and hidden from `TaxClient`.

### Section 13-2: Creating Private Assemblies
- **Projects:**
  - `section-13-2-creating-private-assemblies/TaxCalculatorLib/` (`net10.0` Class Library)
  - `section-13-2-creating-private-assemblies/TaxClient/` (`net10.0` Console app with `<ProjectReference>`)
- **What it demonstrates:**
  - Creating a reusable Class Library (`.dll`) with `public` API (`SalesTaxCalculator`) and hidden `internal` helper (`TaxRateTable`, matching Student Guide p. 13-11).
  - Consuming the private assembly via `ProjectReference` (which copies `TaxCalculatorLib.dll` right next to `TaxClient.dll` for XCOPY deployment).
  - Inspecting assembly manifest details at runtime (`FullName`, `Version`, `Location`, `GetReferencedAssemblies()`).
- **Run:**
  ```bash
  cd section-13-2-creating-private-assemblies/TaxClient
  dotnet run
  ```

### Section 13-3: Creating Shared Assemblies (NuGet + LocalFeed)
- **Projects:**
  - `section-13-3-creating-shared-assemblies-nuget/UnitConverterLib/` (`net10.0` Class Library configured with `<PackageId>UnitConverterLib</PackageId>`, `<Version>1.2.0</Version>`, `<PackageOutputPath>../../LocalFeed</PackageOutputPath>`)
  - `section-13-3-creating-shared-assemblies-nuget/UnitConverterClient/` (`net10.0` Console app referencing `<PackageReference Include="UnitConverterLib" Version="1.2.0" />`)
- **Feed Configuration:** `demos/nuget.config` registers `module-13-building-assemblies/LocalFeed` as a NuGet source (`Demos Local Feed`).
- **Build & Run Order (Important!):**
  ```bash
  # Step 1: Pack the shared library into module-13-building-assemblies/LocalFeed
  cd section-13-3-creating-shared-assemblies-nuget/UnitConverterLib
  dotnet pack -c Release

  # Step 2: Restore, build, and run the client consuming the NuGet package
  cd ../UnitConverterClient
  dotnet run
  ```
- **Live Classroom Demo Extension:** Bump `<Version>` in `UnitConverterLib.csproj` from `1.2.0` to `1.3.0`, run `dotnet pack -c Release`, update `UnitConverterClient.csproj` to `Version="1.3.0"`, and re-run to show clean side-by-side semantic versioning without touching the GAC.

---

## Demo vs. Lab Comparison

| Aspect | Module 13 Demos (Instructor) | Module 13 Labs (Students) |
|---|---|---|
| **Private Assembly** | `TaxCalculatorLib` (`SalesTaxCalculator`, `internal TaxRateTable`) + `TaxClient` (Console) | — |
| **Shared Assembly (NuGet)** | `UnitConverterLib` v1.2.0 (`UnitConverter`: temp/distance/weight) packed to `demos/module-13-building-assemblies/LocalFeed` | Lab 13.1: `MortgageLib` v1.5.0 (`MortgageCalculator`) packed to `AdvNET_CS/LocalFeed` |
| **Shared Client App** | `UnitConverterClient` (Console) | Lab 13.2: `LoanClient` (`MortgageGUI` WinForms) |
| **Core Patterns Modeled** | `internal` vs `public` scope, `.csproj` NuGet metadata, `dotnet pack`, `PackageOutputPath`, `PackageReference`, NuGet cache gotcha | Building, packing, and consuming a versioned shared NuGet package |
