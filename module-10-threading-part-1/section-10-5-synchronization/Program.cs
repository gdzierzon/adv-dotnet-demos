namespace SynchronizationDemo;

/// <summary>
/// Section 10-5: Synchronization
///   1. Race condition vs. lock
///   2. Interlocked: thread-safe counters without a lock
///   3. Monitor.TryEnter: a lock with a timeout
///   4. Sharing a StreamWriter between threads with lock
///   5. SemaphoreSlim: let at most N threads in at once
///   6. Named Mutex: coordinating separate processes (single-instance app)
/// </summary>
class Program
{
    static void Main()
    {
        Console.WriteLine("=== Module 10, Section 10-5: Synchronization ===\n");

        DemoRaceConditionVsLock();
        DemoInterlocked();
        DemoMonitorTryEnter();
        DemoSharedStreamWriter();
        DemoSemaphoreSlim();
        DemoNamedMutex();

        Console.WriteLine("Section 10-5 demo complete.");
    }

    // 1. Two accounts, the same 40,000 deposits of $1 from 4 threads. Only the locked one is correct.
    static void DemoRaceConditionVsLock()
    {
        Console.WriteLine("--- 1. Race condition vs. lock ---");

        BankAccount unsafeAccount = new BankAccount();
        BankAccount safeAccount = new BankAccount();

        RunOnThreads(threadCount: 4, timesEach: 10_000, () => unsafeAccount.DepositUnsafe(1));
        RunOnThreads(threadCount: 4, timesEach: 10_000, () => safeAccount.Deposit(1));

        Console.WriteLine("  Expected balance:   $40,000");
        Console.WriteLine($"  Without a lock:     {unsafeAccount.Balance:C0}   <- deposits were lost!");
        Console.WriteLine($"  With lock:          {safeAccount.Balance:C0}\n");
    }

    // 2. For a single number, Interlocked is simpler and faster than a lock.
    static void DemoInterlocked()
    {
        Console.WriteLine("--- 2. Interlocked counters ---");

        int unsafeCount = 0;
        int safeCount = 0;

        RunOnThreads(threadCount: 4, timesEach: 100_000, () =>
        {
            unsafeCount++;                          // ❌ read + add + write: not atomic
            Interlocked.Increment(ref safeCount);   // ✅ one atomic operation
        });

        Console.WriteLine("  Expected count:          400,000");
        Console.WriteLine($"  count++:                 {unsafeCount:N0}");
        Console.WriteLine($"  Interlocked.Increment:   {safeCount:N0}\n");
    }

    // 3. lock waits forever. Monitor.TryEnter lets you give up after a timeout.
    static void DemoMonitorTryEnter()
    {
        Console.WriteLine("--- 3. Monitor.TryEnter with a timeout ---");

        object printerLock = new object();

        lock (printerLock)                          // the main thread is "using the printer"
        {
            Thread impatientUser = new Thread(() =>
            {
                if (Monitor.TryEnter(printerLock, TimeSpan.FromMilliseconds(200)))
                {
                    try { Console.WriteLine("  [User] Got the printer."); }
                    finally { Monitor.Exit(printerLock); }
                }
                else
                {
                    Console.WriteLine("  [User] Printer still busy after 200 ms — giving up instead of waiting forever.");
                }
            });

            impatientUser.Start();
            impatientUser.Join();
        }

        Console.WriteLine("  (Plain 'lock' compiles to Monitor.Enter/Exit for you — TryEnter is the one Monitor method worth knowing.)\n");
    }

    // 4. A StreamWriter is not thread-safe. Lock around every write so lines never get mixed together.
    static void DemoSharedStreamWriter()
    {
        Console.WriteLine("--- 4. Sharing a StreamWriter with lock ---");

        string path = Path.Combine(Path.GetTempPath(), "teller-log.txt");
        object fileLock = new object();

        using (StreamWriter log = new StreamWriter(path))
        {
            RunOnThreads(threadCount: 3, timesEach: 5, () =>
            {
                string line = $"Teller on thread #{Environment.CurrentManagedThreadId} recorded a deposit";
                lock (fileLock)
                {
                    log.WriteLine(line);
                }
            });
        }

        string[] lines = File.ReadAllLines(path);
        Console.WriteLine($"  3 threads x 5 writes = {lines.Length} complete lines in {Path.GetFileName(path)}");
        Console.WriteLine($"  First line: \"{lines[0]}\"\n");
        File.Delete(path);
    }

    // 5. SemaphoreSlim(2) works like a lock that lets up to 2 threads in at the same time.
    static void DemoSemaphoreSlim()
    {
        Console.WriteLine("--- 5. SemaphoreSlim: at most 2 database connections at once ---");

        using SemaphoreSlim connectionPool = new SemaphoreSlim(initialCount: 2);

        Thread[] clients = new Thread[5];
        for (int i = 0; i < clients.Length; i++)
        {
            int clientId = i + 1;
            clients[i] = new Thread(() =>
            {
                connectionPool.Wait();              // wait for a free slot
                try
                {
                    Console.WriteLine($"  Client {clientId} connected    (free slots now: {connectionPool.CurrentCount})");
                    Thread.Sleep(200);              // use the connection
                }
                finally
                {
                    Console.WriteLine($"  Client {clientId} disconnected");
                    connectionPool.Release();       // always give the slot back
                }
            });
            clients[i].Start();
        }

        foreach (Thread client in clients)
        {
            client.Join();
        }

        Console.WriteLine("  Never more than 2 clients connected at the same time.");
        Console.WriteLine("  (SemaphoreSlim also has WaitAsync() for async code — see Module 11.)\n");
    }

    // 6. A named Mutex is visible to every process on the machine.
    //    Classic use: allow only one copy of an app to run.
    static void DemoNamedMutex()
    {
        Console.WriteLine("--- 6. Named Mutex: one instance of the app at a time ---");

        using Mutex mutex = new Mutex(initiallyOwned: true, name: "AdvDotNet.SynchronizationDemo", out bool createdNew);

        if (createdNew)
        {
            Console.WriteLine("  This is the first copy running. (Start a second copy while this one waits to see the other message.)");
            Console.WriteLine("  Press Enter to release the mutex and exit...");
            Console.ReadLine();
            mutex.ReleaseMutex();
        }
        else
        {
            Console.WriteLine("  Another copy of this demo is already running — exiting.");
        }

        Console.WriteLine("  (Inside one process, use lock or SemaphoreSlim instead: a Mutex is much slower.)\n");
    }

    // Helper: start several threads that each run 'work' many times, then wait for all of them.
    static void RunOnThreads(int threadCount, int timesEach, Action work)
    {
        Thread[] threads = new Thread[threadCount];
        for (int t = 0; t < threadCount; t++)
        {
            threads[t] = new Thread(() =>
            {
                for (int i = 0; i < timesEach; i++)
                {
                    work();
                }
            });
            threads[t].Start();
        }

        foreach (Thread thread in threads)
        {
            thread.Join();
        }
    }
}
