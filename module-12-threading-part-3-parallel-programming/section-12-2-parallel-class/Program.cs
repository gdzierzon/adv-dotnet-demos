using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ParallelClassDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 12, Section 12-2: Working with the Parallel Class ===\n");
            Console.WriteLine($"Logical CPU cores available: {Environment.ProcessorCount}\n");

            DemoParallelFor();
            DemoParallelForEach();
            DemoBreakVsStop();
            DemoParallelInvoke();
            DemoParallelOptionsAndCancellation();
            DemoThreadLocalAggregation();

            Console.WriteLine("\nSection 12-2 demo complete.");
        }

        // 1. Parallel.For (Student Guide pp. 12-9 to 12-10)
        //    Note: upper bound is EXCLUSIVE (1..13 executes for 1..12) and execution order is nondeterministic!
        static void DemoParallelFor()
        {
            Console.WriteLine("--- 1. Parallel.For (Unordered Execution, Exclusive Upper Bound) ---");
            ConcurrentQueue<string> outputs = new ConcurrentQueue<string>();

            Parallel.For(1, 13, i =>
            {
                outputs.Enqueue($"{i}^2={i * i}(T{Environment.CurrentManagedThreadId})");
            });

            Console.WriteLine($"  Output order: {string.Join(", ", outputs)}\n");
        }

        // 2. Parallel.ForEach on an invoice batch (Student Guide pp. 12-11 to 12-12)
        static void DemoParallelForEach()
        {
            Console.WriteLine("--- 2. Parallel.ForEach (Processing Invoices in Parallel) ---");
            Invoice[] invoices =
            {
                new("INV-1001", 120.00m, 0.0825m),
                new("INV-1002", 450.50m, 0.0700m),
                new("INV-1003", 89.99m,  0.0650m),
                new("INV-1004", 1250.00m, 0.0825m),
                new("INV-1005", 310.25m, 0.0500m),
                new("INV-1006", 75.00m,  0.0825m)
            };

            Parallel.ForEach(invoices, inv =>
            {
                decimal total = Math.Round(inv.Subtotal * (1m + inv.TaxRate), 2);
                Console.WriteLine($"  [Thread {Environment.CurrentManagedThreadId,2}] {inv.InvoiceNumber}: Subtotal=${inv.Subtotal:F2} -> Total=${total:F2}");
            });
            Console.WriteLine();
        }

        // 3. Exiting parallel loops early: ParallelLoopState.Break() vs. Stop() (Student Guide pp. 12-13 to 12-15)
        static void DemoBreakVsStop()
        {
            Console.WriteLine("--- 3. ParallelLoopState.Break() vs. Stop() ---");

            // Break(): guarantees all iterations with index < LowestBreakIteration will still run.
            ConcurrentBag<int> processedBreak = new ConcurrentBag<int>();
            ParallelLoopResult breakResult = Parallel.For(0, 50, (i, state) =>
            {
                if (i == 10)
                {
                    state.Break();
                    return;
                }
                Thread.SpinWait(500);
                processedBreak.Add(i);
            });

            bool allBefore10Ran = Enumerable.Range(0, 10).All(n => processedBreak.Contains(n));
            Console.WriteLine($"  Break() at i=10 -> IsCompleted={breakResult.IsCompleted}, " +
                              $"LowestBreakIteration={breakResult.LowestBreakIteration}, " +
                              $"All 0..9 completed={allBefore10Ran}, Total processed={processedBreak.Count}");

            // Stop(): asks all workers to halt as soon as convenient; NO guarantee that lower indices run.
            ConcurrentBag<int> processedStop = new ConcurrentBag<int>();
            ParallelLoopResult stopResult = Parallel.For(0, 50, (i, state) =>
            {
                if (state.IsStopped) return;
                if (i == 10)
                {
                    state.Stop();
                    return;
                }
                Thread.SpinWait(500);
                processedStop.Add(i);
            });

            Console.WriteLine($"  Stop()  at i=10 -> IsCompleted={stopResult.IsCompleted}, " +
                              $"LowestBreakIteration={stopResult.LowestBreakIteration?.ToString() ?? "null"}, " +
                              $"Total processed={processedStop.Count}\n");
        }

        // 4. Parallel.Invoke: executing independent Action delegates concurrently (Student Guide pp. 12-16 to 12-18)
        static void DemoParallelInvoke()
        {
            Console.WriteLine("--- 4. Parallel.Invoke (Independent Actions Running Concurrently) ---");

            static void ComputeStats()
            {
                Thread.Sleep(90);
                Console.WriteLine($"  [ComputeStats]   Done on Thread #{Environment.CurrentManagedThreadId}");
            }

            static void CompressMetrics()
            {
                Thread.Sleep(110);
                Console.WriteLine($"  [CompressMetrics] Done on Thread #{Environment.CurrentManagedThreadId}");
            }

            static void EmitHeartbeat()
            {
                Thread.Sleep(70);
                Console.WriteLine($"  [EmitHeartbeat]  Done on Thread #{Environment.CurrentManagedThreadId}");
            }

            Stopwatch sw = Stopwatch.StartNew();
            Action[] actions =
            {
                new Action(ComputeStats),
                new Action(CompressMetrics),
                new Action(EmitHeartbeat)
            };
            Parallel.Invoke(actions);
            sw.Stop();
            Console.WriteLine($"  Parallel.Invoke finished all 3 actions in {sw.ElapsedMilliseconds} ms (vs ~270 ms sequential).\n");
        }

        // 5. ParallelOptions: MaxDegreeOfParallelism & CancellationToken
        static void DemoParallelOptionsAndCancellation()
        {
            Console.WriteLine("--- 5. ParallelOptions (MaxDegreeOfParallelism & CancellationToken) ---");

            // A) Capping concurrency to at most 2 concurrent threads
            ConcurrentDictionary<int, int> threadUsage = new ConcurrentDictionary<int, int>();
            ParallelOptions throttled = new ParallelOptions { MaxDegreeOfParallelism = 2 };
            Parallel.For(0, 20, throttled, i =>
            {
                threadUsage.AddOrUpdate(Environment.CurrentManagedThreadId, 1, (_, count) => count + 1);
                Thread.Sleep(15);
            });
            Console.WriteLine($"  MaxDegreeOfParallelism=2 used {threadUsage.Count} distinct thread(s).");

            // B) Canceling a Parallel.For loop via CancellationToken
            using CancellationTokenSource cts = new CancellationTokenSource();
            ParallelOptions cancellable = new ParallelOptions { CancellationToken = cts.Token };

            try
            {
                Parallel.For(0, 100, cancellable, i =>
                {
                    if (i == 5)
                    {
                        cts.Cancel();
                    }
                    cancellable.CancellationToken.ThrowIfCancellationRequested();
                    Thread.Sleep(10);
                });
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("  Parallel.For caught OperationCanceledException and stopped cleanly.\n");
            }
        }

        // 6. High-performance aggregation using Parallel.For<TLocal> thread-local state
        static void DemoThreadLocalAggregation()
        {
            Console.WriteLine("--- 6. Thread-Local State Aggregation (Avoiding Lock Contention) ---");
            const int upperBound = 2_000_000;

            // Naive shared Interlocked on every single iteration causes cache-line bouncing across cores.
            long totalNaive = 0;
            Stopwatch sw = Stopwatch.StartNew();
            Parallel.For(1, upperBound + 1, i =>
            {
                Interlocked.Add(ref totalNaive, i);
            });
            sw.Stop();
            long naiveMs = sw.ElapsedMilliseconds;

            // Thread-local overload accumulates privately per partition and merges ONCE per thread!
            long totalLocal = 0;
            sw.Restart();
            Parallel.For<long>(
                fromInclusive: 1,
                toExclusive: upperBound + 1,
                localInit: () => 0L,
                body: (i, state, localSum) => localSum + i,
                localFinally: localSum => Interlocked.Add(ref totalLocal, localSum));
            sw.Stop();
            long localMs = sw.ElapsedMilliseconds;

            long expected = (long)upperBound * (upperBound + 1) / 2;
            Console.WriteLine($"  Expected sum (1..{upperBound:N0}): {expected:N0}");
            Console.WriteLine($"  Per-iteration Interlocked.Add: {totalNaive:N0} in {naiveMs,3} ms");
            Console.WriteLine($"  Thread-local Parallel.For<long>: {totalLocal:N0} in {localMs,3} ms");
        }
    }
}
