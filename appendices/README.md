# Appendices A–F: .NET 10 Instructor Demo Projects

This folder contains compile-verified **.NET 10 (C#)** instructor demonstrations for **Appendices A through F** of the *Advanced .NET Framework Programming* course. Each demo directly mirrors the Student Guide's examples and domain models while clearly demonstrating how obsolete .NET Framework 4.x APIs have been replaced or modernized in .NET 10.

## .NET Framework 4.x → .NET 10 Migration Summary

| Appendix | Course Topic | .NET Framework 4.x (Student Guide) | .NET 10 Replacement / Status | Demo Project |
| :--- | :--- | :--- | :--- | :--- |
| **A** | Serialization | `BinaryFormatter`, `SoapFormatter`, `XmlSerializer` | `BinaryFormatter` permanently removed in .NET 9+ (`SYSLIB0011` / `PlatformNotSupportedException`); `SoapFormatter` removed. Use **`System.Text.Json.JsonSerializer`** (primary), **`XmlSerializer`** (still supported), and **`DataContractSerializer`** (still supported, handles private fields & circular references). | [`appendix-a-serialization/`](./appendix-a-serialization/) |
| **B** | Web Services | `.asmx` XML Web Services (`System.Web.Services`, `[WebMethod]`, SOAP/WSDL, `Add Web Reference` proxy, `BeginXxx`/`XxxAsync`) | `.asmx` & `System.Web.Services` do not exist in .NET 10. Use **ASP.NET Core Web API** (`Microsoft.NET.Sdk.Web`) with Controllers & Minimal APIs returning JSON DTOs, consumed via **`HttpClient`** + `async`/`await`. | [`appendix-b-web-services/`](./appendix-b-web-services/) |
| **C** | Processes & AppDomains | `System.Diagnostics.Process`, `AppDomain.CreateDomain(...)` | `Process` works cross-platform (`UseShellExecute` now defaults to `false`). **`AppDomain.CreateDomain` throws `PlatformNotSupportedException`**; use **`AssemblyLoadContext`** (collectible load contexts) for assembly isolation & unloading. | [`appendix-c-processes-and-appdomains/`](./appendix-c-processes-and-appdomains/) |
| **D** | Calling Win32 DLLs | P/Invoke with `[DllImport]`, `StringBuilder`, `[StructLayout]`, `[MarshalAs]` | `[DllImport]` still works; **.NET 7+/10 adds source-generated `[LibraryImport]`** (compile-time marshalling, AOT-friendly, `Span<char>`/`char[]`). Guard OS-specific calls with `OperatingSystem.IsWindows()`. | [`appendix-d-calling-win32-dlls/`](./appendix-d-calling-win32-dlls/) |
| **E** | Calling COM Objects from .NET | Runtime Callable Wrappers (RCW), Visual Studio COM Reference, `Word.Application` | Windows-only. RCWs, `<COMReference>`, late-bound `Type.GetTypeFromProgID` + `dynamic`, `[ComImport]`, and `Marshal.ReleaseComObject` still work on Windows. Modern AOT scenarios use `ComWrappers` / `[GeneratedComInterface]`. | [`appendix-e-calling-com-objects/`](./appendix-e-calling-com-objects/) |
| **F** | Calling .NET from Unmanaged Code | COM Callable Wrappers (CCW), `regasm.exe /tlb:`, `tlbexp.exe` | `regasm.exe` and `tlbexp.exe` do not exist for .NET 10. Use **`<EnableComHosting>true</EnableComHosting>`** to generate `<Assembly>.comhost.dll` and register with **`regsvr32`**. For non-COM native exports, use `[UnmanagedCallersOnly]` with NativeAOT. | [`appendix-f-calling-dotnet-from-unmanaged/`](./appendix-f-calling-dotnet-from-unmanaged/) |

## Building and Running the Demos

All projects target `net10.0` and inherit shared settings from [`../Directory.Build.props`](../Directory.Build.props).

```bash
# Appendix A — Serialization (Console)
dotnet run --project appendix-a-serialization

# Appendix B — Web Services (ASP.NET Core Web API)
dotnet run --project appendix-b-web-services

# Appendix C — Processes and AppDomains / AssemblyLoadContext (Console)
dotnet run --project appendix-c-processes-and-appdomains

# Appendix D — Calling Win32 DLLs (Console; runs live Win32 calls on Windows)
dotnet run --project appendix-d-calling-win32-dlls

# Appendix E — Calling COM Objects (Console; runs live COM calls on Windows)
dotnet run --project appendix-e-calling-com-objects

# Appendix F — Calling .NET from Unmanaged Code (Class Library; generates .comhost.dll on Windows)
dotnet build appendix-f-calling-dotnet-from-unmanaged
```
