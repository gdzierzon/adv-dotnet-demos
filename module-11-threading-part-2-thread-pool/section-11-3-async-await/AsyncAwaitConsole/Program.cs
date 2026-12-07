using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace AsyncAwaitConsole
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Module 11, Section 11-3: Async and Await (Console Demo) ===\n");

            await DemoSyncVsSequentialAsyncVsConcurrentWhenAll();
            await DemoWhenAnyFirstResponder();
            await DemoProgressReporting();
            await DemoAsyncExceptionsAndCancellation();

            Console.WriteLine("\nSection 11-3 (Console) demo complete.");
        }

        // Simulated remote microservice call (220ms I/O latency).
        static string FetchServiceSync(string serviceName)
        {
            Thread.Sleep(220);
            return $"{serviceName}: OK";
        }

        static async Task<string> FetchServiceAsync(string serviceName, int delayMs = 220, CancellationToken ct = default)
        {
            await Task.Delay(delayMs, ct);
            return $"{serviceName}: OK ({delayMs}ms)";
        }

        // 1. Compare Synchronous vs. Sequential await vs. Concurrent Task.WhenAll
        //    (Student Guide §11-3, pp. 11-39 to 11-44)
        static async Task DemoSyncVsSequentialAsyncVsConcurrentWhenAll()
        {
            Console.WriteLine("--- 1. Sync vs. Sequential await vs. Concurrent Task.WhenAll ---");
            string[] services = { "Inventory", "Pricing", "Shipping", "Tax" };

            // A) Synchronous: blocks calling thread for ~4 * 220ms = ~880ms
            Stopwatch sw = Stopwatch.StartNew();
            foreach (string svc in services)
            {
                _ = FetchServiceSync(svc);
            }
            sw.Stop();
            Console.WriteLine($"  Synchronous (blocking):          {sw.ElapsedMilliseconds,4} ms");

            // B) Sequential async/await: non-blocking, but waits one-by-one (~880ms)
            sw.Restart();
            foreach (string svc in services)
            {
                _ = await FetchServiceAsync(svc);
            }
            sw.Stop();
            Console.WriteLine($"  Sequential await (non-blocking): {sw.ElapsedMilliseconds,4} ms");

            // C) Concurrent async/await with Task.WhenAll: all 4 run concurrently (~220ms!)
            sw.Restart();
            List<Task<string>> pendingCalls = new List<Task<string>>();
            foreach (string svc in services)
            {
                pendingCalls.Add(FetchServiceAsync(svc));
            }
            string[] results = await Task.WhenAll(pendingCalls);
            sw.Stop();

            Console.WriteLine($"  Concurrent Task.WhenAll:         {sw.ElapsedMilliseconds,4} ms");
            Console.WriteLine($"  Responses: {string.Join(" | ", results)}\n");
        }

        // 2. Racing multiple endpoints with Task.WhenAny
        static async Task DemoWhenAnyFirstResponder()
        {
            Console.WriteLine("--- 2. Task.WhenAny (Fastest Mirror Wins) ---");
            Task<string> usEast = FetchServiceAsync("Mirror-US-East", 240);
            Task<string> euWest = FetchServiceAsync("Mirror-EU-West", 110);
            Task<string> apSouth = FetchServiceAsync("Mirror-AP-South", 190);

            Task<string> winner = await Task.WhenAny(usEast, euWest, apSouth);
            Console.WriteLine($"  Fastest response: {await winner}");

            // Await remaining tasks so no unobserved background work lingers.
            await Task.WhenAll(usEast, euWest, apSouth);
            Console.WriteLine();
        }

        // 3. Reporting incremental progress cleanly with IProgress<T>
        static async Task DemoProgressReporting()
        {
            Console.WriteLine("--- 3. Progress Reporting with IProgress<T> ---");

            // Synchronous inline handler avoids console interleaving while modeling the IProgress<T> pattern.
            IProgress<int> reporter = new SynchronousProgress<int>(percent =>
                Console.WriteLine($"  [Progress] Batch export {percent,3}% complete"));

            await ExportRecordsAsync(totalBatches: 4, reporter);
            Console.WriteLine();
        }

        static async Task ExportRecordsAsync(int totalBatches, IProgress<int>? progress)
        {
            for (int batch = 1; batch <= totalBatches; batch++)
            {
                await Task.Delay(70);
                int pct = (batch * 100) / totalBatches;
                progress?.Report(pct);
            }
        }

        // 4. Clean exception unwrapping & CancellationToken with await
        static async Task DemoAsyncExceptionsAndCancellation()
        {
            Console.WriteLine("--- 4. Async Exception Unwrapping & Cancellation ---");

            // Unlike Task.Wait() (which wraps in AggregateException), 'await' unwraps the real exception!
            try
            {
                await FailingOperationAsync();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  [Exception] Caught unwrapped {ex.GetType().Name}: {ex.Message}");
            }

            using CancellationTokenSource cts = new CancellationTokenSource(millisecondsDelay: 90);
            try
            {
                await FetchServiceAsync("SlowArchiveService", delayMs: 500, cts.Token);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("  [Cancellation] SlowArchiveService cancelled cleanly after 90ms timeout.");
            }
        }

        static async Task FailingOperationAsync()
        {
            await Task.Delay(30);
            throw new InvalidOperationException("Upstream gateway returned HTTP 503.");
        }
    }
}
