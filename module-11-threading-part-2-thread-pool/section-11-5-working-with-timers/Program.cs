namespace TimersDemo;

/// <summary>
/// Section 11-5: Working with Timers
///   1. PeriodicTimer — the modern default for "run some async work every N seconds"
///   2. System.Threading.Timer — callback-based; watch out for overlapping callbacks
/// </summary>
class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Module 11, Section 11-5: Working with Timers ===\n");

        await DemoPeriodicTimer();
        await DemoThreadingTimerOverlap();

        Console.WriteLine("Section 11-5 demo complete.");
    }

    // 1. PeriodicTimer (.NET 6+): an ordinary loop that awaits the next tick.
    //    The next tick isn't processed until your work finishes, so runs never overlap.
    static async Task DemoPeriodicTimer()
    {
        Console.WriteLine("--- 1. PeriodicTimer (modern) ---");

        using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(1.1));   // stop after ~1 second
        using PeriodicTimer timer = new PeriodicTimer(TimeSpan.FromMilliseconds(250));

        int tick = 0;
        try
        {
            while (await timer.WaitForNextTickAsync(cts.Token))
            {
                tick++;
                Console.WriteLine($"  Tick {tick}: checking for updates...");
                await Task.Delay(50);                            // the periodic work (can be async)
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine($"  Stopped cleanly after {tick} ticks.\n");
        }
    }

    // 2. System.Threading.Timer calls your method on a pool thread every interval —
    //    even if the previous call hasn't finished yet.
    static int _runningCallbacks;

    static async Task DemoThreadingTimerOverlap()
    {
        Console.WriteLine("--- 2. System.Threading.Timer (callbacks can overlap) ---");
        Console.WriteLine("  The timer fires every 100 ms, but each callback takes 300 ms:");

        // Keep the timer in a variable you hold onto (and dispose it). A timer nobody references
        // can be garbage-collected, and then it silently stops firing.
        using (Timer timer = new Timer(SlowCallback, state: null, dueTime: 0, period: 100))
        {
            await Task.Delay(600);                               // let it fire for a little while
        }

        await Task.Delay(400);                                   // let the last callbacks finish
        Console.WriteLine("  Several callbacks ran AT THE SAME TIME, so any shared data they touch needs locking.");
        Console.WriteLine("  PeriodicTimer (above) never overlaps.\n");
    }

    static void SlowCallback(object? state)
    {
        int running = Interlocked.Increment(ref _runningCallbacks);
        Console.WriteLine($"  Callback started on thread #{Environment.CurrentManagedThreadId} — {running} running at once");

        Thread.Sleep(300);                                       // work that takes longer than the timer period

        Interlocked.Decrement(ref _runningCallbacks);
    }
}
