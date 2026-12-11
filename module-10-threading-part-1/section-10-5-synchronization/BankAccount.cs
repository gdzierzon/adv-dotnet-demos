namespace SynchronizationDemo;

/// <summary>
/// A bank account demonstrating an unprotected race condition vs. .NET 9+/10 System.Threading.Lock.
/// </summary>
class BankAccount
{
    // Private, readonly, dedicated lock object:
    //   - private:  no outside code can acquire this lock (never lock(this) or lock("string"))
    //   - readonly: the lock reference can never be swapped out
    //   - Lock:     dedicated .NET 9+/10 lock type (lower overhead than Monitor on 'object')
    private readonly Lock _balanceLock = new();
    private decimal _balance;

    public decimal Balance
    {
        get
        {
            lock (_balanceLock)
            {
                return _balance;
            }
        }

    }

    // ❌ RACE CONDITION: "read, add, write back" is three separate steps.
    //    Two tasks can read the same old balance and overwrite each other's deposit.
    public void DepositUnsafe(decimal amount)
    {
        decimal current = _balance;     // 1. read
        Thread.SpinWait(20);            //    (tiny CPU spin so the race shows up reliably in class)
        _balance = current + amount;    // 2. add + 3. write back
    }

    // ✅ THREAD-SAFE: lock (_balanceLock) compiles to _balanceLock.EnterScope() in .NET 9+/10.
    public void Deposit(decimal amount)
    {
        lock (_balanceLock)
        {
            Console.WriteLine("Deposit " + amount);
            decimal current = _balance;
            Thread.SpinWait(20);
            _balance = current + amount;
        }
    }
    public void Withdraw(decimal amount)
    {
        lock (_balanceLock)
        {
            Console.WriteLine("Withdraw " + amount);
            decimal current = _balance;
            Thread.SpinWait(20);
            _balance = current - amount;
        }
    }
}
