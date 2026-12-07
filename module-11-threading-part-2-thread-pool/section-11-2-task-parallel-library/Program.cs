using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace TaskParallelLibraryDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 11, Section 11-2: Using the Task Parallel Library (TPL) ===\n");

            DemoCreatingTasksAndTaskRunVsStartNew();
            DemoReturningValuesWithTaskOfT();
            DemoAttachedChildTasks();
            DemoOrderFulfillmentPipelineWithContinuationsAndWhenAllWhenAny();
            DemoTaskFromResultMocking();
            DemoLongRunningTask();
            DemoCancellationAndAggregateException();

            Console.WriteLine("\nSection 11-2 demo complete.");
        }

        // 1. Creating Tasks: Task.Factory.StartNew, new Task().Start(), and Task.Run
        //    (Student Guide pp. 11-11 to 11-16)
        static void DemoCreatingTasksAndTaskRunVsStartNew()
        {
            Console.WriteLine("--- 1. Creating Tasks: StartNew, Constructor+Start, and Task.Run ---");

            // Way A: Task.Factory.StartNew with state object (SG p. 11-14)
            Task t1 = Task.Factory.StartNew(state =>
            {
                string code = (string)state!;
                string reversed = new string(code.Reverse().ToArray());
                Console.WriteLine($"  [StartNew + state] '{code}' reversed -> '{reversed}' (PoolThread={Thread.CurrentThread.IsThreadPoolThread})");
            }, "ORDER-901");

            // Way B: Task constructor + explicit Start() (SG p. 11-16)
            Task t2 = new Task(state =>
            {
                BatchRange range = (BatchRange)state!;
                int sum = 0;
                for (int i = range.Start; i <= range.End; i++) sum += i;
                Console.WriteLine($"  [new Task + Start] Sum({range.Start}..{range.End}) = {sum}");
            }, new BatchRange(1, 100));
            t2.Start();

            // Way C: Task.Run (preferred modern default in .NET 10)
            // [NET 10 NOTE]: Prefer Task.Run over Task.Factory.StartNew for general work!
            // Task.Run uses safe defaults (TaskScheduler.Default, DenyChildAttach) AND
            // automatically unwraps async lambdas (Func<Task>) instead of returning Task<Task>.
            Task t3 = Task.Run(async () =>
            {
                await Task.Delay(50);
                Console.WriteLine("  [Task.Run + async lambda] Automatically unwrapped to a single Task!");
            });

            Task.WaitAll(t1, t2, t3);
            Console.WriteLine();
        }

        // 2. Returning values with Task<TResult> (Student Guide pp. 11-17 to 11-19)
        static void DemoReturningValuesWithTaskOfT()
        {
            Console.WriteLine("--- 2. Returning Values with Task<TResult> ---");

            static int SumRange(int start, int end)
            {
                int sum = 0;
                for (int i = start; i <= end; i++)
                {
                    sum += i;
                }
                Thread.Sleep(40);
                return sum;
            }

            Task<int> part1 = Task.Run(() => SumRange(1, 100));
            Task<int> part2 = Task.Run(() => SumRange(101, 200));
            Task<int> part3 = Task.Run(() => SumRange(201, 300));

            // Accessing .Result blocks if the task is not yet finished (SG p. 11-17).
            int grandTotal = part1.Result + part2.Result + part3.Result;
            Console.WriteLine($"  Partial results: {part1.Result} + {part2.Result} + {part3.Result} = {grandTotal:N0}\n");
        }

        // 3. Parent-child task hierarchy using AttachedToParent (Student Guide pp. 11-21 to 11-22)
        static void DemoAttachedChildTasks()
        {
            Console.WriteLine("--- 3. Parent-Child Tasks (TaskCreationOptions.AttachedToParent) ---");

            // Note: AttachedToParent requires Task.Factory.StartNew on the parent because
            // Task.Run passes TaskCreationOptions.DenyChildAttach by default.
            Task parent = Task.Factory.StartNew(() =>
            {
                Console.WriteLine("  [Parent] Spawning attached child task...");
                Task.Factory.StartNew(() =>
                {
                    Thread.Sleep(100);
                    Console.WriteLine("  [Child]  Finished work.");
                }, TaskCreationOptions.AttachedToParent);
                Console.WriteLine("  [Parent] Parent body returned (Wait() will still wait for child).");
            });

            parent.Wait();
            Console.WriteLine("  [Main]   parent.Wait() returned AFTER child completed.\n");
        }

        // 4. Multi-stage pipeline using ContinueWith, Task.WhenAll, and Task.WhenAny
        //    (Models the exact orchestration patterns used in Lab 11.2 on an Order Fulfillment domain)
        static void DemoOrderFulfillmentPipelineWithContinuationsAndWhenAllWhenAny()
        {
            Console.WriteLine("--- 4. ContinueWith, Task.WhenAll & Task.WhenAny (Order Fulfillment) ---");

            // Stage 1: Validate order -> ContinueWith reserves inventory
            Task<string> validateTask = Task.Run(() =>
            {
                Thread.Sleep(60);
                Console.WriteLine("  [Stage 1] Order #4821 validated.");
                return "ORD-4821";
            });

            Task reserveTask = validateTask.ContinueWith(prev =>
            {
                Thread.Sleep(50);
                Console.WriteLine($"  [Stage 2] Inventory reserved for {prev.Result}.");
            }, TaskContinuationOptions.OnlyOnRanToCompletion);

            reserveTask.Wait();

            // Stage 3: Fan-out to 3 carrier quote providers concurrently; react to first with WhenAny,
            //          then wait for all with WhenAll + ContinueWith.
            string[] carriers = { "FastShip", "MetroFreight", "AeroPost" };
            List<Task<string>> quoteTasks = new List<Task<string>>();

            foreach (string carrier in carriers)
            {
                string currentCarrier = carrier;
                quoteTasks.Add(Task.Run(() =>
                {
                    int latencyMs = Random.Shared.Next(50, 180);
                    Thread.Sleep(latencyMs);
                    decimal price = Math.Round(12m + (decimal)Random.Shared.NextDouble() * 15m, 2);
                    return $"{currentCarrier}: ${price:F2} ({latencyMs}ms)";
                }));
            }

            // WhenAny completes as soon as the fastest carrier responds (SG p. 11-28)
            Task<Task<string>> fastestTask = Task.WhenAny(quoteTasks);
            string fastestQuote = fastestTask.Result.Result;
            Console.WriteLine($"  [WhenAny] First quote arrived -> {fastestQuote}");

            // WhenAll + ContinueWith runs after all 3 quotes finish (SG p. 11-26)
            Task summaryTask = Task.WhenAll(quoteTasks).ContinueWith(all =>
            {
                Console.WriteLine("  [WhenAll] All carrier quotes received:");
                foreach (string quote in all.Result)
                {
                    Console.WriteLine($"            - {quote}");
                }
            });

            summaryTask.Wait();
            Console.WriteLine();
        }

        // 5. Task.FromResult for unit testing / mocking (Student Guide pp. 11-29 to 11-30)
        static void DemoTaskFromResultMocking()
        {
            Console.WriteLine("--- 5. Task.FromResult<T> for Mocking Async Interfaces ---");
            IExchangeRateService fx = new MockExchangeRateService();
            Task<decimal> rateTask = fx.GetRateAsync("USD/EUR");
            Console.WriteLine($"  Mock USD/EUR rate = {rateTask.Result} (Status={rateTask.Status}, IsCompletedSuccessfully={rateTask.IsCompletedSuccessfully})\n");
        }

        // 6. TaskCreationOptions.LongRunning allocates a dedicated non-pool thread (Student Guide p. 11-31)
        static void DemoLongRunningTask()
        {
            Console.WriteLine("--- 6. TaskCreationOptions.LongRunning (Dedicated Thread) ---");
            Task longTask = Task.Factory.StartNew(() =>
            {
                Console.WriteLine(
                    $"  [LongRunning] Thread #{Environment.CurrentManagedThreadId}: " +
                    $"IsThreadPoolThread={Thread.CurrentThread.IsThreadPoolThread}, " +
                    $"IsBackground={Thread.CurrentThread.IsBackground}");
                Thread.Sleep(40);
            }, TaskCreationOptions.LongRunning);

            longTask.Wait();
            Console.WriteLine();
        }

        // 7. Cooperative Cancellation & AggregateException handling
        static void DemoCancellationAndAggregateException()
        {
            Console.WriteLine("--- 7. Task Cancellation & AggregateException Handling ---");

            // Part A: Canceling a Task with CancellationTokenSource
            using CancellationTokenSource cts = new CancellationTokenSource();
            Task cancellable = Task.Run(() =>
            {
                for (int i = 1; i <= 20; i++)
                {
                    cts.Token.ThrowIfCancellationRequested();
                    Thread.Sleep(30);
                }
            }, cts.Token);

            Thread.Sleep(75);
            cts.Cancel();

            try
            {
                cancellable.Wait();
            }
            catch (AggregateException aggEx)
            {
                aggEx.Flatten().Handle(ex =>
                {
                    if (ex is OperationCanceledException)
                    {
                        Console.WriteLine($"  [Cancellation] Handled {ex.GetType().Name} (Task.Status={cancellable.Status}).");
                        return true;
                    }
                    return false;
                });
            }

            // Part B: Multiple faults collected in AggregateException
            Task faultA = Task.Run(() => throw new InvalidOperationException("Disk quota exceeded"));
            Task faultB = Task.Run(() => throw new ArgumentOutOfRangeException("pageSize", "Must be > 0"));

            try
            {
                Task.WaitAll(faultA, faultB);
            }
            catch (AggregateException aggEx)
            {
                Console.WriteLine($"  [AggregateException] Caught {aggEx.Flatten().InnerExceptions.Count} inner exceptions:");
                foreach (Exception inner in aggEx.Flatten().InnerExceptions)
                {
                    Console.WriteLine($"    - {inner.GetType().Name}: {inner.Message}");
                }
            }
        }
    }
}
