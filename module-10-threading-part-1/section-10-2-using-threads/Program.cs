namespace UsingThreadsDemo;

/// <summary>
/// Section 10-2: Running Concurrent Work (.NET 10 Modern Style)
///   1. Offload work to the ThreadPool with Task.Run and await it (no raw Thread / Join)
///   2. Concurrent calls have isolated local state (each call gets its own stack frame)
///   3. Returning results cleanly with Task&lt;T&gt;, await, and Task.WhenAll (no shared fields or .Result)
/// </summary>
class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Module 10, Section 10-2: Concurrent Work with Tasks (.NET 10) ===\n");

        // await DemoRunOffMainThreadAsync();
        // await DemoIsolatedLocalStateAsync();
        await DemoReturningResultsAsync();

        Console.WriteLine("Section 10-2 demo complete.");
    }

    // 1. Offload work to a ThreadPool thread with Task.Run and await completion.
    static async Task DemoRunOffMainThreadAsync()
    {
        Console.WriteLine("--- 1. Offload work with Task.Run and await ---");
        Console.WriteLine($"  [Main]   Starting on thread #{Environment.CurrentManagedThreadId}");


        Task reportTask =Task.Run(() => PrintReportAsync("Sales", lines: 3));
        Console.WriteLine("  [Main]   Report started on the ThreadPool. Main keeps running...");

        await reportTask; // non-blocking wait (replaces thread.Join())
        Console.WriteLine($"  [Main]   Report finished (resumed on thread #{Environment.CurrentManagedThreadId}).\n");
    }

    static async Task PrintReportAsync(string reportName, int lines)
    {
        for (int i = 1; i <= lines; i++)
        {
            Console.WriteLine($"  [Worker #{Environment.CurrentManagedThreadId}] {reportName} report, line {i}");
            await Task.Delay(100); // non-blocking d elay (replaces Thread.Sleep)
        } 
    }

    // 2. Concurrent calls each get their own local variables — local state is never shared.
    static async Task DemoIsolatedLocalStateAsync()
    {
        Console.WriteLine("--- 2. Isolated local variables across concurrent tasks ---");

        Task taskA = Task.Run(() => CountToAsync(3, "A"));
        Task taskB = Task.Run(() => CountToAsync(3, "B"));

        await Task.WhenAll(taskA, taskB);

        Console.WriteLine("  Both tasks counted to 3 without interfering:");
        Console.WriteLine("  each call to CountToAsync has its own private 'count' local variable.\n");
    }

    static async Task CountToAsync(int max, string label)
    {
        int count = 0; // local to this invocation — never shared with other tasks
        while (count < max)
        {
            count++;
            Console.WriteLine($"  Task {label} (thread #{Environment.CurrentManagedThreadId}): count = {count}");
            await Task.Delay(50);
        }
    }

    // 3. Task<T> returns typed results directly — no shared variables and no blocking .Result.
    static async Task DemoReturningResultsAsync()
    {
        Console.WriteLine("--- 3. Returning results with Task<T> and Task.WhenAll ---");
        
        // Single CPU-bound calculation offloaded to the ThreadPool
        int singleResult = await Task.Run(() => SumOfSquares(1_000, 500));
        Console.WriteLine($"  SumOfSquares(1,000) = {singleResult:N0}");

        // Multiple CPU-bound calculations running concurrently across ThreadPool threads
        Task<int> batchA = Task.Run(() => SumOfSquares(500));
        Task<int> batchB = Task.Run(() => SumOfSquares(1_500));

        int[] results = await Task.WhenAll(batchA, batchB);
        Console.WriteLine($"  Parallel results    = {results[0]:N0} and {results[1]:N0}\n");
    }

    static int SumOfSquares(int n, int delay = 0)
    {
        int sum = 0;
        for (int i = 1; i <= n; i++)
        {
            sum += i * i;
        }
        Thread.Sleep(delay);
        return sum;
    }
}
