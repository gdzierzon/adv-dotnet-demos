using System.Diagnostics;

namespace ThreadPoolPerformanceDemo;

/// <summary>
/// Section 11-4: ThreadPool and Performance
///   1. How big is the thread pool on this machine?
///   2. Why pools exist: creating threads is expensive, reusing them is cheap
///   3. Thread-pool starvation: blocking pool threads makes everything slow
///   4. AsyncLocal&lt;T&gt;: per-operation data that follows your code across await
/// </summary>
class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Module 11, Section 11-4: ThreadPool and Performance (.NET 10) ===\n");

        DemoPoolSize();
        await DemoThreadVsPoolCost();
        await DemoStarvation();
        await DemoAsyncLocal();

        Console.WriteLine("Section 11-4 demo complete.");
    }

    // 1. The exact numbers depend on the .NET version and the machine, so ask the pool instead of memorizing a table.
    static void DemoPoolSize()
    {
        Console.WriteLine("--- 1. Thread pool size on this machine ---");

        ThreadPool.GetMinThreads(out int minWorkers, out int minIo);
        ThreadPool.GetMaxThreads(out int maxWorkers, out int maxIo);

        Console.WriteLine($"  CPU cores:              {Environment.ProcessorCount}");
        Console.WriteLine($"  Min worker threads:     {minWorkers}   (created on demand up to here without delay)");
        Console.WriteLine($"  Max worker threads:     {maxWorkers:N0}");
        Console.WriteLine($"  Threads right now:      {ThreadPool.ThreadCount}   (the pool starts small and grows only when work arrives)\n");
    }

    // 2. 500 short jobs: one new Thread each vs. Task.Run on the pool.
    static async Task DemoThreadVsPoolCost()
    {
        Console.WriteLine("--- 2. Creating threads vs. reusing pool threads ---");
        const int jobs = 500;

        Stopwatch sw = Stopwatch.StartNew();
        Thread[] threads = new Thread[jobs];
        for (int i = 0; i < jobs; i++)
        {
            threads[i] = new Thread(() => DoTinyJob());
            threads[i].Start();
        }
        foreach (Thread t in threads) t.Join();
        Console.WriteLine($"  {jobs} x new Thread:   {sw.ElapsedMilliseconds,5} ms   ({jobs} threads created and destroyed)");

        sw.Restart();
        Task[] tasks = new Task[jobs];
        for (int i = 0; i < jobs; i++)
        {
            tasks[i] = Task.Run(() => DoTinyJob());
        }
        await Task.WhenAll(tasks);
        Console.WriteLine($"  {jobs} x Task.Run:     {sw.ElapsedMilliseconds,5} ms   (a handful of pool threads, reused)\n");
    }

    static void DoTinyJob() => Math.Sqrt(Random.Shared.Next());

    // 3. 100 tasks that each wait 500 ms. Blocking a pool thread while waiting starves the pool;
    //    awaiting releases the thread, so the waits overlap freely.
    static async Task DemoStarvation()
    {
        Console.WriteLine("--- 3. Thread-pool starvation: blocking vs. awaiting ---");
        const int jobs = 100;

        Stopwatch sw = Stopwatch.StartNew();
        Task[] blocking = Enumerable.Range(0, jobs)
            .Select(_ => Task.Run(() => Thread.Sleep(500)))     // ❌ each job holds a pool thread while it waits
            .ToArray();
        await Task.WhenAll(blocking);
        Console.WriteLine($"  {jobs} x Thread.Sleep(500) on the pool: {sw.ElapsedMilliseconds,5:N0} ms   (pool had to grow thread by thread)");

        sw.Restart();
        Task[] awaiting = Enumerable.Range(0, jobs)
            .Select(_ => Task.Delay(500))                       // ✅ no thread is held while waiting
            .ToArray();
        await Task.WhenAll(awaiting);
        Console.WriteLine($"  {jobs} x await Task.Delay(500):         {sw.ElapsedMilliseconds,5:N0} ms   (all waits overlap)");

        Console.WriteLine("  The same happens with .Result / .Wait() on async code. Fix the blocking —");
        Console.WriteLine("  raising ThreadPool.SetMinThreads(workers, io) only hides the problem.\n");
    }

    // 4. After an await, your code may continue on a DIFFERENT pool thread, so thread-based
    //    storage ([ThreadStatic], ThreadLocal<T>) can't be trusted. AsyncLocal<T> follows the async flow.
    static readonly AsyncLocal<string> _currentRequest = new AsyncLocal<string>();

    static async Task DemoAsyncLocal()
    {
        Console.WriteLine("--- 4. AsyncLocal<T>: data that follows your code across await ---");

        await Task.WhenAll(HandleRequestAsync("Request-A"), HandleRequestAsync("Request-B"));

        Console.WriteLine("  Each request kept its own value, even when it resumed on another thread.\n");
    }

    static async Task HandleRequestAsync(string requestId)
    {
        _currentRequest.Value = requestId;
        int threadBefore = Environment.CurrentManagedThreadId;

        await Task.Delay(100);                                  // may resume on a different thread

        Console.WriteLine($"  {requestId}: thread #{threadBefore} -> #{Environment.CurrentManagedThreadId}, " +
                          $"AsyncLocal value is still '{_currentRequest.Value}'");
    }
}
