using System.Diagnostics;

namespace AsyncAwaitConsole;

/// <summary>
/// Section 11-3: async and await (console)
///   1. Synchronous vs. sequential await vs. concurrent Task.WhenAll
///   2. I/O-bound work needs NO threads while waiting; CPU-bound work uses Task.Run
///   3. Exceptions: await gives you the real exception
///   4. Cancellation with CancellationToken (and timeouts)
///   5. You can't await inside a lock — use SemaphoreSlim.WaitAsync instead
///
/// (The WinForms project next to this one shows async/await keeping a UI responsive.)
/// </summary>
class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Module 11, Section 11-3: async and await (.NET 10) ===\n");

        await DemoSyncVsAwaitVsWhenAll();
        await DemoIoBoundVsCpuBound();
        await DemoExceptions();
        await DemoCancellation();
        await DemoAsyncLock();

        Console.WriteLine("Section 11-3 demo complete.");
    }

    // 1. The same four 200 ms service calls, three ways.
    static async Task DemoSyncVsAwaitVsWhenAll()
    {
        Console.WriteLine("--- 1. Synchronous vs. await vs. Task.WhenAll ---");
        string[] services = ["Inventory", "Pricing", "Shipping", "Tax"];

        // A) Synchronous: the thread is blocked during every call.
        Stopwatch sw = Stopwatch.StartNew();
        foreach (string service in services)
        {
            CallServiceSync(service);
        }
        Console.WriteLine($"  Synchronous:          {sw.ElapsedMilliseconds,4} ms   (thread blocked the whole time)");

        // B) await one at a time: the thread is free while waiting, but the calls still happen in sequence.
        sw.Restart();
        foreach (string service in services)
        {
            await CallServiceAsync(service);
        }
        Console.WriteLine($"  await, one at a time: {sw.ElapsedMilliseconds,4} ms   (thread free, calls in sequence)");

        // C) Start all four, then await them together: the calls overlap.
        sw.Restart();
        Task<string>[] calls = services.Select(service => CallServiceAsync(service)).ToArray();
        string[] replies = await Task.WhenAll(calls);
        Console.WriteLine($"  Task.WhenAll:         {sw.ElapsedMilliseconds,4} ms   (all four at once)");
        Console.WriteLine($"  Replies: {string.Join(", ", replies)}\n");
    }

    // 2. The key idea of async: waiting on I/O does not use a thread.
    static async Task DemoIoBoundVsCpuBound()
    {
        Console.WriteLine("--- 2. I/O-bound vs. CPU-bound ---");

        // I/O-bound: 1,000 simultaneous "network calls" (Task.Delay stands in for HttpClient, File, database...).
        // If each one needed a thread, we'd need 1,000 threads. Watch how many the pool actually uses.
        Stopwatch sw = Stopwatch.StartNew();
        Task[] downloads = Enumerable.Range(1, 1_000).Select(_ => Task.Delay(1_000)).ToArray();
        await Task.WhenAll(downloads);
        Console.WriteLine($"  1,000 one-second waits finished in {sw.ElapsedMilliseconds:N0} ms, " +
                          $"with only {ThreadPool.ThreadCount} pool threads in the whole app.");
        Console.WriteLine("  -> For I/O, call the real async API (GetStringAsync, ReadAllTextAsync, ToListAsync) and await it.");

        // CPU-bound: the work itself needs a thread. Task.Run moves it off the current thread.
        sw.Restart();
        int primes = await Task.Run(() => CountPrimes(3_000_000));
        Console.WriteLine($"  Counted {primes:N0} primes on a pool thread in {sw.ElapsedMilliseconds:N0} ms.");
        Console.WriteLine("  -> For calculations, use Task.Run (typically from UI code, to keep the UI responsive).\n");
    }

    // 3. await rethrows the original exception, so you catch exactly what was thrown.
    static async Task DemoExceptions()
    {
        Console.WriteLine("--- 3. Exceptions with await ---");

        try
        {
            await CallServiceAsync("Payments", fail: true);
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"  Caught {ex.GetType().Name}: {ex.Message}");
            Console.WriteLine("  (With .Wait() or .Result you'd get an AggregateException wrapping it instead.)\n");
        }
    }

    // 4. Pass a CancellationToken into async methods so callers can stop them.
    static async Task DemoCancellation()
    {
        Console.WriteLine("--- 4. Cancellation and timeouts ---");

        // This token cancels itself after 300 ms — an easy way to add a timeout.
        using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(300));

        try
        {
            await GenerateReportAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("  Report cancelled after 300 ms — the method stopped at its next await.\n");
        }
    }

    static async Task GenerateReportAsync(CancellationToken token)
    {
        for (int page = 1; page <= 10; page++)
        {
            await Task.Delay(100, token);   // passing the token lets the wait itself be cancelled
            Console.WriteLine($"  Report page {page} done");
        }
    }

    // 5. 'lock' can't contain an await (compiler error CS1996).
    //    SemaphoreSlim(1, 1) is a lock you CAN await.
    static readonly SemaphoreSlim _logGate = new SemaphoreSlim(1, 1);

    static async Task DemoAsyncLock()
    {
        Console.WriteLine("--- 5. An async-friendly lock: SemaphoreSlim.WaitAsync ---");

        string path = Path.Combine(Path.GetTempPath(), "async-audit.log");
        File.Delete(path);

        Task[] writers = Enumerable.Range(1, 5).Select(id => AppendToLogAsync(path, $"Entry from writer {id}")).ToArray();
        await Task.WhenAll(writers);

        string[] written = await File.ReadAllLinesAsync(path);
        Console.WriteLine($"  5 concurrent writers -> {written.Length} lines, none lost or mixed.\n");
        File.Delete(path);
    }

    static async Task AppendToLogAsync(string path, string line)
    {
        await _logGate.WaitAsync();             // wait for the "lock" without blocking a thread
        try
        {
            await File.AppendAllTextAsync(path, line + Environment.NewLine);   // await inside the protected section
        }
        finally
        {
            _logGate.Release();                 // always release, even if the write fails
        }
    }

    // ─── Simulated work ───────────────────────────────────────────────────────

    static string CallServiceSync(string service)
    {
        Thread.Sleep(200);                      // blocks this thread for 200 ms
        return $"{service} OK";
    }

    static async Task<string> CallServiceAsync(string service, bool fail = false)
    {
        await Task.Delay(200);                  // stands in for a real network call: no thread is blocked
        if (fail)
        {
            throw new HttpRequestException($"{service} service returned 503 (Service Unavailable)");
        }
        return $"{service} OK";
    }

    static int CountPrimes(int limit)
    {
        int count = 0;
        for (int n = 2; n < limit; n++)
        {
            bool isPrime = true;
            for (int d = 2; d * d <= n; d++)
            {
                if (n % d == 0) { isPrime = false; break; }
            }
            if (isPrime) count++;
        }
        return count;
    }
}
