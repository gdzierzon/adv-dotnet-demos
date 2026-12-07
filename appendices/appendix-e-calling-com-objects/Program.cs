using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace AppendixECallingComObjects
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("=================================================================");
            Console.WriteLine(" Appendix E: Calling COM Objects from .NET 10 (RCW Interop)");
            Console.WriteLine("=================================================================");
            Console.WriteLine();

            ShowComInteropOverview();

            // [NET 10 NOTE]: COM (Component Object Model) is a Windows-only technology.
            // Guard COM activation with OperatingSystem.IsWindows() so the project builds cleanly
            // with 0 warnings on macOS/Linux and executes real COM calls on Windows.
            if (OperatingSystem.IsWindows())
            {
                DemoWScriptShellComObject();
                DemoScriptingDictionaryComObject();
            }
            else
            {
                Console.WriteLine("--- Live COM Activation Skipped (Non-Windows Host) ---");
                Console.WriteLine($"Current OS: {RuntimeInformation.OSDescription}");
                Console.WriteLine("COM servers (WScript.Shell, Scripting.Dictionary, Word.Application) exist only on Windows.");
                Console.WriteLine("When run on Windows, this demo activates real COM objects via Runtime Callable Wrappers:");
                Console.WriteLine("  1. Type.GetTypeFromProgID(\"WScript.Shell\") -> ExpandEnvironmentStrings & SpecialFolders");
                Console.WriteLine("  2. Type.GetTypeFromProgID(\"Scripting.Dictionary\") -> Add / Count / Item lookup");
                Console.WriteLine("  3. Deterministic COM reference release via Marshal.ReleaseComObject(...)");
                Console.WriteLine();
            }

            Console.WriteLine("Appendix E demo completed.");
        }

        private static void ShowComInteropOverview()
        {
            Console.WriteLine("--- COM Interop & Runtime Callable Wrapper (RCW) Summary ---");
            Console.WriteLine("  - COM objects are identified in the Windows Registry by CLSIDs & IIDs (GUIDs).");
            Console.WriteLine("  - .NET wraps each COM object in a Runtime Callable Wrapper (RCW) that marshals");
            Console.WriteLine("    data and translates managed calls into COM IUnknown / IDispatch calls.");
            Console.WriteLine("  - Example [ComImport] IID declared in IWshShell3Sample.cs:");
            Console.WriteLine($"      {typeof(IWshShell3Sample).Name} GUID = {typeof(IWshShell3Sample).GUID:B}");
            Console.WriteLine("  - [NET 10 NOTE]: Built-in COM interop works on Windows; for NativeAOT/trimming,");
            Console.WriteLine("    .NET 8+/10 also provides ComWrappers and [GeneratedComInterface].");
            Console.WriteLine();
        }

        [SupportedOSPlatform("windows")]
        private static void DemoWScriptShellComObject()
        {
            Console.WriteLine("--- 1. Late-Bound COM Automation: WScript.Shell (Built into Windows) ---");

            // [NET 10 NOTE]: Type.GetTypeFromProgID looks up the ProgID in HKCR and creates
            // a System.__ComObject wrapped in a Runtime Callable Wrapper (RCW).
            Type? shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType is null)
            {
                Console.WriteLine("  ProgID 'WScript.Shell' was not found in the Windows Registry.");
                return;
            }

            object? shellObj = Activator.CreateInstance(shellType);
            if (shellObj is null)
            {
                Console.WriteLine("  Failed to instantiate WScript.Shell.");
                return;
            }

            try
            {
                // Using C# 'dynamic' dispatches calls through the COM object's IDispatch interface.
                dynamic shell = shellObj;

                string expanded = shell.ExpandEnvironmentStrings("OS=%OS% | Computer=%COMPUTERNAME% | User=%USERNAME%");
                string desktopFolder = shell.SpecialFolders.Item("Desktop");

                Console.WriteLine($"  RCW Managed Type:        {shellObj.GetType().FullName}");
                Console.WriteLine($"  ExpandEnvironmentStrings: {expanded}");
                Console.WriteLine($"  Desktop SpecialFolder:   {desktopFolder}");
            }
            finally
            {
                // [NET 10 NOTE]: COM uses deterministic reference counting (AddRef / Release).
                // Calling Marshal.ReleaseComObject releases the underlying COM interface promptly
                // instead of waiting for the .NET garbage collector to finalize the RCW.
                int remainingRefs = Marshal.ReleaseComObject(shellObj);
                Console.WriteLine($"  Marshal.ReleaseComObject(WScript.Shell) -> remaining RCW ref count: {remainingRefs}");
            }

            Console.WriteLine();
        }

        [SupportedOSPlatform("windows")]
        private static void DemoScriptingDictionaryComObject()
        {
            Console.WriteLine("--- 2. Stateful COM Server: Scripting.Dictionary ---");

            Type? dictType = Type.GetTypeFromProgID("Scripting.Dictionary");
            if (dictType is null)
            {
                Console.WriteLine("  ProgID 'Scripting.Dictionary' was not found in the Windows Registry.");
                return;
            }

            object? dictObj = Activator.CreateInstance(dictType);
            if (dictObj is null)
            {
                Console.WriteLine("  Failed to instantiate Scripting.Dictionary.");
                return;
            }

            try
            {
                dynamic dict = dictObj;
                dict.Add("Course", "Advanced .NET Programming");
                dict.Add("Runtime", ".NET 10");
                dict.Add("Wrapper", "Runtime Callable Wrapper (RCW)");

                Console.WriteLine($"  COM Dictionary Count:   {dict.Count}");
                Console.WriteLine($"  dict[\"Course\"]        = {dict.Item("Course")}");
                Console.WriteLine($"  dict[\"Runtime\"]       = {dict.Item("Runtime")}");
                Console.WriteLine($"  dict[\"Wrapper\"]       = {dict.Item("Wrapper")}");
            }
            finally
            {
                int remainingRefs = Marshal.ReleaseComObject(dictObj);
                Console.WriteLine($"  Marshal.ReleaseComObject(Scripting.Dictionary) -> remaining RCW ref count: {remainingRefs}");
            }

            Console.WriteLine();
        }
    }
}
