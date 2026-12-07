using System;
using System.Runtime.InteropServices;

namespace AppendixFCallingDotNetFromUnmanaged
{
    /// <summary>
    /// COM-visible class mirroring the Student Guide's Calculator class (Appendix F, page F-6),
    /// retaining the exact CLSID GUID from the Student Guide.
    /// </summary>
    // [NET 10 NOTE]:
    //   - In .NET Framework 4.x, you built this Class Library and ran:
    //       regasm myAssembly.dll /tlb:myAssembly.tlb
    //   - regasm.exe and tlbexp.exe DO NOT EXIST for .NET 10!
    //   - Instead, set <EnableComHosting>true</EnableComHosting> in the .csproj on Windows.
    //     MSBuild outputs AppendixFCallingDotNetFromUnmanaged.comhost.dll alongside the managed DLL,
    //     and you register the COM server with standard Windows regsvr32.exe.
    //   - [ClassInterface(ClassInterfaceType.None)] is best practice: it forces COM clients to
    //     program against the explicit IMath interface instead of an auto-generated class interface.
    [ComVisible(true)]
    [Guid("9A22B94F-CEDE-48f8-9DB1-3AFC52C762CC")]
    [ClassInterface(ClassInterfaceType.None)]
    [ProgId("HottDemos.ComCalculator")]
    public class Calculator : IMath
    {
        // COM activation (CoCreateInstance) requires a public parameterless constructor.
        public Calculator()
        {
        }

        public int Add(int n1, int n2)
        {
            return n1 + n2;
        }

        public int Subtract(int n1, int n2)
        {
            return n1 - n2;
        }

        public string GetServerInfo()
        {
            return $"HOTT Appendix F .NET COM Server running on {RuntimeInformation.FrameworkDescription}";
        }

        // Mirrors Student Guide page F-3: restricting visibility of a public member from COM.
        [ComVisible(false)]
        public string InternalManagedOnlyHelper()
        {
            return "Visible to .NET callers only; hidden from COM Callable Wrappers (CCW).";
        }
    }
}
