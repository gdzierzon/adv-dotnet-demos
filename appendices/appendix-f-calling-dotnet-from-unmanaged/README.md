# Appendix F: Calling .NET 10 from Unmanaged Code (COM Server / CCW)

## What Changed from .NET Framework 4.x to .NET 10?

In the Student Guide (Appendix F, pages F-1 to F-8), exposing a .NET class library to unmanaged COM clients required:
1. Decorating the interface (`IMath`) and class (`Calculator`) with `[Guid]` and `[ComVisible(true)]`.
2. Running **`regasm.exe myAssembly.dll /tlb:myAssembly.tlb`** (or `tlbexp.exe`) to register the COM Callable Wrapper (CCW) and emit a `.tlb` type library.

In **.NET 10**:
- **`regasm.exe` and `tlbexp.exe` do not exist** for .NET Core / .NET 5+ / .NET 10 assemblies.
- Instead, the .NET SDK provides **`<EnableComHosting>true</EnableComHosting>`** (Windows builds). Because the native COM host binary (`comhost.dll`) only ships on Windows (macOS/Linux MSBuild raises `NETSDK1091`), the `.csproj` conditions this property cleanly via:
  ```xml
  <EnableComHosting Condition="$([MSBuild]::IsOSPlatform('Windows'))">true</EnableComHosting>
  ```
  so the library compiles with 0 errors/warnings on macOS/Linux and automatically generates the COM host on Windows.
- Building on Windows produces a native shim named **`AppendixFCallingDotNetFromUnmanaged.comhost.dll`** alongside the managed `.dll` and `.runtimeconfig.json`.
- You register and unregister the `.comhost.dll` with the standard Windows **`regsvr32`** tool!

| Step | .NET Framework 4.x (Student Guide) | .NET 10 |
| :--- | :--- | :--- |
| **COM hosting shim** | `mscoree.dll` | `<AssemblyName>.comhost.dll` (via `<EnableComHosting>true</EnableComHosting>`) |
| **Register COM server** | `regasm MyAssembly.dll /codebase` | `regsvr32 AppendixFCallingDotNetFromUnmanaged.comhost.dll` (Elevated prompt) |
| **Unregister COM server** | `regasm /u MyAssembly.dll` | `regsvr32 /u AppendixFCallingDotNetFromUnmanaged.comhost.dll` |
| **Generate `.tlb` type library** | `regasm /tlb:` or `tlbexp.exe` | Author an `.idl` file and compile with `midl.exe`, or use the community [`dscom`](https://github.com/dspace-group/dscom) tool (`dscom tlbexport`), then embed via `<ComHostTypeLibrary>` |
| **Modern non-COM native exports** | Not built in | `[UnmanagedCallersOnly]` + **NativeAOT** (`<PublishAot>true</PublishAot>`) to export plain C functions directly from a `.dll` / `.dylib` / `.so` |

## COM Identifiers in This Project (Matching Student Guide Pages F-5 & F-6)

- **Interface (`IMath`) IID:** `{786C463B-BE39-44a5-AAD4-29123A5334AB}`
- **Class (`Calculator`) CLSID:** `{9A22B94F-CEDE-48f8-9DB1-3AFC52C762CC}`
- **ProgID:** `HottDemos.ComCalculator`

## Building & Registering on Windows

Run from an **Administrator** Command Prompt or PowerShell window on Windows:

```powershell
# 1. Build the COM server (generates AppendixFCallingDotNetFromUnmanaged.comhost.dll on Windows)
dotnet build appendix-f-calling-dotnet-from-unmanaged

# 2. Register the .NET 10 COM host with regsvr32 (replaces regasm.exe)
regsvr32 .\appendix-f-calling-dotnet-from-unmanaged\bin\Debug\net10.0\AppendixFCallingDotNetFromUnmanaged.comhost.dll
```

### Testing from PowerShell (IDispatch / Dual Interface)

Because `IMath` uses `ComInterfaceType.InterfaceIsDual`, you can test the registered COM server immediately from PowerShell or VBScript without even compiling C++:

```powershell
# Activate by CLSID (or ProgID if registered via type library / registry)
$type = [Type]::GetTypeFromCLSID([Guid]"9A22B94F-CEDE-48f8-9DB1-3AFC52C762CC")
$calc = [Activator]::CreateInstance($type)

$calc.Add(3, 2)           # 5
$calc.Subtract(3, 2)      # 1
$calc.GetServerInfo()     # HOTT Appendix F .NET COM Server running on .NET 10...
```

### Calling from Unmanaged C++ (Student Guide Page F-8)

Once a `.tlb` is generated (via `midl.exe` or `dscom tlbexport`), native C++ calls the exact same `CoCreateInstance` pattern shown in the Student Guide — except it no longer imports `mscorlib.tlb`:

```cpp
#include <windows.h>
#include <stdio.h>
#import "AppendixFCallingDotNetFromUnmanaged.tlb" no_namespace named_guids

int main()
{
    CoInitialize(NULL);
    IMath* math = NULL;

    HRESULT hr = CoCreateInstance(
        CLSID_Calculator, NULL, CLSCTX_INPROC_SERVER,
        IID_IMath, (void**)&math);

    if (SUCCEEDED(hr) && math != NULL)
    {
        long sum = math->Add(3, 2);
        long diff = math->Subtract(3, 2);
        printf("Sum = %ld and Difference = %ld\n", sum, diff);
        math->Release();
    }

    CoUninitialize();
    return 0;
}
```

### Unregistering When Finished

```powershell
regsvr32 /u .\appendix-f-calling-dotnet-from-unmanaged\bin\Debug\net10.0\AppendixFCallingDotNetFromUnmanaged.comhost.dll
```
