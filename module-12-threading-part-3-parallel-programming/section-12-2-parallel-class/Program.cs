namespace ParallelClassDemo;

/// <summary>
/// Section 12-2: Working with the Parallel Class
///   1. Parallel.For — iterations run at the same time, in no particular order
///   2. Parallel.ForEach + ParallelOptions (limit the number of workers)
///   3. Combining results safely: race vs. Interlocked vs. thread-local subtotals
///   4. Stopping early with ParallelLoopState.Break()
///   5. Parallel.Invoke — run a few different methods at the same time
///   6. Parallel.ForEachAsync — for async (I/O) work, and the async-lambda trap
/// </summary>
class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Module 12, Section 12-2: Working with the Parallel Class ===\n");
        Console.WriteLine($"CPU cores on this machine: {Environment.ProcessorCount}\n");

        DemoParallelFor();
        DemoParallelForEachWithOptions();
        DemoCombiningResults();
        DemoBreak();
        DemoParallelInvoke();
        await DemoParallelForEachAsync();

        Console.WriteLine("Section 12-2 demo complete.");
    }

    // 1. Same as a for loop (the upper bound is EXCLUSIVE), but iterations run on several threads at once.
    static void DemoParallelFor()
    {
        Console.WriteLine("--- 1. Parallel.For ---");

        Parallel.For(1, 9, i =>
        {
            Console.WriteLine($"  {i} squared = {i * i,2}   (thread #{Environment.CurrentManagedThreadId})");
        });

        Console.WriteLine("  Notice the order: iterations run at the same time, so they finish in any order.\n");
    }

    // 2. ParallelOptions lets you cap how many workers run at once (and pass a CancellationToken).
    static void DemoParallelForEachWithOptions()
    {
        Console.WriteLine("--- 2. Parallel.ForEach + ParallelOptions ---");

        Invoice[] invoices =
        {
            new("INV-1001", 120.00m, 0.0825m),
            new("INV-1002", 450.50m, 0.0700m),
            new("INV-1003", 89.99m, 0.0650m),
            new("INV-1004", 1250.00m, 0.0825m),
            new("INV-1005", 310.25m, 0.0500m),
            new("INV-1006", 75.00m, 0.0825m)
        };

        ParallelOptions options = new ParallelOptions { MaxDegreeOfParallelism = 2 };   // at most 2 at a time

        Parallel.ForEach(invoices, options, invoice =>
        {
            decimal total = Math.Round(invoice.Subtotal * (1 + invoice.TaxRate), 2);
            Console.WriteLine($"  {invoice.Number}: {invoice.Subtotal,9:C} -> {total,9:C}   (thread #{Environment.CurrentManagedThreadId})");
            Thread.Sleep(100);   // pretend each invoice takes a while
        });

        Console.WriteLine("  Only 2 threads were used, because MaxDegreeOfParallelism = 2.\n");
    }

    // 3. The most common parallel bug: updating a shared variable from the loop body.
    static void DemoCombiningResults()
    {
        Console.WriteLine("--- 3. Combining results safely ---");

        long[] sales = Enumerable.Range(1, 1_000_000).Select(i => (long)i).ToArray();
        long expected = sales.Sum();

        // ❌ Race: many threads do "total = total + x" at the same time, and updates get lost.
        long raceTotal = 0;
        Parallel.For(0, sales.Length, i => raceTotal += sales[i]);

        // ✅ Interlocked.Add: correct, simple. Fine when there's little else in the loop body.
        long interlockedTotal = 0;
        Parallel.For(0, sales.Length, i => Interlocked.Add(ref interlockedTotal, sales[i]));

        // ✅ Thread-local subtotals: each worker keeps its OWN subtotal (no sharing at all),
        //    and the subtotals are combined once per worker at the end. Fastest option.
        long localTotal = 0;
        Parallel.For(0, sales.Length,
            () => 0L,                                                 // each worker's subtotal starts at 0
            (i, loopState, subtotal) => subtotal + sales[i],          // add to THIS worker's subtotal
            subtotal => Interlocked.Add(ref localTotal, subtotal));   // combine subtotals at the end

        Console.WriteLine($"  Expected:               {expected:N0}");
        Console.WriteLine($"  total += x (race):      {raceTotal:N0}");
        Console.WriteLine($"  Interlocked.Add:        {interlockedTotal:N0}");
        Console.WriteLine($"  Thread-local subtotals: {localTotal:N0}");
        Console.WriteLine("  (PLINQ can also do it in one line: sales.AsParallel().Sum() — see section 12-3.)\n");
    }

    // 4. Break() stops the loop, but still finishes every iteration BEFORE the one that called it.
    static void DemoBreak()
    {
        Console.WriteLine("--- 4. Stopping early with Break() ---");

        double[] readings = Enumerable.Range(0, 1_000).Select(i => i == 600 ? -1.0 : 20.0).ToArray();   // one bad reading at index 600

        ParallelLoopResult result = Parallel.For(0, readings.Length, (i, loopState) =>
        {
            if (readings[i] < 0)
            {
                loopState.Break();   // "stop here — but finish everything before me"
            }
        });

        Console.WriteLine($"  Loop completed normally? {result.IsCompleted}");
        Console.WriteLine($"  First bad reading at index: {result.LowestBreakIteration}");
        Console.WriteLine("  (Stop() quits as soon as possible without that guarantee. For a user's Cancel button,");
        Console.WriteLine("   pass a CancellationToken in ParallelOptions instead.)\n");
    }

    // 5. Parallel.Invoke runs a few DIFFERENT methods at the same time and waits for all of them.
    static void DemoParallelInvoke()
    {
        Console.WriteLine("--- 5. Parallel.Invoke ---");

        Parallel.Invoke(
            () => BuildReport("Sales"),
            () => BuildReport("Inventory"),
            () => BuildReport("Payroll"));

        Console.WriteLine("  All three reports built at the same time; Invoke returned when all were done.\n");
    }

    static void BuildReport(string name)
    {
        Thread.Sleep(200);
        Console.WriteLine($"  {name} report built on thread #{Environment.CurrentManagedThreadId}");
    }

    // 6. The Parallel loops above are for CPU work. For async I/O work (downloads, web calls),
    //    use Parallel.ForEachAsync — and never pass an async lambda to Parallel.ForEach.
    static async Task DemoParallelForEachAsync()
    {
        Console.WriteLine("--- 6. Parallel.ForEachAsync (async work) ---");
        string[] files = { "jan.csv", "feb.csv", "mar.csv", "apr.csv", "may.csv", "jun.csv" };

        // ❌ THE TRAP: the async lambda becomes 'async void'. Parallel.ForEach can't wait for it,
        //    so it returns immediately — before any download has finished.
        int finished = 0;
        Parallel.ForEach(files, async file =>
        {
            await Task.Delay(300);                          // pretend to download
            Interlocked.Increment(ref finished);
        });
        Console.WriteLine($"  Parallel.ForEach + async lambda returned with {finished} of {files.Length} downloads finished!");
        await Task.Delay(500);                              // (let those stray downloads finish before moving on)

        // ✅ Parallel.ForEachAsync awaits every item, and limits how many run at once.
        await Parallel.ForEachAsync(files, new ParallelOptions { MaxDegreeOfParallelism = 3 }, async (file, token) =>
        {
            Console.WriteLine($"  Downloading {file}...");
            await Task.Delay(300, token);                   // stands in for: await httpClient.GetStringAsync(url, token)
            Console.WriteLine($"  Downloaded  {file}");
        });
        Console.WriteLine($"  Parallel.ForEachAsync returned after ALL {files.Length} downloads, 3 at a time.\n");
    }
}
