using System;
using System.Runtime.InteropServices;
using System.Text;

namespace AppendixDCallingWin32Dlls
{
    /// <summary>
    /// Classic P/Invoke declarations using [DllImport] (Student Guide Appendix D, pages D-4 to D-11).
    /// </summary>
    // [NET 10 NOTE]: [DllImport] is still fully supported in .NET 10, but it relies on
    // runtime-generated marshalling stubs (not NativeAOT-friendly). For new .NET 10 code,
    // prefer [LibraryImport] shown in ModernNativeMethods below.
    internal static class ClassicNativeMethods
    {
        [DllImport("kernel32.dll")]
        internal static extern uint GetCurrentProcessId();

        [DllImport("kernel32.dll")]
        internal static extern void GetSystemInfo(out SYSTEM_INFO lpSystemInfo);

        // Mirrors Student Guide page D-10 (passing a pre-allocated StringBuilder buffer + ref size)
        // and page D-11 (overriding parameter/return marshalling with [MarshalAs]).
        [DllImport("kernel32.dll", EntryPoint = "GetComputerNameW", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool GetComputerName(StringBuilder lpBuffer, ref uint lpnSize);

        // Mirrors Student Guide page D-5: GetCursorPos(ref POINT p)
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool GetCursorPos(out POINT lpPoint);

        // Mirrors Student Guide page D-11: explicit [MarshalAs] on string parameters
        [DllImport("user32.dll", EntryPoint = "MessageBoxW", CharSet = CharSet.Unicode, SetLastError = true)]
        internal static extern int MessageBoxClassic(
            IntPtr hWnd,
            [MarshalAs(UnmanagedType.LPWStr)] string text,
            [MarshalAs(UnmanagedType.LPWStr)] string caption,
            uint type);
    }
}
