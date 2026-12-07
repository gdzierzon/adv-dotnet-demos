using System;
using System.IO;
using System.Runtime.InteropServices;

namespace CommonDotNetInterfaces
{
    // Full IDisposable pattern adapted from SG p. 2-99 to 2-102
    public class ResourceManager : IDisposable
    {
        private MemoryStream? _managedBuffer; // Managed IDisposable resource
        private IntPtr _unmanagedHandle;      // Unmanaged native memory handle
        private bool _disposed = false;

        public ResourceManager()
        {
            Console.WriteLine("  [ResourceManager] Constructor: allocating managed + unmanaged resources.");
            _managedBuffer = new MemoryStream(256);
            _unmanagedHandle = Marshal.AllocHGlobal(64);
        }

        public void DoWork(string label)
        {
            // [NET 10 NOTE]: ObjectDisposedException.ThrowIf (added in .NET 7) is a concise guard.
            ObjectDisposedException.ThrowIf(_disposed, this);
            Console.WriteLine("  [ResourceManager] Working with resources ({0}).", label);
        }

        public void Dispose()
        {
            Console.WriteLine("  [ResourceManager] Dispose() called.");
            Dispose(true);
            // Prevent finalizer from running since resources are already cleaned up
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }

            Console.WriteLine("  [ResourceManager] Dispose(disposing: {0})", disposing);

            if (disposing)
            {
                Console.WriteLine("    -> Releasing managed resources (MemoryStream).");
                _managedBuffer?.Dispose();
                _managedBuffer = null;
            }

            if (_unmanagedHandle != IntPtr.Zero)
            {
                Console.WriteLine("    -> Releasing unmanaged memory (Marshal.FreeHGlobal).");
                Marshal.FreeHGlobal(_unmanagedHandle);
                _unmanagedHandle = IntPtr.Zero;
            }

            _disposed = true;
        }

        // Finalizer (destructor) safety net if caller forgets Dispose()
        ~ResourceManager()
        {
            Dispose(false);
        }
    }
}
