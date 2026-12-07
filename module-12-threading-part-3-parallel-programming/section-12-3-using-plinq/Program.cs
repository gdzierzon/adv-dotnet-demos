using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace PlinqDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 12, Section 12-3: Using PLINQ ===\n");
            Console.WriteLine($"Logical CPU cores available: {Environment.ProcessorCount}\n");

            DemoBasicAsParallelVsAsOrdered();
            DemoDegreeOfParallelismAndForAll();
            DemoPlinqCancellation();
            DemoPerformanceShowdownCheapVsHeavy();
            DemoPlinqLimitationsNote();

            Console.WriteLine("\nSection 12-3 demo complete.");
        }

        // 1. Basic .AsParallel() vs. .AsParallel().AsOrdered() (Student Guide pp. 12-22 to 12-24)
        static void DemoBasicAsParallelVsAsOrdered()
        {
            Console.WriteLine("--- 1. .AsParallel() (Unordered) vs. .AsParallel().AsOrdered() ---");
            string[] skus =
            {
                "SKU-01-PRO", "SKU-02-STD", "SKU-03-PRO", "SKU-04-ECO",
                "SKU-05-PRO", "SKU-06-STD", "SKU-07-PRO", "SKU-08-PRO",
                "SKU-09-ECO", "SKU-10-PRO", "SKU-11-PRO", "SKU-12-PRO"
            };

            var unorderedQuery = from s in skus.AsParallel()
                                 where s.EndsWith("PRO")
                                 select s.ToLowerInvariant();

            var orderedQuery = from s in skus.AsParallel().AsOrdered()
                               where s.EndsWith("PRO")
                               select s.ToLowerInvariant();

            Console.WriteLine($"  AsParallel()            : {string.Join(", ", unorderedQuery)}");
            Console.WriteLine($"  AsParallel().AsOrdered(): {string.Join(", ", orderedQuery)}\n");
        }

        // 2. WithDegreeOfParallelism and ForAll (consuming directly on worker threads without merging)
        static void DemoDegreeOfParallelismAndForAll()
        {
            Console.WriteLine("--- 2. WithDegreeOfParallelism(2) & .ForAll() ---");
            int[] values = Enumerable.Range(1, 20).ToArray();
            ConcurrentBag<int> workerThreadIds = new ConcurrentBag<int>();
            int evenSquareSum = 0;

            values.AsParallel()
                  .WithDegreeOfParallelism(2)
                  .Where(n => n % 2 == 0)
                  .Select(n => n * n)
                  .ForAll(sq =>
                  {
                      // ForAll executes directly on each worker thread — skips merging results back to Main!
                      workerThreadIds.Add(Environment.CurrentManagedThreadId);
                      Interlocked.Add(ref evenSquareSum, sq);
                  });

            Console.WriteLine($"  Sum of even squares (2..20) via ForAll: {evenSquareSum} " +
                              $"(ran across {workerThreadIds.Distinct().Count()} worker thread(s))\n");
        }

        // 3. Cooperative cancellation in PLINQ with .WithCancellation(token)
        static void DemoPlinqCancellation()
        {
            Console.WriteLine("--- 3. PLINQ Cancellation with .WithCancellation(token) ---");
            using CancellationTokenSource cts = new CancellationTokenSource();
            int checkedCount = 0;

            try
            {
                var query = Enumerable.Range(1, 1_000_000)
                    .AsParallel()
                    .WithCancellation(cts.Token)
                    .Where(n =>
                    {
                        if (Interlocked.Increment(ref checkedCount) > 500)
                        {
                            cts.Cancel();
                        }
                        return IsPrime(n);
                    });

                _ = query.Count();
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"  PLINQ query cancelled cleanly after ~{checkedCount:N0} items checked.\n");
            }
        }

        // 4. CRUCIAL LAB 12.2 PREP: Side-by-side timing of a CHEAP query vs. a CPU-HEAVY query!
        //    Directly illustrates Student Guide p. 12-21 ("Why didn't Microsoft make parallel queries the default?").
        static void DemoPerformanceShowdownCheapVsHeavy()
        {
            Console.WriteLine("--- 4. Performance Showdown: Cheap Query vs. CPU-Intensive Query ---");

            // Warm up JIT and ThreadPool before measuring
            _ = Enumerable.Range(1, 1_000).AsParallel().Count(IsPrime);

            // TEST A: Cheap per-element predicate (modulo check on 250,000 integers)
            int[] smallWorkData = Enumerable.Range(1, 250_000).ToArray();
            Stopwatch sw = Stopwatch.StartNew();
            int seqCheapCount = smallWorkData.Where(n => n % 7 == 0).ToList().Count;
            sw.Stop();
            double seqCheapMs = sw.Elapsed.TotalMilliseconds;

            sw.Restart();
            int parCheapCount = smallWorkData.AsParallel()
                .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
                .Where(n => n % 7 == 0)
                .ToList()
                .Count;
            sw.Stop();
            double parCheapMs = sw.Elapsed.TotalMilliseconds;

            Console.WriteLine("  Test A — CHEAP per-element work (250,000 ints, n % 7 == 0):");
            Console.WriteLine($"    Sequential LINQ: {seqCheapMs,7:F2} ms  (matches={seqCheapCount:N0})");
            Console.WriteLine($"    PLINQ Forced:    {parCheapMs,7:F2} ms  (matches={parCheapCount:N0})");
            Console.WriteLine("    -> Partitioning & merging overhead can outweigh tiny per-item work!\n");

            // TEST B: CPU-intensive per-element predicate (primality test on 1,000,000 integers)
            int[] heavyWorkData = Enumerable.Range(2, 1_000_000).ToArray();

            sw.Restart();
            int seqPrimeCount = heavyWorkData.Where(IsPrime).Count();
            sw.Stop();
            double seqHeavyMs = sw.Elapsed.TotalMilliseconds;

            sw.Restart();
            int parPrimeCount = heavyWorkData.AsParallel().Where(IsPrime).Count();
            sw.Stop();
            double parHeavyMs = sw.Elapsed.TotalMilliseconds;

            sw.Restart();
            int parOrderedPrimeCount = heavyWorkData.AsParallel().AsOrdered().Where(IsPrime).ToList().Count;
            sw.Stop();
            double parOrderedMs = sw.Elapsed.TotalMilliseconds;

            double speedup = parHeavyMs > 0 ? seqHeavyMs / parHeavyMs : 0;
            Console.WriteLine("  Test B — CPU-INTENSIVE per-element work (primality check on 1,000,000 ints):");
            Console.WriteLine($"    Sequential LINQ:          {seqHeavyMs,7:F2} ms  (primes={seqPrimeCount:N0})");
            Console.WriteLine($"    PLINQ (.AsParallel):      {parHeavyMs,7:F2} ms  (primes={parPrimeCount:N0})  [{speedup:F2}x speedup]");
            Console.WriteLine($"    PLINQ (.AsOrdered):       {parOrderedMs,7:F2} ms  (primes={parOrderedPrimeCount:N0})");
            Console.WriteLine("    -> Heavy CPU work amortizes PLINQ overhead and scales across cores!\n");
        }

        // 5. Reminder of PLINQ limitations (Student Guide p. 12-25)
        static void DemoPlinqLimitationsNote()
        {
            Console.WriteLine("--- 5. PLINQ Limitations & Sequential Fallback ---");
            Console.WriteLine("  Operators that prevent parallelization (fall back to sequential unless forced):");
            Console.WriteLine("    - Take, TakeWhile, Skip, SkipWhile");
            Console.WriteLine("    - Indexed overloads of Select, SelectMany, and ElementAt");
            Console.WriteLine("  Operators that parallelize with higher shuffle/merge cost:");
            Console.WriteLine("    - Join, GroupBy, Distinct, Union, Intersect (apply .AsParallel() to BOTH inputs!)");
        }

        static bool IsPrime(int number)
        {
            if (number < 2) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            int limit = (int)Math.Sqrt(number);
            for (int divisor = 3; divisor <= limit; divisor += 2)
            {
                if (number % divisor == 0)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
