using System.Runtime.InteropServices;

namespace AppendixDCallingWin32Dlls
{
    /// <summary>
    /// Blittable Win32 POINT structure (Student Guide Appendix D, pages D-4 to D-5).
    /// LayoutKind.Sequential guarantees the fields stay in declaration order in native memory.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct POINT
    {
        public int X;
        public int Y;
    }
}
