namespace ThreadPoolDemo;

/// <summary>
/// Section 11-1: Using the .NET Thread Pool (.NET 10 Modern Style)
///   1. Task.Run + Task.WhenAll — run concurrent work on the ThreadPool and await typed results
///   2. Thread reuse — many tasks share a small pool of background worker threads
///   3. Task.WhenEach (.NET 9+/10) — process results as each task completes
/// </summary>
class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Module 11, Section 11-1: Using the .NET Thread Pool (.NET 10) ===\n");

        await DemoTaskRunOnThreadPoolAsync();
        await DemoThreadReuseAsync();
        await DemoWhenEachAsync();

        Console.WriteLine("Section 11-1 demo complete.");
    }

    // 1. Task.Run queues work onto the .NET ThreadPool, returns a Task<T> you can await,
    //    and gives you typed results and automatic exception propagation.
    static async Task DemoTaskRunOnThreadPoolAsync()
    {
        Console.WriteLine("--- 1. Task.Run + Task.WhenAll on the ThreadPool ---");

        Task<string> order1 = Task.Run(() => ProcessOrderAsync(1, delayMs: 120));
        Task<string> order2 = Task.Run(() => ProcessOrderAsync(2, delayMs: 80));
        Task<string> order3 = Task.Run(() => ProcessOrderAsync(3, delayMs: 150));

        string[] results = await Task.WhenAll(order1, order2, order3);

        Console.WriteLine($"  Results (in original order): {string.Join(", ", results)}\n");
    }

    // 2. The ThreadPool reuses a small set of worker threads across many tasks
    //    instead of paying OS thread creation cost for every unit of work.
    static async Task DemoThreadReuseAsync()
    {
        Console.WriteLine("--- 2. ThreadPool thread reuse ---");

        Task<int>[] jobs = Enumerable.Range(1, 12)
            .Select(i => Task.Run(() =>
            {
                // Brief CPU work on a pooled thread
                double acc = 0;
                for (int k = 1; k <= 50_000; k++) acc += Math.Sqrt(k + i);
                return Environment.CurrentManagedThreadId;
            }))
            .ToArray();

        int[] threadIds = await Task.WhenAll(jobs);
        int distinctThreads = threadIds.Distinct().Count();

        Console.WriteLine($"  12 concurrent tasks ran using only {distinctThreads} distinct ThreadPool thread(s): " +
                          $"{string.Join(", ", threadIds.Distinct().Order().Select(id => $"#{id}"))}\n");
    }

    // 3. Task.WhenEach (.NET 9+/10) lets you handle results as soon as each task finishes,
    //    rather than waiting for the slowest task before processing any result.
    static async Task DemoWhenEachAsync()
    {
        Console.WriteLine("--- 3. Task.WhenEach (.NET 9+/10): process results in completion order ---");

        Task<string>[] orders =
        [
            Task.Run(() => ProcessOrderAsync(101, delayMs: 250)),
            Task.Run(() => ProcessOrderAsync(102, delayMs: 60)),
            Task.Run(() => ProcessOrderAsync(103, delayMs: 140)),
        ];

        await foreach (Task<string> completed in Task.WhenEach(orders))
        {
            Console.WriteLine($"  Finished -> {await completed}");
        }

        Console.WriteLine();
    }

    static async Task<string> ProcessOrderAsync(int orderId, int delayMs)
    {
        Thread current = Thread.CurrentThread;
        Console.WriteLine($"  Order {orderId,-3} started on thread #{current.ManagedThreadId,-3} " +
                          $"(pool: {current.IsThreadPoolThread}, background: {current.IsBackground})");
        await Task.Delay(delayMs); // non-blocking wait (replaces Thread.Sleep)
        return $"Order {orderId} shipped";
    }
}
