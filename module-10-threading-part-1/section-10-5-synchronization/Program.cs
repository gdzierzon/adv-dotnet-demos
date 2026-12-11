namespace SynchronizationDemo;

/// <summary>
/// Section 10-5: Synchronization (.NET 10 Modern Style)
///   1. Race condition vs. System.Threading.Lock (.NET 9+/10)
///   2. Interlocked: lock-free atomic counters
///   3. Lock.TryEnter: acquiring a lock with a timeout (replaces Monitor.TryEnter)
///   4. Async-safe file writing with SemaphoreSlim(1, 1) (since you cannot 'await' inside 'lock')
///   5. Throttling concurrency with SemaphoreSlim(2, 2) + WaitAsync (replaces blocking Mutex arrays)
///   6. Named Mutex: cross-process single-instance guard (still current in .NET 10)
/// </summary>
class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Module 10, Section 10-5: Synchronization (.NET 10) ===\n");

        await DemoRaceConditionVsLockAsync();
        await DemoInterlockedAsync();
        await DemoLockTryEnterAsync();
        await DemoAsyncFileLockWithSemaphoreSlimAsync();
        await DemoThrottlingWithSemaphoreSlimAsync();
        // DemoNamedMutex(); // used for cross process resource locking

        Console.WriteLine("Section 10-5 demo complete.");
    }

    // 1. Four concurrent tasks each make 10,000 deposits of $1. Only the locked account is accurate.
    static async Task DemoRaceConditionVsLockAsync()
    {
        Console.WriteLine("--- 1. Race condition vs. System.Threading.Lock (.NET 9+/10) ---");

        BankAccount unsafeAccount = new BankAccount();
        BankAccount safeAccount = new BankAccount();

        await Task.Run(() =>
        {
            safeAccount.Deposit(1000);
            safeAccount.Withdraw(50);
        });

        await Task.Run(() =>
        {
            safeAccount.Withdraw(100);
            safeAccount.Deposit(200);
        });

        // await RunConcurrentlyAsync(workerCount: 4, timesEach: 10_000, () => unsafeAccount.DepositUnsafe(1));
        // await RunConcurrentlyAsync(workerCount: 4, timesEach: 10_000, () => safeAccount.Deposit(1));
        //
        // Console.WriteLine("  Expected balance:   $40,000");
        // Console.WriteLine($"  Without a lock:     {unsafeAccount.Balance:C0}   <- deposits were lost!");
        // Console.WriteLine($"  With Lock:          {safeAccount.Balance:C0}\n");
    }

    // 2. For a single counter or flag, Interlocked is simpler and faster than a lock.
    static async Task  DemoInterlockedAsync()
    {
        Console.WriteLine("--- 2. Interlocked atomic counters ---");

        int unsafeCount = 0;
        int safeCount = 0;

        await RunConcurrentlyAsync(workerCount: 4, timesEach: 100_000, () =>
        {
            unsafeCount++;                        // ❌ read + add + write: not atomic
            Interlocked.Increment(ref safeCount); // ✅ single atomic CPU instruction
        });

        Console.WriteLine("  Expected count:          400,000");
        Console.WriteLine($"  count++:                 {unsafeCount:N0}");
        Console.WriteLine($"  Interlocked.Increment:   {Volatile.Read(ref safeCount):N0}\n");
    }

    // 3. 'lock' waits forever. Lock.TryEnter (or Monitor.TryEnter) lets you bail out after a timeout.
    static async Task DemoLockTryEnterAsync()
    {
        Console.WriteLine("--- 3. Lock.TryEnter with a timeout (.NET 9+/10) ---");

        Lock printerLock = new Lock();

        // Hold the lock on a background worker for 500 ms while another task tries with a 200 ms timeout.
        Task holder = Task.Run(() =>
        {
            lock (printerLock)
            {
                Thread.SpinWait(5_000_000); // simulate brief synchronous work while holding the lock
                using ManualResetEventSlim hold = new ManualResetEventSlim(false);
                hold.Wait(TimeSpan.FromMilliseconds(400));
            }
        });

        await Task.Delay(50); // give holder a moment to acquire the lock first

        await Task.Run(() =>
        {
            if (printerLock.TryEnter(TimeSpan.FromMilliseconds(150)))
            {
                try
                {
                    Console.WriteLine("  [User] Got the printer.");
                }
                finally
                {
                    printerLock.Exit();
                }
            }
            else
            {
                Console.WriteLine("  [User] Printer still busy after 150 ms — giving up instead of waiting forever.");
            }
        });

        await holder;
        Console.WriteLine("  (Plain 'lock' is great for fast critical sections; TryEnter lets you set a deadline.)\n");
    }

    // 4. You CANNOT use 'await' inside a 'lock' block (CS1996).
    //    Use SemaphoreSlim(1, 1) with WaitAsync() to protect async I/O like StreamWriter.WriteLineAsync().
    static async Task DemoAsyncFileLockWithSemaphoreSlimAsync()
    {
        Console.WriteLine("--- 4. Async-safe StreamWriter with SemaphoreSlim(1, 1) ---");

        string path = Path.Combine(Path.GetTempPath(), "teller-log.txt");
        using SemaphoreSlim fileGate = new SemaphoreSlim(initialCount: 1, maxCount: 1);

        await using (StreamWriter log = new StreamWriter(path))
        {
            Task[] tellers = Enumerable.Range(1, 3).Select(tellerId => Task.Run(async () =>
            {
                for (int i = 1; i <= 5; i++)
                {
                    string line = $"Teller {tellerId} (thread #{Environment.CurrentManagedThreadId}) recorded deposit #{i}";

                    await fileGate.WaitAsync(); // non-blocking async lock!
                    try
                    {
                        await log.WriteLineAsync(line);
                    }
                    finally
                    {
                        fileGate.Release(); // always release in finally
                    }
                }
            })).ToArray();

            await Task.WhenAll(tellers);
        }

        string[] lines = await File.ReadAllLinesAsync(path);
        Console.WriteLine($"  3 async tellers x 5 writes = {lines.Length} complete lines in {Path.GetFileName(path)}");
        Console.WriteLine($"  First line: \"{lines[0]}\"\n");
        File.Delete(path);
    }

    // 5. SemaphoreSlim(2, 2) throttles concurrent async work without blocking threads.
    static async Task DemoThrottlingWithSemaphoreSlimAsync()
    {
        Console.WriteLine("--- 5. Throttling with SemaphoreSlim(2, 2) + WaitAsync ---");

        using SemaphoreSlim connectionPool = new SemaphoreSlim(initialCount: 2, maxCount: 2);

        Task[] clients = Enumerable.Range(1, 5).Select(async clientId =>
        {
            await connectionPool.WaitAsync(); // waits asynchronously for a free slot (no blocked thread)
            try
            {
                Console.WriteLine($"  Client {clientId} connected    (free slots left: {connectionPool.CurrentCount})");
                await Task.Delay(200);        // simulate async database/API call
            }
            finally
            {
                Console.WriteLine($"  Client {clientId} disconnected");
                connectionPool.Release();     // always give the slot back
            }
        }).ToArray();

        await Task.WhenAll(clients);

        Console.WriteLine("  Never more than 2 clients connected at the same time — and zero threads blocked while waiting.\n");
    }

    // 6. A named Mutex is visible across separate OS processes.
    //    Classic use (still current in .NET 10): allow only one instance of an app to run.
    static void DemoNamedMutex()
    {
        Console.WriteLine("--- 6. Named Mutex: one instance of the app at a time ---");

        using Mutex mutex = new Mutex(initiallyOwned: true, name: "AdvDotNet.SynchronizationDemo", out bool createdNew);

        if (createdNew)
        {
            Console.WriteLine("  This is the first copy running. (Start a second copy while this one waits to see the other message.)");
            if (!Console.IsInputRedirected)
            {
                Console.WriteLine("  Press Enter to release the mutex and exit...");
                Console.ReadLine();
            }
            mutex.ReleaseMutex();
        }
        else
        {
            Console.WriteLine("  Another copy of this demo is already running — exiting.");
        }

        Console.WriteLine("  (Inside one process, prefer Lock or SemaphoreSlim — a Mutex is an OS kernel object and much slower.)\n");
    }

    // Helper: run CPU-bound work across multiple ThreadPool tasks and await all of them.
    static Task RunConcurrentlyAsync(int workerCount, int timesEach, Action work)
    {
        Task[] tasks = Enumerable.Range(0, workerCount).Select(_ => Task.Run(() =>
        {
            for (int i = 0; i < timesEach; i++)
            {
                work();
            }
        })).ToArray();

        return Task.WhenAll(tasks);
    }
}
