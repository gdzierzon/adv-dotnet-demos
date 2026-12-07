using System.Runtime.CompilerServices;
using System.Threading;

namespace SynchronizationDemo
{
    /// <summary>
    /// Demonstrates classic lock (object), .NET 9+/10 System.Threading.Lock,
    /// and [MethodImpl(MethodImplOptions.Synchronized)] on a BankAccount domain.
    /// </summary>
    class BankAccount
    {
        // Classic private lock object (preferred over locking on 'this' or string literals).
        private readonly object _classicLock = new object();

        // [NET 10 NOTE]: System.Threading.Lock was introduced in .NET 9 and is available in .NET 10.
        // When used with the C# 'lock' keyword, the compiler emits Lock.EnterScope() instead of
        // Monitor.Enter/Exit, reducing overhead and preventing accidental locking on arbitrary objects.
        private readonly Lock _modernLock = new Lock();

        public int UnsafeBalance { get; private set; }
        public int ClassicLockedBalance { get; private set; }
        public int ModernLockedBalance { get; private set; }
        public int SynchronizedAttrBalance { get; private set; }

        public void DepositUnsafe(int amount)
        {
            // Deliberately non-atomic read-modify-write to expose race condition.
            int current = UnsafeBalance;
            Thread.SpinWait(50);
            UnsafeBalance = current + amount;
        }

        public void DepositWithClassicLock(int amount)
        {
            lock (_classicLock)
            {
                int current = ClassicLockedBalance;
                Thread.SpinWait(50);
                ClassicLockedBalance = current + amount;
            }
        }

        public void DepositWithModernDotNet10Lock(int amount)
        {
            lock (_modernLock)
            {
                int current = ModernLockedBalance;
                Thread.SpinWait(50);
                ModernLockedBalance = current + amount;
            }
        }

        // Student Guide p. 10-48: Method-level synchronization attribute.
        // Note: Locks on 'this' (instance) or typeof(BankAccount) (static), so prefer private locks in new code.
        [MethodImpl(MethodImplOptions.Synchronized)]
        public void DepositWithMethodImplAttribute(int amount)
        {
            int current = SynchronizedAttrBalance;
            Thread.SpinWait(50);
            SynchronizedAttrBalance = current + amount;
        }
    }
}
