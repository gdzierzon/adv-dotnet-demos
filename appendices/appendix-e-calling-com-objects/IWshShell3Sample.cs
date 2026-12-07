using System;
using System.Runtime.InteropServices;

namespace AppendixECallingComObjects
{
    /// <summary>
    /// Illustrates manual early-bound COM interface definition using [ComImport], [Guid],
    /// and [InterfaceType] — what Visual Studio's COM Reference / TlbImp automatically
    /// generates inside a Runtime Callable Wrapper (RCW) interop assembly.
    /// </summary>
    // [NET 10 NOTE]:
    // 1. Built-in COM interop ([ComImport], Type.GetTypeFromProgID, dynamic RCW) is Windows-only
    //    and remains supported in .NET 10 on Windows.
    // 2. For trimming / NativeAOT-compatible COM interop in .NET 8+/10, Microsoft introduced
    //    source-generated COM interop via System.Runtime.InteropServices.Marshalling.GeneratedComInterfaceAttribute
    //    and StrategyBasedComWrappers.
    // 3. Student Guide page E-6 showed early-bound Microsoft Word automation:
    //      Word.Application app = new Word.Application();
    //      bool isOK = app.CheckSpelling("hhorsdaw");
    //      app.Quit();
    //    In .NET 10 on Windows, you can still add a <COMReference> in the .csproj to generate
    //    that RCW, OR use late-bound Type.GetTypeFromProgID("WScript.Shell") as demonstrated
    //    in Program.cs (which requires no Office installation).
    [ComImport]
    [Guid("41904400-BE18-11D3-A28B-00104BD35090")] // IWshShell3 IID from wshom.ocx
    [InterfaceType(ComInterfaceType.InterfaceIsDual)]
    internal interface IWshShell3Sample
    {
        // Only illustrative metadata for classroom discussion of RCW interface mapping.
        // Live calls in Program.cs use late-bound IDispatch via dynamic + Type.GetTypeFromProgID.
        string ExpandEnvironmentStrings([MarshalAs(UnmanagedType.BStr)] string strSrc);
    }
}
