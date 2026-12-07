using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ThreadPoolPerformanceDemo
{
    class Program
    {
        // ThreadStatic lives in Thread-Local Storage (TLS) — recycled threads keep old values!
        [ThreadStatic]
        private static string? _threadStaticTag;

        // AsyncLocal flows logically with the async call context instead of sticking to an OS thread.
        private static readonly AsyncLocal<string?> _asyncLocalTag = new AsyncLocal<string?>();

        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Module 11, Section 11-4: ThreadPool and Performance ===\n");

            DemoPoolSizingAndMinMaxThreads();
            await DemoRawThreadsVsThreadPoolVsTasksBenchmark();
            await DemoThreadLocalReuseCaveatVsAsyncLocal();

            Console.WriteLine("\nSection 11-4 demo complete.");
        }

        // 1. Inspecting and adjusting ThreadPool Min / Max / Available threads (Student Guide pp. 11-51 to 11-52)
        static void DemoPoolSizingAndMinMaxThreads()
        {
            Console.WriteLine("--- 1. ThreadPool Sizing (GetMinThreads / GetMaxThreads / GetAvailableThreads) ---");
            ThreadPool.GetMinThreads(out int origMinWorker, out int origMinIo);
            ThreadPool.GetMaxThreads(out int maxWorker, out int maxIo);
            ThreadPool.GetAvailableThreads(out int availWorker, out int availIo);

            Console.WriteLine($"  Logical CPU cores:           {Environment.ProcessorCount}");
            Console.WriteLine($"  Default MinThreads (W / IO): {origMinWorker} / {origMinIo}");
            Console.WriteLine($"  Default MaxThreads (W / IO): {maxWorker} / {maxIo}");
            Console.WriteLine($"  Available now      (W / IO): {availWorker} / {availIo}");

            // Note: Student Guide p. 11-52 shows SetMinThreads(25), but the real C# API takes TWO arguments:
            // (workerThreads, completionPortThreads).
            int requestedMin = Math.Max(origMinWorker, 24);
            bool changed = ThreadPool.SetMinThreads(requestedMin, origMinIo);
            ThreadPool.GetMinThreads(out int newMinWorker, out int newMinIo);
            Console.WriteLine($"  SetMinThreads({requestedMin}, {origMinIo}) -> {changed}; MinThreads is now {newMinWorker} / {newMinIo}");

            // Restore original minimum
            ThreadPool.SetMinThreads(origMinWorker, origMinIo);
            Console.WriteLine();
        }

        // 2. Benchmark: creating raw OS Threads vs. reusing ThreadPool / Task threads (Student Guide p. 11-4)
        static async Task DemoRawThreadsVsThreadPoolVsTasksBenchmark()
        {
            Console.WriteLine("--- 2. Benchmark: Raw new Thread vs. ThreadPool vs. Task.Run ---");
            const int workItems = 150;

            static int DoSmallWork(int seed)
            {
                int acc = seed;
                for (int i = 0; i < 2_000; i++)
                {
                    acc = unchecked((acc * 31) + i);
                }
                return acc;
            }

            // Warm up pool slightly before timing
            await Task.Run(() => DoSmallWork(1));

            // A) Raw new Thread for every item
            ConcurrentBag<int> rawThreadIds = new ConcurrentBag<int>();
            Stopwatch sw = Stopwatch.StartNew();
            Thread[] rawThreads = new Thread[workItems];
            for (int i = 0; i < workItems; i++)
            {
                int index = i;
                rawThreads[i] = new Thread(() =>
                {
                    rawThreadIds.Add(Environment.CurrentManagedThreadId);
                    _ = DoSmallWork(index);
                });
                rawThreads[i].Start();
            }
            foreach (Thread t in rawThreads) t.Join();
            sw.Stop();
            long rawMs = sw.ElapsedMilliseconds;
            int rawDistinct = rawThreadIds.Distinct().Count();

            // B) ThreadPool.QueueUserWorkItem
            ConcurrentBag<int> poolThreadIds = new ConcurrentBag<int>();
            using CountdownEvent cde = new CountdownEvent(workItems);
            sw.Restart();
            for (int i = 0; i < workItems; i++)
            {
                int index = i;
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    poolThreadIds.Add(Environment.CurrentManagedThreadId);
                    _ = DoSmallWork(index);
                    cde.Signal();
                });
            }
            cde.Wait();
            sw.Stop();
            long poolMs = sw.ElapsedMilliseconds;
            int poolDistinct = poolThreadIds.Distinct().Count();

            // C) Task.Run + Task.WhenAll
            ConcurrentBag<int> taskThreadIds = new ConcurrentBag<int>();
            sw.Restart();
            Task[] tasks = new Task[workItems];
            for (int i = 0; i < workItems; i++)
            {
                int index = i;
                tasks[i] = Task.Run(() =>
                {
                    taskThreadIds.Add(Environment.CurrentManagedThreadId);
                    _ = DoSmallWork(index);
                });
            }
            await Task.WhenAll(tasks);
            sw.Stop();
            long taskMs = sw.ElapsedMilliseconds;
            int taskDistinct = taskThreadIds.Distinct().Count();

            Console.WriteLine($"  Workload: {workItems} short CPU work items");
            Console.WriteLine($"  Raw new Thread:               {rawMs,4} ms  (created {rawDistinct,3} distinct OS threads)");
            Console.WriteLine($"  ThreadPool.QueueUserWorkItem: {poolMs,4} ms  (reused  {poolDistinct,3} distinct pool threads)");
            Console.WriteLine($"  Task.Run + Task.WhenAll:      {taskMs,4} ms  (reused  {taskDistinct,3} distinct pool threads)\n");
        }

        // 3. ThreadPool and Thread-Local Storage reuse caveat (Student Guide p. 11-53)
        static async Task DemoThreadLocalReuseCaveatVsAsyncLocal()
        {
            Console.WriteLine("--- 3. ThreadPool & Thread-Local Storage (TLS) Reuse Caveat ---");

            int leftoverSightings = 0;
            // Run sequential tasks on the pool: recycled threads retain their [ThreadStatic] value!
            for (int job = 1; job <= 12; job++)
            {
                int currentJob = job;
                await Task.Run(() =>
                {
                    if (_threadStaticTag is not null)
                    {
                        leftoverSightings++;
                    }
                    _threadStaticTag = $"Leftover-From-Job-{currentJob}";
                });
            }

            Console.WriteLine($"  [ThreadStatic] Saw leftover TLS data from an earlier job {leftoverSightings} / 12 times!");
            Console.WriteLine("  Lesson: Always initialize or clear [ThreadStatic] / ThreadLocal<T> on pooled threads.");

            // Contrast with AsyncLocal<T>, which stays scoped to each logical async flow.
            _asyncLocalTag.Value = "Request-ABC-123";
            await Task.Delay(20);
            string? observedInsideTask = await Task.Run(() => _asyncLocalTag.Value);
            Console.WriteLine($"  [AsyncLocal<T>] Value flowed cleanly across await & Task.Run: '{observedInsideTask}'");
        }
    }
}
