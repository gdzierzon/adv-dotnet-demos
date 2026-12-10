namespace UsingThreadsDemo;

/// <summary>
/// Section 10-2: Using Threads
///   1. Start a thread (with a lambda) and wait for it with Join
///   2. Each thread has its own stack: local variables are never shared
///   3. Getting a result back: Thread (shared variable) vs. Task&lt;T&gt;
/// </summary>
class Program
{
    static void Main()
    {
        Console.WriteLine("=== Module 10, Section 10-2: Using Threads ===\n");

        DemoStartAThread();
        DemoEachThreadHasItsOwnStack();
        DemoGettingAResultBack();

        Console.WriteLine("Section 10-2 demo complete.");
    }

    // 1. Create a thread, start it, and wait for it to finish.
    static void DemoStartAThread()
    {
        Console.WriteLine("--- 1. Start a thread and wait for it (Join) ---");

        // A lambda lets you pass typed arguments directly.
        // No ThreadStart / ParameterizedThreadStart delegates and no 'object' casts needed.
        Thread worker = new Thread(() => PrintReport("Sales", lines: 3))
        {
            Name = "ReportWorker"   // shows up in the debugger's Threads window
        };

        worker.Start();
        Console.WriteLine("  [Main] Worker started. Main keeps running at the same time...");

        worker.Join();              // block here until the worker is finished
        Console.WriteLine("  [Main] Worker finished.\n");
    }

    static void PrintReport(string reportName, int lines)
    {
        for (int i = 1; i <= lines; i++)
        {
            Console.WriteLine($"  [{Thread.CurrentThread.Name}] {reportName} report, line {i}");
            Thread.Sleep(100);
        }
    }

    // 2. Every thread gets its own stack, so local variables are private to that thread.
    static void DemoEachThreadHasItsOwnStack()
    {
        Console.WriteLine("--- 2. Each thread has its own stack ---");

        Thread a = new Thread(() => CountTo(3, "A"));
        Thread b = new Thread(() => CountTo(3, "B"));
        a.Start();
        b.Start();
        a.Join();
        b.Join();

        Console.WriteLine("  Both threads counted to 3 without interfering:");
        Console.WriteLine("  each call to CountTo has its own 'count' variable on its own stack.\n");
    }

    static void CountTo(int max, string label)
    {
        int count = 0;              // a local variable lives on THIS thread's stack
        while (count < max)
        {
            count++;
            Console.WriteLine($"  Thread {label}: count = {count}");
            Thread.Sleep(50);
        }
    }

    // 3. A Thread can't return a value. A Task<T> can.
    static void DemoGettingAResultBack()
    {
        Console.WriteLine("--- 3. Getting a result back: Thread vs. Task<T> ---");

        // OLD: a thread method returns void, so the result has to go into a shared variable,
        // and you must remember to Join before you read it.
        int threadResult = 0;
        Thread thread = new Thread(() => threadResult = SumOfSquares(1_000));
        thread.Start();
        thread.Join();
        Console.WriteLine($"  Thread + shared variable: {threadResult:N0}");

        // MODERN: Task<T> runs on the thread pool and hands the value back to you.
        Task<int> task = Task.Run(() => SumOfSquares(1_000));
        Console.WriteLine($"  Task<int>:                {task.Result:N0}");
        Console.WriteLine("  (In real code you write 'await task' instead of '.Result' — see Module 11.)\n");
    }

    static int SumOfSquares(int n)
    {
        int sum = 0;
        for (int i = 1; i <= n; i++)
        {
            sum += i * i;
        }
        return sum;
    }
}
