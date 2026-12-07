using System;
using System.Threading;
using System.Threading.Tasks;

namespace TimersDemo
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Module 11, Section 11-5: Working with Timers ===\n");

            DemoSystemThreadingTimer();
            DemoSystemTimersTimer();
            await DemoModernPeriodicTimer();

            Console.WriteLine("\nSection 11-5 demo complete.");
        }

        // 1. System.Threading.Timer (Student Guide pp. 11-55 to 11-57)
        //    Callback runs on a ThreadPool thread; lightweight and accurate.
        static void DemoSystemThreadingTimer()
        {
            Console.WriteLine("--- 1. System.Threading.Timer (Callback-Based, ThreadPool) ---");
            int tickCount = 0;
            using ManualResetEventSlim done = new ManualResetEventSlim(false);

            TimerCallback callback = state =>
            {
                string label = (string)state!;
                int current = Interlocked.Increment(ref tickCount);
                Console.WriteLine(
                    $"  [{label}] Tick #{current} at {DateTime.Now:HH:mm:ss.fff} " +
                    $"(Thread #{Environment.CurrentManagedThreadId}, Pool={Thread.CurrentThread.IsThreadPoolThread})");

                if (current >= 4)
                {
                    done.Set();
                }
            };

            // dueTime = 0ms (fire immediately), period = 150ms
            using System.Threading.Timer timer = new System.Threading.Timer(
                callback: callback,
                state: "HealthCheck",
                dueTime: 0,
                period: 150);

            done.Wait(TimeSpan.FromSeconds(3));
            // Stop further ticks before disposing
            timer.Change(Timeout.Infinite, Timeout.Infinite);
            Console.WriteLine("  System.Threading.Timer stopped and disposed.\n");
        }

        // 2. System.Timers.Timer (Event-Based wrapper over System.Threading.Timer)
        static void DemoSystemTimersTimer()
        {
            Console.WriteLine("--- 2. System.Timers.Timer (Elapsed Event, AutoReset) ---");
            int tickCount = 0;
            using ManualResetEventSlim done = new ManualResetEventSlim(false);

            using System.Timers.Timer timer = new System.Timers.Timer(interval: 150)
            {
                AutoReset = true
            };

            timer.Elapsed += (sender, e) =>
            {
                int current = Interlocked.Increment(ref tickCount);
                Console.WriteLine(
                    $"  [MetricsPoll] Elapsed #{current} at {e.SignalTime:HH:mm:ss.fff} " +
                    $"(Thread #{Environment.CurrentManagedThreadId}, Pool={Thread.CurrentThread.IsThreadPoolThread})");

                if (current >= 4)
                {
                    timer.Stop();
                    done.Set();
                }
            };

            timer.Start();
            done.Wait(TimeSpan.FromSeconds(3));
            Console.WriteLine("  System.Timers.Timer stopped and disposed.\n");
        }

        // 3. [NET 10 NOTE]: System.Threading.PeriodicTimer (introduced in .NET 6, ideal in .NET 10)
        //    Async-first timer: no overlapping re-entrant callbacks, no 'async void' handlers,
        //    and built-in CancellationToken support.
        static async Task DemoModernPeriodicTimer()
        {
            Console.WriteLine("--- 3. [NET 10] System.Threading.PeriodicTimer (Async, Non-Overlapping) ---");
            using CancellationTokenSource cts = new CancellationTokenSource();
            using PeriodicTimer timer = new PeriodicTimer(TimeSpan.FromMilliseconds(150));

            int tickCount = 0;
            try
            {
                while (await timer.WaitForNextTickAsync(cts.Token))
                {
                    tickCount++;
                    Console.WriteLine(
                        $"  [PeriodicTimer] Async tick #{tickCount} at {DateTime.Now:HH:mm:ss.fff} " +
                        $"(Thread #{Environment.CurrentManagedThreadId})");

                    // Simulate async work on each tick — PeriodicTimer guarantees the next tick
                    // will not overlap while this async body is still running!
                    await Task.Delay(30, cts.Token);

                    if (tickCount >= 4)
                    {
                        cts.Cancel();
                    }
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("  PeriodicTimer exited cleanly via CancellationToken.");
            }
        }
    }
}
