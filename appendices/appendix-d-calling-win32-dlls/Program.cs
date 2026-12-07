using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;

namespace AppendixDCallingWin32Dlls
{
    internal class Program
    {
        private const uint MbOk = 0x00000000;
        private const uint MbIconInformation = 0x00000040;

        private static void Main(string[] args)
        {
            Console.WriteLine("=================================================================");
            Console.WriteLine(" Appendix D: Calling Win32 DLLs from .NET 10 (P/Invoke)");
            Console.WriteLine("=================================================================");
            Console.WriteLine();

            ShowMarshallingOverview();

            bool showMessageBox = args.Any(a =>
                string.Equals(a, "--messagebox", StringComparison.OrdinalIgnoreCase));

            // [NET 10 NOTE]: Always guard OS-specific P/Invoke calls with OperatingSystem.IsWindows()
            // so cross-platform projects compile and degrade gracefully on macOS and Linux.
            if (OperatingSystem.IsWindows())
            {
                RunWindowsNativeCalls(showMessageBox);
            }
            else
            {
                Console.WriteLine("--- Live Win32 Execution Skipped (Non-Windows Host) ---");
                Console.WriteLine($"Current OS: {RuntimeInformation.OSDescription}");
                Console.WriteLine("kernel32.dll and user32.dll exist only on Windows.");
                Console.WriteLine("When you run this exact compiled binary on Windows, it will execute:");
                Console.WriteLine("  1. Classic [DllImport]:  GetCurrentProcessId, GetSystemInfo, GetComputerNameW, GetCursorPos");
                Console.WriteLine("  2. Modern [LibraryImport]: GetCurrentProcessId, GetTickCount64, GetSystemInfo");
                Console.WriteLine("  3. Optional user32.dll MessageBoxW (pass --messagebox on Windows)");
                Console.WriteLine();
            }

            Console.WriteLine("Appendix D demo completed.");
        }

        private static void ShowMarshallingOverview()
        {
            Console.WriteLine("--- 1. Blittable Struct Layout & P/Invoke Summary (Cross-Platform) ---");
            Console.WriteLine($"  Marshal.SizeOf<POINT>()       = {Marshal.SizeOf<POINT>()} bytes (2 x 32-bit int)");
            Console.WriteLine($"  Marshal.SizeOf<SYSTEM_INFO>() = {Marshal.SizeOf<SYSTEM_INFO>()} bytes (pointer width: {IntPtr.Size * 8}-bit)");
            Console.WriteLine();
            Console.WriteLine("  Blittable types (copied directly):   byte, short, int, uint, long, IntPtr, sequential structs of blittables");
            Console.WriteLine("  Non-blittable types (converted):     string (UTF-16/ANSI), bool (1/4 bytes), char, StringBuilder");
            Console.WriteLine("  [NET 10 NOTE]: Prefer [LibraryImport] (source-generated) over [DllImport] for new P/Invoke declarations.");
            Console.WriteLine();
        }

        [SupportedOSPlatform("windows")]
        private static void RunWindowsNativeCalls(bool showMessageBox)
        {
            Console.WriteLine("--- 2. Live Win32 Calls via Classic [DllImport] ---");

            uint classicPid = ClassicNativeMethods.GetCurrentProcessId();
            Console.WriteLine($"  kernel32.GetCurrentProcessId() = {classicPid} (managed Environment.ProcessId = {Environment.ProcessId})");

            // Pre-allocated StringBuilder buffer pattern (Student Guide page D-10)
            uint bufferLen = 256;
            StringBuilder computerName = new StringBuilder((int)bufferLen);
            if (ClassicNativeMethods.GetComputerName(computerName, ref bufferLen))
            {
                Console.WriteLine($"  kernel32.GetComputerNameW()    = {computerName} ({bufferLen} chars)");
            }

            // Blittable struct by-ref pattern (Student Guide page D-5)
            if (ClassicNativeMethods.GetCursorPos(out POINT cursor))
            {
                Console.WriteLine($"  user32.GetCursorPos()          = ({cursor.X}, {cursor.Y})");
            }

            ClassicNativeMethods.GetSystemInfo(out SYSTEM_INFO classicInfo);
            Console.WriteLine($"  kernel32.GetSystemInfo()       = {classicInfo.NumberOfProcessors} logical processors, PageSize={classicInfo.PageSize} bytes");
            Console.WriteLine();

            Console.WriteLine("--- 3. Live Win32 Calls via Modern .NET 10 [LibraryImport] ---");

            uint modernPid = ModernNativeMethods.GetCurrentProcessId();
            ulong uptimeMs = ModernNativeMethods.GetTickCount64();
            ModernNativeMethods.GetSystemInfo(out SYSTEM_INFO modernInfo);

            Console.WriteLine($"  [LibraryImport] GetCurrentProcessId() = {modernPid}");
            Console.WriteLine($"  [LibraryImport] GetTickCount64()      = {uptimeMs:N0} ms ({TimeSpan.FromMilliseconds(uptimeMs):d\\.hh\\:mm\\:ss})");
            Console.WriteLine($"  [LibraryImport] GetSystemInfo()       = {modernInfo.NumberOfProcessors} logical processors, AllocationGranularity={modernInfo.AllocationGranularity} bytes");

            if (showMessageBox)
            {
                Console.WriteLine("  Displaying Win32 MessageBoxW via [LibraryImport]...");
                int result = ModernNativeMethods.MessageBoxModern(
                    IntPtr.Zero,
                    "Hello from .NET 10 [LibraryImport] calling user32.dll MessageBoxW!",
                    "Appendix D — Win32 P/Invoke Demo",
                    MbOk | MbIconInformation);
                Console.WriteLine($"  MessageBoxW returned: {result}");
            }
            else
            {
                Console.WriteLine("  (Tip: pass --messagebox to also display a live user32.dll MessageBoxW dialog.)");
            }

            Console.WriteLine();
        }
    }
}
