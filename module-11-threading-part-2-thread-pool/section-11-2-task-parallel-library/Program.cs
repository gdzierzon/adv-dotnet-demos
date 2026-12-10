using System.Diagnostics;

namespace TaskParallelLibraryDemo;

/// <summary>
/// Section 11-2: Using the Task Parallel Library (.NET 10 Modern Style)
///   1. Task.Run + Task&lt;T&gt; + await (offloading CPU work)
///   2. Task.WhenAll: run several tasks concurrently and collect all results
///   3. Task.WhenAny + WaitAsync: fastest result wins, plus non-blocking timeouts
///   4. Sequential async/await pipelines (replaces ContinueWith + .Wait())
///   5. Task.FromResult: returning an already-completed Task for mocks and tests
///   6. TaskCreationOptions.LongRunning: dedicated thread for a long blocking loop (awaited cleanly)
/// </summary>
class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Module 11, Section 11-2: Task Parallel Library (.NET 10) ===\n");

        await DemoTaskRunAndAwaitAsync();
        await DemoWhenAllAsync();
        await DemoWhenAnyAndTimeoutAsync();
        await DemoAsyncPipelineAsync();
        await DemoTaskFromResultAsync();
        await DemoLongRunningAsync();

        Console.WriteLine("Section 11-2 demo complete.");
    }

    // 1. Task.Run starts CPU-bound work on the ThreadPool. Task<T> carries the result. await retrieves it.
    static async Task DemoTaskRunAndAwaitAsync()
    {
        Console.WriteLine("--- 1. Task.Run + Task<T> + await ---");

        // Both calculations start immediately and run concurrently on the ThreadPool.
        Task<decimal> northTask = Task.Run(() => CalculateRegionSales("North"));
        Task<decimal> southTask = Task.Run(() => CalculateRegionSales("South"));

        decimal total = await northTask + await southTask;

        Console.WriteLine($"  Total sales: {total:C}\n");
    }

    // 2. Task.WhenAll: start all operations concurrently, then await them together.
    //    Results come back in the exact same order as the input tasks.
    static async Task DemoWhenAllAsync()
    {
        Console.WriteLine("--- 2. Task.WhenAll ---");

        string[] regions = ["North", "South", "East", "West"];
        Stopwatch sw = Stopwatch.StartNew();

        Task<decimal>[] tasks = regions
            .Select(region => Task.Run(() => CalculateRegionSales(region)))
            .ToArray();

        decimal[] sales = await Task.WhenAll(tasks);

        Console.WriteLine($"  4 regions calculated concurrently in {sw.ElapsedMilliseconds} ms.");
        Console.WriteLine($"  Results: {string.Join(", ", sales.Select(s => s.ToString("C0")))}\n");
    }

    // 3. Task.WhenAny returns the first task to finish; WaitAsync enforces a non-blocking timeout.
    static async Task DemoWhenAnyAndTimeoutAsync()
    {
        Console.WriteLine("--- 3. Task.WhenAny (fastest wins) + WaitAsync timeout ---");

        Task<string> warehouseA = CheckStockAsync("Warehouse A", delayMs: 350);
        Task<string> warehouseB = CheckStockAsync("Warehouse B", delayMs: 120);
        Task<string> warehouseC = CheckStockAsync("Warehouse C", delayMs: 250);

        Task<string> fastest = await Task.WhenAny(warehouseA, warehouseB, warehouseC);
        Console.WriteLine($"  First answer: {await fastest}");

        try
        {
            await CheckStockAsync("Slow Warehouse", delayMs: 2_000)
                .WaitAsync(TimeSpan.FromMilliseconds(200));
        }
        catch (TimeoutException)
        {
            Console.WriteLine("  Slow Warehouse didn't answer within 200 ms — TimeoutException.\n");
        }
    }

    // 4. Sequential async/await reads top-to-bottom and handles errors naturally
    //    (replaces legacy ContinueWith chains and blocking .Wait() calls).
    static async Task DemoAsyncPipelineAsync()
    {
        Console.WriteLine("--- 4. Async/await pipeline (replaces ContinueWith chains) ---");

        await ReserveStockAsync("Order 43");
        await ChargeCustomerAsync("Order 43");
        Console.WriteLine("  If ReserveStockAsync throws, ChargeCustomerAsync is automatically skipped.\n");
    }

    // 5. Task.FromResult creates an already-completed Task — ideal for mocks and unit tests.
    static async Task DemoTaskFromResultAsync()
    {
        Console.WriteLine("--- 5. Task.FromResult for mocks and tests ---");

        IExchangeRateService rates = new MockExchangeRateService();
        decimal usdToEur = await rates.GetRateAsync("USD/EUR");

        Console.WriteLine($"  Mock USD/EUR rate: {usdToEur}");
        Console.WriteLine("  Returns immediately without scheduling background work.\n");
    }

    // 6. TaskCreationOptions.LongRunning hints to the scheduler to give a dedicated thread
    //    for a long-running blocking loop so it doesn't tie up a ThreadPool thread.
    static async Task DemoLongRunningAsync()
    {
        Console.WriteLine("--- 6. TaskCreationOptions.LongRunning ---");

        await Task.Factory.StartNew(() =>
        {
            Console.WriteLine($"  Pool thread? {Thread.CurrentThread.IsThreadPoolThread} — dedicated thread granted.");
        }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);

        Console.WriteLine("  (Only use Task.Factory.StartNew for special options like LongRunning; otherwise use Task.Run.)\n");
    }

    // ─── Simulated work ───────────────────────────────────────────────────────

    static decimal CalculateRegionSales(string region)
    {
        // Simulate real CPU-bound aggregation work (no Thread.Sleep)
        double work = 0;
        for (int i = 1; i <= 2_000_000; i++) work += Math.Sqrt(i);
        _ = work;
        return region.Length * 10_000m;
    }

    static async Task<string> CheckStockAsync(string warehouse, int delayMs)
    {
        await Task.Delay(delayMs); // non-blocking simulated I/O
        return $"{warehouse}: 12 in stock";
    }

    static async Task ReserveStockAsync(string order)
    {
        await Task.Delay(50);
        Console.WriteLine($"  {order}: stock reserved");
    }

    static async Task ChargeCustomerAsync(string order)
    {
        await Task.Delay(50);
        Console.WriteLine($"  {order}: customer charged");
    }
}
