using System;
using System.Threading;

namespace UsingThreadsDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 10, Section 10-2: Using Threads in .NET ===\n");
            Console.WriteLine($"Main thread ID: {Environment.CurrentManagedThreadId}\n");

            DemoExplicitDelegates();
            DemoCSharpThreadShortcuts();
            DemoPerThreadStackIsolation();
            DemoReturnDataViaVolatilePolling();
            DemoReturnDataViaCallback();
            DemoReturnDataViaEvent();

            Console.WriteLine("\nSection 10-2 demo complete.");
        }

        // 1. Explicit ThreadStart & ParameterizedThreadStart (Student Guide p. 10-10)
        static void DemoExplicitDelegates()
        {
            Console.WriteLine("--- 1. Explicit ThreadStart & ParameterizedThreadStart ---");
            LogWorker worker = new LogWorker();

            ThreadStart ts = new ThreadStart(worker.CountMultiplesOfThree);
            Thread workThread = new Thread(ts);
            Console.WriteLine($"  Before Start(): ThreadState = {workThread.ThreadState}");
            workThread.Start();
            workThread.Join();
            Console.WriteLine($"  After Join():   ThreadState = {workThread.ThreadState}");
            Console.WriteLine();
        }

        // 2. C# Thread Shortcuts: method group & lambda (Student Guide pp. 10-16 to 10-17)
        static void DemoCSharpThreadShortcuts()
        {
            Console.WriteLine("--- 2. C# Thread Shortcuts (Method Group & Lambda) ---");
            LogWorker worker = new LogWorker();

            // Implicit conversion to ThreadStart using method name
            Thread t1 = new Thread(worker.CountMultiplesOfThree);

            // Lambda expression captures parameters cleanly without casting from object
            int batchId = 42;
            Thread t2 = new Thread(() =>
            {
                Console.WriteLine(
                    $"  [Thread {Environment.CurrentManagedThreadId}] Lambda worker processing batch #{batchId}.");
            });

            t1.Start();
            t2.Start();
            t1.Join();
            t2.Join();
            Console.WriteLine();
        }

        // 3. Separate stack per thread (Student Guide p. 10-8)
        static void DemoPerThreadStackIsolation()
        {
            Console.WriteLine("--- 3. Independent Call Stack per Thread ---");
            void PrintSquares(object? label)
            {
                // 'total' is a local variable on each thread's own stack — never shared.
                int total = 0;
                for (int i = 1; i <= 5; i++)
                {
                    total += i * i;
                    Thread.Sleep(10);
                }

                Console.WriteLine(
                    $"  [{label}, Thread {Environment.CurrentManagedThreadId}] Private stack sum of squares = {total}");
            }

            Thread a = new Thread(PrintSquares);
            Thread b = new Thread(PrintSquares);
            a.Start("Worker-A");
            b.Start("Worker-B");
            a.Join();
            b.Join();
            Console.WriteLine();
        }

        // 4. Returning data via class-level volatile fields + polling (Student Guide p. 10-13)
        static void DemoReturnDataViaVolatilePolling()
        {
            Console.WriteLine("--- 4. Returning Data: Class-Level volatile Fields (Least Preferred) ---");
            LogWorker worker = new LogWorker();

            ParameterizedThreadStart pts = new ParameterizedThreadStart(worker.SearchLogPolling);
            Thread searchThread = new Thread(pts);
            searchThread.Start("ERROR");

            Console.Write("  Main polling worker");
            while (!worker.HasCompleted)
            {
                Console.Write(".");
                Thread.Sleep(30);
            }

            Console.WriteLine();
            Console.WriteLine($"  Result: {worker.FoundLine}");
            searchThread.Join();
            Console.WriteLine();
        }

        // 5. Returning data via callback delegate (Student Guide p. 10-15)
        static void DemoReturnDataViaCallback()
        {
            Console.WriteLine("--- 5. Returning Data: Callback Delegate ---");
            LogWorker worker = new LogWorker();

            LogSearchRequest request = new LogSearchRequest
            {
                Keyword = "WARN",
                CallWhenDone = new SearchCompletedCallback(DisplayCallbackResult)
            };

            Thread searchThread = new Thread(new ParameterizedThreadStart(worker.SearchLogWithCallback));
            searchThread.Start(request);
            searchThread.Join();
            Console.WriteLine();
        }

        static void DisplayCallbackResult(string summary)
        {
            Console.WriteLine($"  [Callback on Thread {Environment.CurrentManagedThreadId}] {summary}");
        }

        // 6. Returning data via event (Student Guide p. 10-11)
        static void DemoReturnDataViaEvent()
        {
            Console.WriteLine("--- 6. Returning Data: Worker Event ---");
            LogWorker worker = new LogWorker();
            worker.SearchFinished += message => Console.WriteLine($"  {message}");

            Thread searchThread = new Thread(worker.SearchLogWithEvent);
            searchThread.Start("INFO");
            searchThread.Join();
        }
    }
}
