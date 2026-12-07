using System;
using System.Threading;

namespace ThreadPoolDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 11, Section 11-1: Using the .NET Thread Pool ===\n");

            PrintPoolSnapshot("Initial pool state");
            DemoWaitCallbackAndCountdownEvent();
            DemoGenericQueueUserWorkItemAndManualResetEvent();
            PrintPoolSnapshot("After queued work items completed");

            Console.WriteLine("\nSection 11-1 demo complete.");
        }

        // 1. Classic ThreadPool.QueueUserWorkItem with WaitCallback (Student Guide pp. 11-7 to 11-8)
        static void DemoWaitCallbackAndCountdownEvent()
        {
            Console.WriteLine("--- 1. ThreadPool.QueueUserWorkItem(WaitCallback, state) + CountdownEvent ---");
            Console.WriteLine($"  Main thread #{Environment.CurrentManagedThreadId}: " +
                              $"IsThreadPoolThread={Thread.CurrentThread.IsThreadPoolThread}, " +
                              $"IsBackground={Thread.CurrentThread.IsBackground}");

            const int totalJobs = 5;
            // All ThreadPool threads are BACKGROUND threads (SG p. 11-7):
            // If Main exited immediately, queued work would be abandoned.
            // CountdownEvent lets Main wait cleanly for all 5 pooled items to finish.
            using CountdownEvent allDone = new CountdownEvent(totalJobs);
            WaitCallback callback = new WaitCallback(ProcessJob);

            for (int i = 1; i <= totalJobs; i++)
            {
                JobRequest job = new JobRequest(i, $"Resize thumbnail #{i}", allDone);
                ThreadPool.QueueUserWorkItem(callback, job);
            }

            allDone.Wait();
            Console.WriteLine("  All 5 WaitCallback jobs completed.\n");
        }

        static void ProcessJob(object? state)
        {
            JobRequest job = (JobRequest)state!;
            try
            {
                Thread current = Thread.CurrentThread;
                Console.WriteLine(
                    $"  [Job #{job.JobId}] '{job.Description}' running on Thread #{current.ManagedThreadId} " +
                    $"(IsThreadPoolThread={current.IsThreadPoolThread}, IsBackground={current.IsBackground})");
                Thread.Sleep(60);
            }
            finally
            {
                job.DoneSignal.Signal();
            }
        }

        // 2. Modern strongly-typed QueueUserWorkItem<TState> + ManualResetEventSlim
        static void DemoGenericQueueUserWorkItemAndManualResetEvent()
        {
            Console.WriteLine("--- 2. Generic QueueUserWorkItem<TState> + ManualResetEventSlim ---");
            using ManualResetEventSlim reportReady = new ManualResetEventSlim(false);
            string generatedSummary = string.Empty;

            // Generic overload (introduced in .NET Core / available in .NET 10) avoids boxing value types
            // and casting from object.
            ThreadPool.QueueUserWorkItem(
                callBack: item =>
                {
                    Thread.Sleep(80);
                    generatedSummary = $"Summary for '{item.Region}' generated on Pool Thread #{Environment.CurrentManagedThreadId}.";
                    item.Signal.Set();
                },
                state: (Region: "North-America", Signal: reportReady),
                preferLocal: true);

            Console.WriteLine("  Main thread waiting on ManualResetEventSlim...");
            reportReady.Wait();
            Console.WriteLine($"  Result: {generatedSummary}\n");
        }

        static void PrintPoolSnapshot(string heading)
        {
            ThreadPool.GetMinThreads(out int minWorker, out int minIo);
            ThreadPool.GetMaxThreads(out int maxWorker, out int maxIo);
            ThreadPool.GetAvailableThreads(out int availWorker, out int availIo);

            Console.WriteLine($"[{heading}]");
            Console.WriteLine($"  ProcessorCount:        {Environment.ProcessorCount}");
            Console.WriteLine($"  MinThreads (W / IO):   {minWorker} / {minIo}");
            Console.WriteLine($"  MaxThreads (W / IO):   {maxWorker} / {maxIo}");
            Console.WriteLine($"  Available  (W / IO):   {availWorker} / {availIo}");
            Console.WriteLine($"  Active Pool Threads:   {ThreadPool.ThreadCount}, Completed Work Items: {ThreadPool.CompletedWorkItemCount}\n");
        }
    }
}
