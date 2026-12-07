using System;
using System.Threading;

namespace ManagingThreadsDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 10, Section 10-3: Managing Threads ===\n");

            DemoThreadPropertiesAndYield();
            DemoJoinAndTimeout();
            DemoInterruptTerminateVsContinue();
            DemoThreadStateBitmask();
            DemoAbortNotSupportedAndCooperativeCancellation();

            Console.WriteLine("\nSection 10-3 demo complete.");
        }

        // 1. Thread properties: Name, Priority, IsBackground, IsThreadPoolThread, Sleep(0), Yield()
        //    (Student Guide pp. 10-19 to 10-21, 10-31)
        static void DemoThreadPropertiesAndYield()
        {
            Console.WriteLine("--- 1. Thread Properties, Background Threads & Yield ---");

            void WorkerLoop()
            {
                Thread current = Thread.CurrentThread;
                Console.WriteLine(
                    $"  Started '{current.Name}': Priority={current.Priority}, " +
                    $"IsBackground={current.IsBackground}, IsThreadPoolThread={current.IsThreadPoolThread}");

                for (int step = 1; step <= 3; step++)
                {
                    // Yield relinquishes the remainder of the time slice to another ready thread
                    // on the same processor (Student Guide p. 10-31).
                    Thread.Yield();
                }

                Console.WriteLine($"  Finished '{current.Name}'.");
            }

            Thread t1 = new Thread(WorkerLoop)
            {
                Name = "Telemetry-High",
                Priority = ThreadPriority.AboveNormal,
                IsBackground = true
            };

            Thread t2 = new Thread(WorkerLoop)
            {
                Name = "Archive-Low",
                Priority = ThreadPriority.BelowNormal,
                IsBackground = true
            };

            // Foreground threads keep the process alive until finished;
            // background threads are terminated automatically when all foreground threads exit.
            t1.Start();
            t2.Start();
            t1.Join();
            t2.Join();
            Console.WriteLine();
        }

        // 2. Blocking until another thread completes with Join() and Join(timeout)
        //    (Student Guide p. 10-23)
        static void DemoJoinAndTimeout()
        {
            Console.WriteLine("--- 2. Thread.Join() and Join(timeout) ---");

            Thread initThread = new Thread(() =>
            {
                Console.WriteLine("  [InitThread] Loading configuration and warming caches...");
                Thread.Sleep(350);
                Console.WriteLine("  [InitThread] Initialization complete.");
            })
            {
                Name = "InitThread"
            };

            initThread.Start();

            // Poll with a short Join timeout so Main can report progress while waiting.
            int checks = 0;
            while (!initThread.Join(120))
            {
                checks++;
                Console.WriteLine($"  [Main] Join(120ms) timed out (check #{checks}) — still waiting...");
            }

            Console.WriteLine("  [Main] Join() returned true; proceeding with startup.\n");
        }

        // 3. Unblocking threads in WaitSleepJoin via Thread.Interrupt()
        //    Shows both Student Guide structures: terminate on interrupt (p. 10-25) vs continue (p. 10-26).
        static void DemoInterruptTerminateVsContinue()
        {
            Console.WriteLine("--- 3. Thread.Interrupt(): Terminate vs. Continue ---");

            // Version A: try/catch OUTSIDE the loop -> interrupt exits the worker.
            Thread terminatingWorker = new Thread(() =>
            {
                try
                {
                    for (int i = 1; i <= 5; i++)
                    {
                        Console.WriteLine($"  [TerminateWorker] Step {i}, sleeping...");
                        Thread.Sleep(400);
                    }
                }
                catch (ThreadInterruptedException)
                {
                    Console.WriteLine("  [TerminateWorker] Caught ThreadInterruptedException -> exiting cleanly.");
                }
            });

            terminatingWorker.Start();
            Thread.Sleep(120);
            terminatingWorker.Interrupt();
            terminatingWorker.Join();

            // Version B: try/catch INSIDE the loop -> interrupt wakes current sleep, loop continues.
            Thread resilientWorker = new Thread(() =>
            {
                for (int i = 1; i <= 3; i++)
                {
                    try
                    {
                        Console.WriteLine($"  [ResilientWorker] Step {i}, sleeping...");
                        Thread.Sleep(250);
                    }
                    catch (ThreadInterruptedException)
                    {
                        Console.WriteLine($"  [ResilientWorker] Interrupted during step {i} -> continuing next iteration.");
                    }
                }
            });

            resilientWorker.Start();
            Thread.Sleep(80);
            resilientWorker.Interrupt();
            resilientWorker.Join();
            Console.WriteLine();
        }

        // 4. Inspecting ThreadState bit flags (Student Guide pp. 10-32 to 10-34)
        static void DemoThreadStateBitmask()
        {
            Console.WriteLine("--- 4. ThreadState Bitmask Inspection ---");

            using ManualResetEventSlim gate = new ManualResetEventSlim(false);
            Thread t = new Thread(() =>
            {
                gate.Set();
                Thread.Sleep(250);
            })
            {
                IsBackground = true
            };

            Console.WriteLine($"  Before Start:   ThreadState = {t.ThreadState} (int={(int)t.ThreadState})");

            t.Start();
            gate.Wait();
            Thread.Sleep(40); // Allow thread to enter Thread.Sleep -> WaitSleepJoin

            ThreadState snapshot = t.ThreadState;
            bool exactEquals = snapshot == ThreadState.WaitSleepJoin;
            bool bitmaskCheck = (snapshot & ThreadState.WaitSleepJoin) == ThreadState.WaitSleepJoin;

            Console.WriteLine($"  While Sleeping: ThreadState = {snapshot} (int={(int)snapshot})");
            Console.WriteLine($"    snapshot == ThreadState.WaitSleepJoin               -> {exactEquals} (WRONG when Background flag is also set!)");
            Console.WriteLine($"    (snapshot & ThreadState.WaitSleepJoin) != 0         -> {bitmaskCheck} (CORRECT bitmask test)");

            t.Join();
            Console.WriteLine($"  After Join:     ThreadState = {t.ThreadState} (int={(int)t.ThreadState})\n");
        }

        // 5. [NET 10 NOTE]: Thread.Abort() throws PlatformNotSupportedException -> use CancellationTokenSource!
        static void DemoAbortNotSupportedAndCooperativeCancellation()
        {
            Console.WriteLine("--- 5. [NET 10 UPDATE] Thread.Abort() vs. Cooperative Cancellation ---");

            // Part A: Show what happens if legacy .NET Framework code calls Thread.Abort() on .NET 10.
            // [NET 10 NOTE]: Thread.Abort() (SYSLIB0006) and Thread.Suspend()/Resume() (SYSLIB0003)
            // are unsupported in .NET Core / .NET 5-10 because forcibly aborting a thread can corrupt
            // shared state and leave locks unreleased. Always use CancellationTokenSource instead.
            using ManualResetEventSlim legacyStarted = new ManualResetEventSlim(false);
            using ManualResetEventSlim legacyDone = new ManualResetEventSlim(false);

            Thread legacyThread = new Thread(() =>
            {
                legacyStarted.Set();
                legacyDone.Wait(500);
            });

            legacyThread.Start();
            legacyStarted.Wait();

            try
            {
#pragma warning disable SYSLIB0006 // Intentionally demonstrating runtime behavior on .NET 10
                legacyThread.Abort();
#pragma warning restore SYSLIB0006
            }
            catch (PlatformNotSupportedException ex)
            {
                Console.WriteLine($"  [NET 10] legacyThread.Abort() threw {ex.GetType().Name}:");
                Console.WriteLine($"           \"{ex.Message}\"");
            }
            finally
            {
                legacyDone.Set();
                legacyThread.Join();
            }

            // Part B: Modern .NET 10 cooperative cancellation using CancellationTokenSource.
            Console.WriteLine("\n  Modern replacement — CancellationTokenSource (cooperative cancellation):");
            using CancellationTokenSource cts = new CancellationTokenSource();

            Thread cooperativeWorker = new Thread(state =>
            {
                CancellationToken token = (CancellationToken)state!;
                try
                {
                    for (int step = 1; step <= 20; step++)
                    {
                        // Check cooperatively before each unit of work (or call token.ThrowIfCancellationRequested()).
                        if (token.IsCancellationRequested)
                        {
                            Console.WriteLine($"  [Worker] Cancellation noticed before step {step}; rolling back safely.");
                            break;
                        }

                        Console.WriteLine($"  [Worker] Processing chunk {step}...");
                        // WaitHandle.WaitOne responds immediately when Cancel() is called!
                        if (token.WaitHandle.WaitOne(100))
                        {
                            Console.WriteLine($"  [Worker] Woken immediately by CancellationToken during chunk {step}.");
                            break;
                        }
                    }
                }
                finally
                {
                    Console.WriteLine("  [Worker] finally block ran — resources released cleanly.");
                }
            });

            cooperativeWorker.Start(cts.Token);
            Thread.Sleep(260);

            Console.WriteLine("  [Main] Requesting cancellation via cts.Cancel()...");
            cts.Cancel();
            cooperativeWorker.Join();
        }
    }
}
