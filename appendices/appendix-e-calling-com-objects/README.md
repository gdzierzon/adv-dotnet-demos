# Appendix E: Calling COM Objects from .NET 10

## Overview

COM (Component Object Model) is a **Windows-only** binary interoperability technology. To call a COM component from .NET, the runtime creates a **Runtime Callable Wrapper (RCW)** that translates managed method calls into COM `IUnknown`/`IDispatch` calls, marshals parameters, and manages COM reference counting (`AddRef`/`Release`).

## What Changed in .NET 10?

| Topic | .NET Framework 4.x (Student Guide) | .NET 10 |
| :--- | :--- | :--- |
| **Platform support** | Windows only | Windows only (`OperatingSystem.IsWindows()` guard recommended for cross-platform builds) |
| **Early-bound RCWs** | Visual Studio **Add Reference → COM tab** (runs `tlbimp.exe`) | Still works on Windows via `<COMReference>` in `.csproj` (MSBuild / Visual Studio on Windows) |
| **Late-bound automation** | `Type.GetTypeFromProgID` + `Activator.CreateInstance` + `dynamic` | Fully supported on Windows — demonstrated live in this project using built-in `WScript.Shell` and `Scripting.Dictionary` |
| **Lifetime cleanup** | `Marshal.ReleaseComObject(comObj)` | Still recommended on Windows when deterministic release is required (e.g., closing Office/Excel/Word processes) |
| **NativeAOT / Trimming** | Not applicable | Built-in COM interop is not NativeAOT-compatible; .NET 8+/10 provides **`ComWrappers`** and **`[GeneratedComInterface]`** for source-generated COM interop |

## Early-Bound `Word.Application` Example (Student Guide Page E-6)

In the Student Guide, Microsoft Word is automated via an early-bound RCW added through Visual Studio's COM reference tab:

```xml
<!-- In a Windows .csproj when Microsoft Word is installed -->
<ItemGroup>
  <COMReference Include="Microsoft.Office.Interop.Word">
    <WrapperTool>tlbimp</WrapperTool>
    <EmbedInteropTypes>true</EmbedInteropTypes>
  </COMReference>
</ItemGroup>
```

```csharp
var app = new Microsoft.Office.Interop.Word.Application();
try
{
    bool isOk = app.CheckSpelling("hhorsdaw");
    Console.WriteLine(isOk); // False
}
finally
{
    app.Quit();
    Marshal.ReleaseComObject(app);
}
```

Because classroom machines may not have Microsoft Office installed, this demo runs against **`WScript.Shell`** and **`Scripting.Dictionary`**, which are built into every Windows installation.

## Running the Demo

```bash
dotnet run --project appendix-e-calling-com-objects
```

- On **Windows**: Activates `WScript.Shell` and `Scripting.Dictionary` via COM, invokes methods/properties over `dynamic`, and releases each RCW via `Marshal.ReleaseComObject`.
- On **macOS / Linux**: Compiles with 0 warnings, prints the RCW summary, and explains that live COM activation requires Windows.
