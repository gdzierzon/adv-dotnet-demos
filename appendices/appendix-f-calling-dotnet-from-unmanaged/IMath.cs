using System;
using System.Runtime.InteropServices;

namespace AppendixFCallingDotNetFromUnmanaged
{
    /// <summary>
    /// COM-visible interface mirroring the Student Guide's IMath interface (Appendix F, page F-5),
    /// retaining the exact IID GUID from the Student Guide.
    /// </summary>
    // [NET 10 NOTE]:
    //   - [ComVisible(true)] explicitly exposes this interface through the COM Callable Wrapper (CCW).
    //   - [Guid(...)] assigns the Interface ID (IID) used by C++ / VBScript / PowerShell clients.
    //   - [InterfaceType(ComInterfaceType.InterfaceIsDual)] supports BOTH early-bound vtable calls
    //     (C++ CoCreateInstance) AND late-bound IDispatch automation (VBScript / PowerShell).
    [ComVisible(true)]
    [Guid("786C463B-BE39-44a5-AAD4-29123A5334AB")]
    [InterfaceType(ComInterfaceType.InterfaceIsDual)]
    public interface IMath
    {
        int Add(int n1, int n2);
        int Subtract(int n1, int n2);
        string GetServerInfo();
    }
}
