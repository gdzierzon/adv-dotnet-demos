namespace SynchronizationDemo;

/// <summary>
/// A bank account with two ways to deposit: one with a race condition, and one protected by a lock.
/// </summary>
class BankAccount
{
    // The lock object: private (no outside code can lock it) and readonly (it can never be swapped).
    // System.Threading.Lock is new in .NET 9. On older versions use:  private readonly object _balanceLock = new();
    // Never lock (this) or lock on a string — other code could take the same lock.
    private readonly Lock _balanceLock = new();

    public decimal Balance { get; private set; }

    // ❌ RACE CONDITION: "read, add, write back" is three steps.
    //    Two threads can both read the same old balance, and one deposit gets lost.
    public void DepositUnsafe(decimal amount)
    {
        decimal current = Balance;      // 1. read
        Thread.SpinWait(20);            //    (tiny pause so the race shows up reliably in class)
        Balance = current + amount;     // 2. add + 3. write back
    }

    // ✅ The lock lets only one thread at a time run the three steps.
    public void Deposit(decimal amount)
    {
        lock (_balanceLock)
        {
            decimal current = Balance;
            Thread.SpinWait(20);
            Balance = current + amount;
        }
    }
}
