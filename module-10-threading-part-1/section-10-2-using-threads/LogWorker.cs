using System;
using System.Threading;

namespace UsingThreadsDemo
{
    class LogWorker
    {
        private static readonly string[] SampleLogEntries =
        {
            "2026-04-01 08:00:01 INFO  Service started on port 5000",
            "2026-04-01 08:01:14 INFO  Cache warmed with 420 entries",
            "2026-04-01 08:02:47 WARN  Disk usage reached 82% on volume D:",
            "2026-04-01 08:03:09 ERROR Timeout connecting to billing gateway",
            "2026-04-01 08:04:22 INFO  Retry succeeded on billing gateway"
        };

        // Volatile fields for class-level polling return (Student Guide §10-2, p. 10-13).
        // 'volatile' prevents the compiler/CPU from caching the field in a register across threads.
        public volatile bool HasCompleted = false;
        public volatile string? FoundLine = null;

        // Event for event-based completion notification (Student Guide §10-2, p. 10-11).
        public event Action<string>? SearchFinished;

        // Signature matches ThreadStart: void ()
        public void CountMultiplesOfThree()
        {
            // Local variable lives on THIS thread's private call stack.
            int localCount = 0;
            for (int i = 1; i <= 30; i++)
            {
                if (i % 3 == 0)
                {
                    localCount++;
                }
            }

            Console.WriteLine(
                $"  [Thread {Environment.CurrentManagedThreadId}] CountMultiplesOfThree finished: found {localCount} values (1..30).");
        }

        // Signature matches ParameterizedThreadStart: void (object?)
        public void SearchLogPolling(object? data)
        {
            string keyword = (string)(data ?? string.Empty);
            string? match = null;

            foreach (string entry in SampleLogEntries)
            {
                Thread.Sleep(40); // Simulate I/O latency
                if (entry.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                {
                    match = entry;
                    break;
                }
            }

            FoundLine = match ?? $"No entry matched '{keyword}'.";
            HasCompleted = true;
        }

        // Returns result via callback delegate passed inside state object.
        public void SearchLogWithCallback(object? data)
        {
            if (data is not LogSearchRequest request)
            {
                return;
            }

            string? match = null;
            foreach (string entry in SampleLogEntries)
            {
                Thread.Sleep(30);
                if (entry.Contains(request.Keyword, StringComparison.OrdinalIgnoreCase))
                {
                    match = entry;
                    break;
                }
            }

            string summary = match is not null
                ? $"Callback found [{request.Keyword}]: {match}"
                : $"Callback found no match for '{request.Keyword}'.";

            // Note: The callback executes ON THE WORKER THREAD, not on Main!
            request.CallWhenDone?.Invoke(summary);
        }

        // Returns result by raising a C# event from the worker thread.
        public void SearchLogWithEvent(object? data)
        {
            string keyword = (string)(data ?? string.Empty);
            Thread.Sleep(60);

            int hits = 0;
            foreach (string entry in SampleLogEntries)
            {
                if (entry.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                {
                    hits++;
                }
            }

            SearchFinished?.Invoke(
                $"Event notification: '{keyword}' matched {hits} log line(s) (raised on thread {Environment.CurrentManagedThreadId}).");
        }
    }
}
