namespace ManagingThreadsDemo;

/// <summary>
/// Section 10-3: Managing Threads
///   1. Join with a timeout, and background vs. foreground threads
///   2. Thread.Abort() no longer exists in .NET 10
///   3. The replacement: cooperative cancellation with CancellationToken
/// </summary>
class Program
{
    static void Main()
    {
        Console.WriteLine("=== Module 10, Section 10-3: Managing Threads ===\n");

        DemoJoinWithTimeoutAndBackgroundThreads();
        DemoAbortIsGone();
        DemoCooperativeCancellation();

        Console.WriteLine("Section 10-3 demo complete.");
    }

    // 1. Join(timeout) waits only as long as you allow.
    //    IsBackground = true means the thread will NOT keep the app alive when Main ends.
    static void DemoJoinWithTimeoutAndBackgroundThreads()
    {
        Console.WriteLine("--- 1. Join with a timeout + background threads ---");

        Thread slowWorker = new Thread(() => Thread.Sleep(5_000))   // pretend this is 5 seconds of work
        {
            Name = "SlowWorker",
            IsBackground = true
        };
        slowWorker.Start();

        bool finished = slowWorker.Join(TimeSpan.FromMilliseconds(300));
        Console.WriteLine($"  Join(300 ms) returned {finished}: the worker is still running.");
        Console.WriteLine("  Because IsBackground = true, it won't stop the app from exiting.");
        Console.WriteLine("  (A foreground thread — the default — would keep the process alive until it finished.)\n");
    }

    // 2. Thread.Abort() used to kill a thread from the outside. That could stop it halfway through
    //    an update or while it held a lock, so .NET Core / .NET 5+ removed it.
    static void DemoAbortIsGone()
    {
        Console.WriteLine("--- 2. Thread.Abort() is gone ---");

        Thread worker = new Thread(() => Thread.Sleep(1_000)) { IsBackground = true };
        worker.Start();

        try
        {
#pragma warning disable SYSLIB0006 // Thread.Abort is obsolete — called here on purpose to show what happens
            worker.Abort();
#pragma warning restore SYSLIB0006
        }
        catch (PlatformNotSupportedException ex)
        {
            Console.WriteLine($"  worker.Abort() threw {ex.GetType().Name}:");
            Console.WriteLine($"  \"{ex.Message}\"\n");
        }
    }

    // 3. The modern way to stop work: ask it to stop, and let it stop at a safe point.
    static void DemoCooperativeCancellation()
    {
        Console.WriteLine("--- 3. Cooperative cancellation with CancellationToken ---");

        using CancellationTokenSource cts = new CancellationTokenSource();
        CancellationToken token = cts.Token;

        Thread worker = new Thread(() =>
        {
            int filesCopied = 0;
            while (!token.IsCancellationRequested)   // check at a safe point in each loop
            {
                filesCopied++;
                Console.WriteLine($"  [Worker] Copied file {filesCopied}");
                Thread.Sleep(150);
            }
            Console.WriteLine($"  [Worker] Cancel requested — stopping cleanly after {filesCopied} files.");
        });

        worker.Start();
        Thread.Sleep(500);          // let it run for a moment

        Console.WriteLine("  [Main] Requesting cancellation...");
        cts.Cancel();               // only sets a flag — the worker decides when to stop
        worker.Join();

        Console.WriteLine("  [Main] Worker stopped. No half-finished work, no orphaned locks.\n");
    }
}
