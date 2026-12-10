using System.Diagnostics;

namespace PlinqDemo;

/// <summary>
/// Section 12-3: Using PLINQ
///   1. AsParallel() — results come back in any order; AsOrdered() keeps the original order
///   2. When PLINQ pays off: cheap work gets SLOWER, heavy work gets FASTER (always measure)
///   3. Cancellation and limiting cores
/// </summary>
class Program
{
    static void Main()
    {
        Console.WriteLine("=== Module 12, Section 12-3: Using PLINQ ===\n");
        Console.WriteLine($"CPU cores on this machine: {Environment.ProcessorCount}\n");

        DemoAsParallelAndAsOrdered();
        DemoCheapVsHeavyWork();
        DemoCancellationAndDegreeOfParallelism();

        Console.WriteLine("Section 12-3 demo complete.");
    }

    // 1. Add .AsParallel() to a LINQ to Objects query, and the work is split across cores.
    static void DemoAsParallelAndAsOrdered()
    {
        Console.WriteLine("--- 1. AsParallel() and AsOrdered() ---");

        int[] orderNumbers = Enumerable.Range(1001, 16).ToArray();

        var parallel = orderNumbers.AsParallel()
                                   .Where(n => n % 2 == 0)
                                   .Select(n => $"#{n}");

        var parallelOrdered = orderNumbers.AsParallel()
                                          .AsOrdered()           // keep the source order (costs a little extra)
                                          .Where(n => n % 2 == 0)
                                          .Select(n => $"#{n}");

        Console.WriteLine($"  AsParallel():             {string.Join(" ", parallel)}");
        Console.WriteLine($"  AsParallel().AsOrdered(): {string.Join(" ", parallelOrdered)}");
        Console.WriteLine("  PLINQ works on in-memory data only (arrays, lists, XML loaded in memory) —");
        Console.WriteLine("  never call AsParallel() on an EF Core query: it would pull the whole table into memory first.\n");
    }

    // 2. Splitting work across cores has a fixed cost. It only pays off when each item is expensive.
    static void DemoCheapVsHeavyWork()
    {
        Console.WriteLine("--- 2. When does PLINQ pay off? ---");

        int[] numbers = Enumerable.Range(1, 2_000_000).ToArray();
        _ = numbers.AsParallel().Count(n => n % 7 == 0);        // warm-up, so the first timing isn't unfair

        // A) CHEAP work per item: a single remainder check.
        double sequentialCheap = Time(() => numbers.Count(n => n % 7 == 0));
        double parallelCheap = Time(() => numbers.AsParallel().Count(n => n % 7 == 0));

        // B) HEAVY work per item: a primality test.
        double sequentialHeavy = Time(() => numbers.Count(IsPrime));
        double parallelHeavy = Time(() => numbers.AsParallel().Count(IsPrime));

        Console.WriteLine("                     Sequential     PLINQ");
        Console.WriteLine($"  Cheap (n % 7):     {sequentialCheap,7:F1} ms  {parallelCheap,7:F1} ms   <- little or no gain: overhead eats the benefit");
        Console.WriteLine($"  Heavy (IsPrime):   {sequentialHeavy,7:F1} ms  {parallelHeavy,7:F1} ms   <- {sequentialHeavy / parallelHeavy:F1}x faster");
        Console.WriteLine("  Rule: parallelize expensive work, and measure before and after.\n");
    }

    // 3. WithCancellation lets a long query be stopped; WithDegreeOfParallelism limits how many cores it uses.
    static void DemoCancellationAndDegreeOfParallelism()
    {
        Console.WriteLine("--- 3. Cancellation and limiting cores ---");

        using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));   // cancel after 100 ms

        try
        {
            int primes = Enumerable.Range(1, 50_000_000)
                                   .AsParallel()
                                   .WithDegreeOfParallelism(2)       // use at most 2 cores
                                   .WithCancellation(cts.Token)
                                   .Count(IsPrime);
            Console.WriteLine($"  Found {primes:N0} primes.");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("  The query was cancelled after 100 ms (it would have taken much longer).\n");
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
