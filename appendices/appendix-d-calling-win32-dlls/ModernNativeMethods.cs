using System;
using System.Runtime.InteropServices;

namespace AppendixDCallingWin32Dlls
{
    /// <summary>
    /// Modern .NET 7+/10 source-generated P/Invoke declarations using [LibraryImport].
    /// </summary>
    // [NET 10 NOTE]: [LibraryImport] generates all marshalling code at COMPILE TIME via a Roslyn
    // source generator instead of emitting IL stubs at runtime. Benefits:
    //   1. Faster startup and zero runtime stub generation overhead
    //   2. Full NativeAOT & trimming compatibility
    //   3. Requires 'partial' static methods and explicit StringMarshalling (no implicit CharSet guessing)
    //   4. Does NOT support legacy StringBuilder out-buffers (use char[] / Span<char> instead)
    internal static partial class ModernNativeMethods
    {
        [LibraryImport("kernel32.dll")]
        internal static partial uint GetCurrentProcessId();

        [LibraryImport("kernel32.dll")]
        internal static partial ulong GetTickCount64();

        [LibraryImport("kernel32.dll")]
        internal static partial void GetSystemInfo(out SYSTEM_INFO lpSystemInfo);

        [LibraryImport("user32.dll", EntryPoint = "MessageBoxW", StringMarshalling = StringMarshalling.Utf16)]
        internal static partial int MessageBoxModern(
            IntPtr hWnd,
            string text,
            string caption,
            uint type);
    }
}
