namespace TimersDemo;

/// <summary>
/// Section 11-5: Working with Timers (.NET 10 Modern Style)
///   1. PeriodicTimer — the modern async default for "run work every N milliseconds"
///   2. Slow-work safety — PeriodicTimer never overlaps ticks (unlike legacy System.Threading.Timer)
/// </summary>
class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Module 11, Section 11-5: Working with Timers (.NET 10) ===\n");

        await DemoPeriodicTimerAsync();
        await DemoPeriodicTimerNoOverlapAsync();

        Console.WriteLine("Section 11-5 demo complete.");
    }

    // 1. PeriodicTimer (.NET 6–10): a clean async loop with built-in CancellationToken support.
    //    No callbacks, no Thread.Sleep, no accidental GC collection while the loop awaits.
    static async Task DemoPeriodicTimerAsync()
    {
        Console.WriteLine("--- 1. PeriodicTimer (modern async timer) ---");

        using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(1.1));
        using PeriodicTimer timer = new PeriodicTimer(TimeSpan.FromMilliseconds(250));

        int tick = 0;
        try
        {
            while (await timer.WaitForNextTickAsync(cts.Token))
            {
                tick++;
                Console.WriteLine($"  Tick {tick} on thread #{Environment.CurrentManagedThreadId}: checking for updates...");
                await Task.Delay(50, cts.Token); // async periodic work
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine($"  Stopped cleanly after {tick} ticks.\n");
        }
    }

    // 2. When work takes LONGER than the timer interval, PeriodicTimer NEVER overlaps executions.
    //    (Legacy System.Threading.Timer fires overlapping callbacks on multiple threads, requiring locks.)
    static async Task DemoPeriodicTimerNoOverlapAsync()
    {
        Console.WriteLine("--- 2. Slow work safety: PeriodicTimer never overlaps ---");
        Console.WriteLine("  Period is 100 ms, but each async job takes 250 ms:");

        using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(850));
        using PeriodicTimer timer = new PeriodicTimer(TimeSpan.FromMilliseconds(100));

        int activeJobs = 0;
        int completedJobs = 0;

        try
        {
            while (await timer.WaitForNextTickAsync(cts.Token))
            {
                int runningNow = Interlocked.Increment(ref activeJobs);
                int jobNumber = completedJobs + 1;
                Console.WriteLine($"  Job #{jobNumber} started  (active jobs right now: {runningNow})");

                await Task.Delay(250, cts.Token); // takes longer than the 100 ms period

                Interlocked.Decrement(ref activeJobs);
                completedJobs++;
                Console.WriteLine($"  Job #{jobNumber} finished");
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine($"  Completed {completedJobs} non-overlapping job(s) — active count was ALWAYS 1.\n");
        }
    }
}
