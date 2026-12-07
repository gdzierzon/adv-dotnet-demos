# Module 14: Attributes and Reflection (.NET 10)

Instructor demos for **Module 14 — Attributes and Reflection** (Student Guide pages 14-1 to 14-62), updated for **.NET 10**.

---

## Key .NET 10 Notes vs. Student Guide

- **`Assembly.LoadFrom("http://...")` is no longer supported** in .NET Core / .NET 5–10 (Code Access Security and remote URL assembly loading were removed). Load plugins from local file paths using `Assembly.LoadFrom(path)` or `AssemblyLoadContext`.
- **`Assembly.LoadWithPartialName(...)` is obsolete** — use `Assembly.Load(AssemblyName)` or `Assembly.LoadFrom(path)`.
- **`AssemblyLoadContext` (.NET Core / .NET 10):** Replaces legacy `AppDomain` isolation for plugin loading and supports **collectible (unloadable)** contexts (`new AssemblyLoadContext("PluginCtx", isCollectible: true)`), demonstrated in `section-14-3-using-reflection/ReflectionHostConsole`.
- **Assembly-level attributes:** In SDK-style `.csproj` files, properties like `<Company>`, `<Copyright>`, `<Version>`, and `<AssemblyTitle>` automatically generate `[assembly: ...]` attributes at build time (replacing manual `Properties/AssemblyInfo.cs` files), though you can still add custom `[assembly: ...]` attributes in any `.cs` file.

---

## Sections & Demos

### Section 14-1: Working with Attributes
- **Project:** `section-14-1-working-with-attributes/WorkingWithAttributes.csproj` (`net10.0` Console)
- **What it demonstrates:**
  - `[Obsolete]` with positional and named parameters (`IsError = false` vs. `IsError = true`, Student Guide pp. 14-9–14-10)
  - `[Conditional("DEBUG")]` and `[Conditional("DIAGNOSTIC_TRACE")]`
  - `[DebuggerDisplay]` for clean debugger tooltips
  - Assembly-level attributes (`[assembly: AssemblyMetadata(...)]`, `AssemblyCopyrightAttribute`, `AssemblyCompanyAttribute`) read back at runtime
- **Run:**
  ```bash
  cd section-14-1-working-with-attributes
  dotnet run
  ```

### Section 14-2: Custom Attributes
- **Projects:**
  - `section-14-2-custom-attributes/PluginContractsLib/` (`net10.0` Class Library)
  - `section-14-2-custom-attributes/CustomAttributeReader/` (`net10.0` Console)
- **What it demonstrates:**
  - Defining custom attributes derived from `System.Attribute` (`DeveloperInfoAttribute` from Student Guide pp. 14-12–14-17 and `AuditTagAttribute`)
  - `[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]`
  - Positional (constructor) vs. named (public field/property) attribute parameters
  - Querying attributes at runtime with `IsDefined`, `GetCustomAttributes`, and generic `GetCustomAttributes<T>()`
- **Run:**
  ```bash
  cd section-14-2-custom-attributes/CustomAttributeReader
  dotnet run
  ```

### Section 14-3: Using Reflection
- **Projects:**
  - `section-14-3-using-reflection/ToolContractsLib/` (`net10.0` Class Library defining `[ToolScreenAttribute]` and `IToolPlugin`)
  - `section-14-3-using-reflection/SampleToolsLib/` (`net10.0-windows` WinForms Class Library with 3 WinForms screens decorated with `[ToolScreenAttribute]` **and** 2 console-runnable `IToolPlugin` classes)
  - `section-14-3-using-reflection/ReflectionHostConsole/` (`net10.0` Console — **no** project reference to `SampleToolsLib`)
  - `section-14-3-using-reflection/ReflectionHostWinForms/` (`net10.0-windows` WinForms — **no** project reference to `SampleToolsLib`)
- **What it demonstrates:**
  - Loading an unreferenced assembly at runtime with `Assembly.LoadFrom(path)`
  - Inspecting types, members, private fields/methods via `BindingFlags.NonPublic | BindingFlags.Instance`, and custom attributes
  - Dynamic instantiation with `Activator.CreateInstance` and `Assembly.CreateInstance`
  - Late-bound invocation via `MethodInfo.Invoke(instance, args)` **and** C# `dynamic` (Student Guide pp. 14-38–14-42)
  - Dynamically discovering `[ToolScreenAttribute]` WinForms screens and launching them with `form.ShowDialog()` (modeling Lab 14.3)
  - Modern .NET 10 `AssemblyLoadContext(isCollectible: true)` isolation
- **Build & Run Order:**
  ```bash
  # Step 1: Build SampleToolsLib first (neither host has a compile-time reference to it!)
  cd section-14-3-using-reflection/SampleToolsLib
  dotnet build

  # Step 2: Run the Console reflection host (auto-discovers SampleToolsLib.dll or accepts a path arg)
  cd ../ReflectionHostConsole
  dotnet run

  # Step 3 (Windows): Run the WinForms launcher host to open tool forms dynamically
  cd ../ReflectionHostWinForms
  dotnet run
  ```

### Section 14-4: Case Study — Reflection & Late Binding (Calculation Engine)
- **Project:** `section-14-4-case-study-reflection-late-binding/CalculationEngineDemo.csproj` (`net10.0` Console)
- **What it demonstrates:**
  - Console adaptation of Student Guide §14-4 (pp. 14-43–14-61)
  - Custom `[CalcCategory]` and `[CalcMethod]` attributes applied to `GeometryCalc` and `FinanceCalc` (including 0-parameter `PiConstant()` and `SimpleInterest(...)` answering the Student Guide's Thought Questions on pp. 14-59–14-61!)
  - Discovering categories, methods, and `ParameterInfo[]` metadata via reflection and invoking operations dynamically via `Assembly.CreateInstance` + `MethodInfo.Invoke`
- **Run:**
  ```bash
  cd section-14-4-case-study-reflection-late-binding
  dotnet run                # Runs automated showcase of all discovered operations
  dotnet run -- --interactive  # Interactive prompt to pick a category, method, and arguments
  ```

---

## Demo vs. Lab Comparison

| Aspect | Module 14 Demos (Instructor) | Module 14 Labs (Students) |
|---|---|---|
| **Custom Attribute Library** | `PluginContractsLib` (`[DeveloperInfo]`, `[AuditTag]`) & `ToolContractsLib` (`[ToolScreen]`, `IToolPlugin`) | Lab 14.1: `AttributesLib` (`[FormDescription]`) |
| **Dynamic Plugin Library** | `SampleToolsLib` (3 Utility/Diagnostics WinForms + 2 Console `IToolPlugin` classes) | Lab 14.2: `HumanResourcesLib` (4 HR WinForms: NewHires, SickLeave, Termination, Vacation) |
| **Reflection Host** | `ReflectionHostConsole` + `ReflectionHostWinForms` (`ToolLauncherForm`) + §14-4 Calculation Engine | Lab 14.3: `MainApp` (`Form1` WinForms loading `HumanResourcesLib.dll`) |
| **Core Patterns Modeled** | `[AttributeUsage]`, `Assembly.LoadFrom`, `GetCustomAttributes`, `CreateInstance`, `MethodInfo.Invoke`, `dynamic`, `AssemblyLoadContext` | Creating an attribute DLL, decorating WinForms in a plugin DLL, dynamically loading & showing forms |
