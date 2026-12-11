using System.Diagnostics;

namespace PlinqDemo;

/// <summary>
/// Section 12-3: Using PLINQ (.NET 10 Modern Style)
///   1. AsParallel() vs. AsOrdered() — parallelizing in-memory LINQ queries
///   2. Cheap vs. heavy work — always measure before parallelizing
///   3. Offloading a cancellable PLINQ query with async/await + Task.Run
/// </summary>
class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Module 12, Section 12-3: Using PLINQ (.NET 10) ===\n");
        Console.WriteLine($"CPU cores on this machine: {Environment.ProcessorCount}\n");

        DemoAsParallelAndAsOrdered();
        DemoCheapVsHeavyWork();
        await DemoAsyncPlinqWithCancellationAsync();

        Console.WriteLine("Section 12-3 demo complete.");
    }

    // 1. Add .AsParallel() to a LINQ-to-Objects query to split CPU work across cores.
    static void DemoAsParallelAndAsOrdered()
    {
        Console.WriteLine("--- 1. AsParallel() and AsOrdered() ---");

        int[] orderNumbers = Enumerable.Range(1001, 16).ToArray();

        var parallel = orderNumbers.AsParallel()
                                   .Where(n => n % 2 == 0)
                                   .Select(n => $"#{n}");

        var parallelOrdered = orderNumbers.AsParallel()
                                          .AsOrdered() // preserves source order (slight extra cost)
                                          .Where(n => n % 2 == 0)
                                          .Select(n => $"#{n}");

        Console.WriteLine($"  AsParallel():             {string.Join(" ", parallel)}");
        Console.WriteLine($"  AsParallel().AsOrdered(): {string.Join(" ", parallelOrdered)}");
        Console.WriteLine("  Note: PLINQ is for in-memory data only — never call AsParallel() on an EF Core query.\n");
    }

    // 2. Partitioning across cores has overhead — it only pays off when per-item work is CPU-heavy.
    static void DemoCheapVsHeavyWork()
    {
        Console.WriteLine("--- 2. When does PLINQ pay off? ---");

        int[] numbers = Enumerable.Range(1, 20_000_000).ToArray();
        _ = numbers.AsParallel().Count(n => n % 7 == 0); // warm-up

        double sequentialCheap = Time(() => numbers.Count(n => n % 7 == 0));
        double parallelCheap = Time(() => numbers.AsParallel().Count(n => n % 7 == 0));

        double sequentialHeavy = Time(() => numbers.Count(IsPrime));
        double parallelHeavy = Time(() => numbers.AsParallel().Count(IsPrime));

        Console.WriteLine("                     Sequential     PLINQ");
        Console.WriteLine($"  Cheap (n % 7):     {sequentialCheap,7:F1} ms  {parallelCheap,7:F1} ms   <- overhead eats the benefit");
        Console.WriteLine($"  Heavy (IsPrime):   {sequentialHeavy,7:F1} ms  {parallelHeavy,7:F1} ms   <- {sequentialHeavy / parallelHeavy:F1}x faster");
        Console.WriteLine("  Rule: parallelize expensive CPU work, and always measure.\n");
    }

    // 3. Combining PLINQ with async/await: offload the CPU query via Task.Run and pass a CancellationToken.
    static async Task DemoAsyncPlinqWithCancellationAsync()
    {
        Console.WriteLine("--- 3. Offloading PLINQ with Task.Run + WithCancellation + WithDegreeOfParallelism ---");

        using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));

        try
        {
            int primes = await Task.Run(() =>
                Enumerable.Range(1, 50_000_000)
                          .AsParallel()
                          .WithDegreeOfParallelism(2) // cap cores used
                          .WithCancellation(cts.Token)
                          .Count(IsPrime),
                cts.Token);

            Console.WriteLine($"  Found {primes:N0} primes.");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("  PLINQ query cancelled cleanly after 100 ms without blocking the caller.\n");
        }
    }

    // ─── Helpers ──────────────────────────────────────────────────────────────

    static double Time(Func<int> query)
    {
        Stopwatch sw = Stopwatch.StartNew();
        query();
        return sw.Elapsed.TotalMilliseconds;
    }

    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        for (int d = 2; d * d <= n; d++)
        {
            if (n % d == 0) return false;
        }
        return true;
    }
}
