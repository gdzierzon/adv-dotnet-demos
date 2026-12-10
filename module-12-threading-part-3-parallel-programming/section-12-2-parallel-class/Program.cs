namespace ParallelClassDemo;

/// <summary>
/// Section 12-2: Working with the Parallel Class (.NET 10 Modern Style)
///   1. Parallel.For — CPU-bound iterations run across cores in any order
///   2. Parallel.ForEach + ParallelOptions — cap worker count (MaxDegreeOfParallelism)
///   3. Combining results safely: race vs. Interlocked vs. thread-local subtotals
///   4. Stopping early with ParallelLoopState.Break()
///   5. Parallel.Invoke — run distinct CPU-bound methods concurrently
///   6. Parallel.ForEachAsync (.NET 6–10) — bounded concurrency for async I/O work
/// </summary>
class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Module 12, Section 12-2: Parallel Class & Parallel.ForEachAsync (.NET 10) ===\n");
        Console.WriteLine($"CPU cores on this machine: {Environment.ProcessorCount}\n");

        DemoParallelFor();
        DemoParallelForEachWithOptions();
        DemoCombiningResults();
        DemoBreak();
        DemoParallelInvoke();
        await DemoParallelForEachAsync();

        Console.WriteLine("Section 12-2 demo complete.");
    }

    // 1. Same bounds as a for loop (upper bound is EXCLUSIVE), executed across multiple cores.
    static void DemoParallelFor()
    {
        Console.WriteLine("--- 1. Parallel.For ---");

        Parallel.For(1, 9, i =>
        {
            Console.WriteLine($"  {i} squared = {i * i,2}   (thread #{Environment.CurrentManagedThreadId})");
        });

        Console.WriteLine("  Notice the order: iterations run concurrently, so they finish in any order.\n");
    }

    // 2. ParallelOptions caps how many CPU workers run at once (and accepts a CancellationToken).
    static void DemoParallelForEachWithOptions()
    {
        Console.WriteLine("--- 2. Parallel.ForEach + ParallelOptions (CPU work) ---");

        Invoice[] invoices =
        [
            new("INV-1001", 120.00m, 0.0825m),
            new("INV-1002", 450.50m, 0.0700m),
            new("INV-1003", 89.99m, 0.0650m),
            new("INV-1004", 1250.00m, 0.0825m),
            new("INV-1005", 310.25m, 0.0500m),
            new("INV-1006", 75.00m, 0.0825m),
        ];

        ParallelOptions options = new ParallelOptions { MaxDegreeOfParallelism = 2 };

        Parallel.ForEach(invoices, options, invoice =>
        {
            SimulateCpuWork(500_000);
            decimal total = Math.Round(invoice.Subtotal * (1 + invoice.TaxRate), 2);
            Console.WriteLine($"  {invoice.Number}: {invoice.Subtotal,9:C} -> {total,9:C}   (thread #{Environment.CurrentManagedThreadId})");
        });

        Console.WriteLine("  At most 2 workers ran at once because MaxDegreeOfParallelism = 2.\n");
    }

    // 3. The most common parallel bug: updating a shared variable from the loop body.
    static void DemoCombiningResults()
    {
        Console.WriteLine("--- 3. Combining results safely ---");

        long[] sales = Enumerable.Range(1, 1_000_000).Select(i => (long)i).ToArray();
        long expected = sales.Sum();

        // ❌ Race: concurrent += loses updates.
        long raceTotal = 0;
        Parallel.For(0, sales.Length, i => raceTotal += sales[i]);

        // ✅ Interlocked.Add: atomic and simple.
        long interlockedTotal = 0;
        Parallel.For(0, sales.Length, i => Interlocked.Add(ref interlockedTotal, sales[i]));

        // ✅ Thread-local subtotals: zero contention inside the loop; combined once per worker at the end.
        long localTotal = 0;
        Parallel.For(0, sales.Length,
            () => 0L,
            (i, _, subtotal) => subtotal + sales[i],
            subtotal => Interlocked.Add(ref localTotal, subtotal));

        Console.WriteLine($"  Expected:               {expected:N0}");
        Console.WriteLine($"  total += x (race):      {raceTotal:N0}");
        Console.WriteLine($"  Interlocked.Add:        {interlockedTotal:N0}");
        Console.WriteLine($"  Thread-local subtotals: {localTotal:N0}\n");
    }

    // 4. Break() stops the loop while guaranteeing every iteration BEFORE the break index completes.
    static void DemoBreak()
    {
        Console.WriteLine("--- 4. Stopping early with Break() ---");

        double[] readings = Enumerable.Range(0, 1_000).Select(i => i == 600 ? -1.0 : 20.0).ToArray();

        ParallelLoopResult result = Parallel.For(0, readings.Length, (i, loopState) =>
        {
            if (readings[i] < 0)
            {
                loopState.Break();
            }
        });

        Console.WriteLine($"  Loop completed normally?    {result.IsCompleted}");
        Console.WriteLine($"  First bad reading at index: {result.LowestBreakIteration}\n");
    }

    // 5. Parallel.Invoke runs distinct CPU-bound methods concurrently across cores.
    //    (For async I/O methods, use Task.WhenAll instead.)
    static void DemoParallelInvoke()
    {
        Console.WriteLine("--- 5. Parallel.Invoke (distinct CPU-bound methods) ---");

        Parallel.Invoke(
            () => BuildCpuReport("Sales"),
            () => BuildCpuReport("Inventory"),
            () => BuildCpuReport("Payroll"));

        Console.WriteLine("  All three CPU reports finished concurrently.\n");
    }

    static void BuildCpuReport(string name)
    {
        SimulateCpuWork(1_500_000);
        Console.WriteLine($"  {name,-10} report built on thread #{Environment.CurrentManagedThreadId}");
    }

    // 6. For async I/O work (downloads, API calls, DB queries), ALWAYS use Parallel.ForEachAsync.
    //    (Never pass an 'async' lambda to Parallel.ForEach — it becomes 'async void' and returns early!)
    static async Task DemoParallelForEachAsync()
    {
        Console.WriteLine("--- 6. Parallel.ForEachAsync (.NET 6–10): bounded async I/O ---");

        string[] files = ["jan.csv", "feb.csv", "mar.csv", "apr.csv", "may.csv", "jun.csv"];
        using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

        ParallelOptions options = new ParallelOptions
        {
            MaxDegreeOfParallelism = 3,
            CancellationToken = cts.Token
        };

        await Parallel.ForEachAsync(files, options, async (file, token) =>
        {
            Console.WriteLine($"  Downloading {file}...");
            await Task.Delay(250, token); // stands in for: await httpClient.GetStringAsync(url, token)
            Console.WriteLine($"  Downloaded  {file}");
        });

        Console.WriteLine($"  Parallel.ForEachAsync finished ALL {files.Length} downloads (max 3 at a time).\n");
    }

    static void SimulateCpuWork(int iterations)
    {
        double acc = 0;
        for (int i = 1; i <= iterations; i++) acc += Math.Sqrt(i);
        _ = acc;
    }
}
