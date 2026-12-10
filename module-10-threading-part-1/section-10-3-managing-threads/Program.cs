namespace ManagingThreadsDemo;

/// <summary>
/// Section 10-3: Managing Concurrent Work (.NET 10 Modern Style)
///   1. Non-blocking timeouts with Task.WaitAsync (replaces Thread.Join(timeout))
///   2. Cooperative cancellation with CancellationToken (replaces removed Thread.Abort())
///   3. Built-in automatic timeout cancellation with CancellationTokenSource(TimeSpan)
/// </summary>
class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Module 10, Section 10-3: Managing Tasks & Cancellation (.NET 10) ===\n");

        //await DemoWaitWithTimeoutAsync();
        await DemoCooperativeCancellationAsync();
        //await DemoAutomaticTimeoutCancellationAsync();

        Console.WriteLine("Section 10-3 demo complete.");
    }

    // 1. Wait only as long as you allow without blocking a thread (replaces thread.Join(timeout)).
    //    ThreadPool tasks run on background threads, so they never prevent the process from exiting.
    static async Task DemoWaitWithTimeoutAsync()
    {
        Console.WriteLine("--- 1. Waiting with a timeout (Task.WaitAsync) ---");

        Task slowWork = Task.Delay(TimeSpan.FromSeconds(5)); // pretend this is a 5-second I/O call

        try
        {
            await slowWork.WaitAsync(TimeSpan.FromMilliseconds(300));
            Console.WriteLine("  Work finished within 300 ms.");
        }
        catch (TimeoutException)
        {
            Console.WriteLine("  Timed out after 300 ms — caller moved on without blocking a thread.");
            Console.WriteLine("  (Tip: WaitAsync stops waiting, but does NOT cancel the underlying work. Use a CancellationToken for that!)\n");
        }
    }


    // 2. Cooperative cancellation with CancellationToken (replaces Thread.Abort(), which throws
    //    PlatformNotSupportedException on .NET Core / .NET 5–10).
    static async Task DemoCooperativeCancellationAsync()
    {
        Console.WriteLine("--- 2. Cooperative cancellation with CancellationToken ---");

        using CancellationTokenSource cts = new CancellationTokenSource();

        Task copyTask = CopyFilesAsync(cts.Token);

        await Task.Delay(500); // let it copy a few files
        Console.WriteLine("  [Main]   Requesting cancellation...");
        await cts.CancelAsync(); // signals the token — the worker stops at the next safe point

        try
        {
            await copyTask;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("  [Main]   CopyFilesAsync stopped cleanly. No half-finished work, no orphaned locks.\n");
        }
    }

    static async Task CopyFilesAsync(CancellationToken token)
    {
        int filesCopied = 0;
        while (true)
        {
            token.ThrowIfCancellationRequested(); // safe stopping point
            filesCopied++;
            Console.WriteLine($"  [Worker] Copied file {filesCopied}");
            await Task.Delay(150, token); // passes token so the delay itself cancels immediately
        }
    }

    // 3. CancellationTokenSource can cancel automatically after a deadline — no manual timers needed.
    static async Task DemoAutomaticTimeoutCancellationAsync()
    {
        Console.WriteLine("--- 3. Automatic timeout cancellation (CancellationTokenSource with TimeSpan) ---");

        using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(400));

        try
        {
            await ProcessBatchAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("  [Main]   Deadline reached (400 ms) — batch was automatically cancelled.\n");
        }
    }

    static async Task ProcessBatchAsync(CancellationToken token)
    {
        for (int i = 1; i <= 10; i++)
        {
            token.ThrowIfCancellationRequested();
            Console.WriteLine($"  [Batch]  Processing item {i}/10...");
            await Task.Delay(120, token);
        }
    }
}
