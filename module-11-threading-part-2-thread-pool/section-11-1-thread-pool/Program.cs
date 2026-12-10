namespace ThreadPoolDemo;

/// <summary>
/// Section 11-1: Using the .NET Thread Pool
///   1. ThreadPool.QueueUserWorkItem — the raw API (no result, no easy way to wait)
///   2. Task.Run — the modern way to use the same pool
/// </summary>
class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Module 11, Section 11-1: Using the .NET Thread Pool ===\n");

        DemoQueueUserWorkItem();
        await DemoTaskRun();

        Console.WriteLine("Section 11-1 demo complete.");
    }

    // 1. The raw thread-pool API. It works, but notice how much is missing.
    static void DemoQueueUserWorkItem()
    {
        Console.WriteLine("--- 1. ThreadPool.QueueUserWorkItem (the raw API) ---");

        // QueueUserWorkItem gives us nothing to wait on, so we need our own "all done" signal.
        using CountdownEvent allDone = new CountdownEvent(3);

        for (int i = 1; i <= 3; i++)
        {
            int orderId = i;
            ThreadPool.QueueUserWorkItem(_ =>
            {
                ProcessOrder(orderId);      // the return value is thrown away — no way to get it back
                allDone.Signal();
            });
        }

        allDone.Wait();
        Console.WriteLine("  Needed a CountdownEvent just to know when the work finished,");
        Console.WriteLine("  and there was no way to get the results back.\n");
    }

    // 2. Task.Run uses the same thread pool, and gives you a Task to await and a result.
    static async Task DemoTaskRun()
    {
        Console.WriteLine("--- 2. Task.Run (the modern way to use the pool) ---");

        Task<string> order1 = Task.Run(() => ProcessOrder(1));
        Task<string> order2 = Task.Run(() => ProcessOrder(2));
        Task<string> order3 = Task.Run(() => ProcessOrder(3));

        string[] results = await Task.WhenAll(order1, order2, order3);

        Console.WriteLine($"  Results: {string.Join(", ", results)}");
        Console.WriteLine("  Same pool threads — but now we can await the work and get results back.\n");
    }

    static string ProcessOrder(int orderId)
    {
        Thread current = Thread.CurrentThread;
        Console.WriteLine($"  Order {orderId} on thread #{current.ManagedThreadId,-3} " +
                          $"pool thread: {current.IsThreadPoolThread}   background: {current.IsBackground}");
        Thread.Sleep(100);
        return $"Order {orderId} shipped";
    }
}
