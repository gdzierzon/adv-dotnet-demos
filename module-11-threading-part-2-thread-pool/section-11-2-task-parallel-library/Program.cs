using System.Diagnostics;

namespace TaskParallelLibraryDemo;

/// <summary>
/// Section 11-2: Using the Task Parallel Library
///   1. Task.Run + Task&lt;T&gt; + await
///   2. Task.WhenAll: run several tasks at once and collect all the results
///   3. Task.WhenAny: the first one to finish wins (and timeouts)
///   4. ContinueWith (Student Guide / labs) vs. await
///   5. Task.FromResult: a ready-made result for mocks and tests
///   6. TaskCreationOptions.LongRunning: a dedicated thread for a long blocking loop
/// </summary>
class Program
{
    static async Task Main()   // 'async Task Main' lets us use await in a console app
    {
        Console.WriteLine("=== Module 11, Section 11-2: Using the Task Parallel Library ===\n");

        await DemoTaskRunAndAwait();
        await DemoWhenAll();
        await DemoWhenAny();
        await DemoContinueWithVsAwait();
        await DemoTaskFromResult();
        DemoLongRunning();

        Console.WriteLine("Section 11-2 demo complete.");
    }

    // 1. Task.Run starts work on the thread pool. Task<T> carries the result. await gets it.
    static async Task DemoTaskRunAndAwait()
    {
        Console.WriteLine("--- 1. Task.Run + Task<T> + await ---");

        // Both calculations start right away and run at the same time.
        Task<decimal> northTask = Task.Run(() => CalculateRegionSales("North"));
        Task<decimal> southTask = Task.Run(() => CalculateRegionSales("South"));

        // await waits for each result WITHOUT blocking the current thread.
        // (The Student Guide uses Task.Factory.StartNew and .Result — that blocks. Prefer Task.Run + await.)
        decimal total = await northTask + await southTask;

        Console.WriteLine($"  Total sales: {total:C}\n");
    }

    // 2. Task.WhenAll: start everything, then wait for all of it. Results come back in the same order.
    static async Task DemoWhenAll()
    {
        Console.WriteLine("--- 2. Task.WhenAll ---");

        string[] regions = { "North", "South", "East", "West" };
        Stopwatch sw = Stopwatch.StartNew();

        List<Task<decimal>> tasks = new List<Task<decimal>>();
        foreach (string region in regions)
        {
            tasks.Add(Task.Run(() => CalculateRegionSales(region)));
        }

        decimal[] sales = await Task.WhenAll(tasks);

        Console.WriteLine($"  4 regions x ~300 ms each, finished in {sw.ElapsedMilliseconds} ms (they ran at the same time).");
        Console.WriteLine($"  Results: {string.Join(", ", sales.Select(s => s.ToString("C0")))}\n");
    }

    // 3. Task.WhenAny returns the task that finished first.
    static async Task DemoWhenAny()
    {
        Console.WriteLine("--- 3. Task.WhenAny (first one wins) ---");

        Task<string> warehouseA = Task.Run(() => CheckStock("Warehouse A", delayMs: 400));
        Task<string> warehouseB = Task.Run(() => CheckStock("Warehouse B", delayMs: 150));
        Task<string> warehouseC = Task.Run(() => CheckStock("Warehouse C", delayMs: 300));

        Task<string> fastest = await Task.WhenAny(warehouseA, warehouseB, warehouseC);
        Console.WriteLine($"  First answer: {await fastest}");

        // Timeouts: WaitAsync throws TimeoutException if the task takes too long.
        try
        {
            await Task.Run(() => CheckStock("Slow Warehouse", delayMs: 2_000))
                      .WaitAsync(TimeSpan.FromMilliseconds(250));
        }
        catch (TimeoutException)
        {
            Console.WriteLine("  Slow Warehouse didn't answer within 250 ms — TimeoutException.\n");
        }
    }

    // 4. ContinueWith says "when this finishes, run that". await does the same thing, more readably.
    static async Task DemoContinueWithVsAwait()
    {
        Console.WriteLine("--- 4. ContinueWith vs. await ---");

        // OLD (Student Guide and labs): chain a continuation, then block until the chain is done.
        Task chain = Task.Run(() => ReserveStock("Order 42"))
                         .ContinueWith(previous => ChargeCustomer("Order 42"));
        chain.Wait();

        // MODERN: the same steps, written top to bottom. If ReserveStock throws, ChargeCustomer never runs.
        // (With ContinueWith, the continuation runs even if the first task failed — unless you pass options.)
        await Task.Run(() => ReserveStock("Order 43"));
        await Task.Run(() => ChargeCustomer("Order 43"));
        Console.WriteLine();
    }

    // 5. Task.FromResult creates a task that has ALREADY finished. Great for mocks and tests.
    static async Task DemoTaskFromResult()
    {
        Console.WriteLine("--- 5. Task.FromResult for mocks and tests ---");

        IExchangeRateService rates = new MockExchangeRateService();   // a stand-in for a real web service
        decimal usdToEur = await rates.GetRateAsync("USD/EUR");

        Console.WriteLine($"  Mock USD/EUR rate: {usdToEur}");
        Console.WriteLine("  The mock returns instantly: Task.FromResult runs nothing in the background.");
        Console.WriteLine("  (It's not a performance trick — 'await Task.FromResult(x)' is just a slower way to write x.)\n");
    }

    // 6. LongRunning asks for a dedicated thread instead of borrowing one from the pool.
    //    Use it for a long, BLOCKING loop that would otherwise tie up a pool thread for minutes.
    static void DemoLongRunning()
    {
        Console.WriteLine("--- 6. TaskCreationOptions.LongRunning ---");

        Task monitor = Task.Factory.StartNew(() =>
        {
            Console.WriteLine($"  Pool thread? {Thread.CurrentThread.IsThreadPoolThread} — this task got its own dedicated thread.");
        }, TaskCreationOptions.LongRunning);

        monitor.Wait();
        Console.WriteLine("  (Task.Factory.StartNew is only needed for options like this. Otherwise use Task.Run.)\n");
    }

    // ─── Simulated work ───────────────────────────────────────────────────────

    static decimal CalculateRegionSales(string region)
    {
        Thread.Sleep(300);                                  // pretend this is a heavy calculation
        return region.Length * 10_000m;
    }

    static string CheckStock(string warehouse, int delayMs)
    {
        Thread.Sleep(delayMs);
        return $"{warehouse}: 12 in stock";
    }

    static void ReserveStock(string order) => Console.WriteLine($"  {order}: stock reserved");

    static void ChargeCustomer(string order) => Console.WriteLine($"  {order}: customer charged");
}
