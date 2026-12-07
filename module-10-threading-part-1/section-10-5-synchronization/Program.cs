using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace SynchronizationDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Module 10, Section 10-5: Synchronization ===\n");

            DemoRaceConditionVsLocks();
            DemoMonitorEnterAndTryEnter();
            DemoInterlocked();
            DemoMutexPoolAndNamedMutex();
            DemoSemaphoreSlim();
            DemoReaderWriterLockSlim();
            DemoThreadSafeListSnapshot();
            DemoSynchronizedSharedStreamWriter();

            Console.WriteLine("\nSection 10-5 demo complete.");
        }

        // 1. Race condition vs. classic lock, .NET 10 System.Threading.Lock, and [MethodImpl(Synchronized)]
        static void DemoRaceConditionVsLocks()
        {
            Console.WriteLine("--- 1. Race Condition vs. lock, .NET 10 System.Threading.Lock & [MethodImpl] ---");
            const int threadCount = 8;
            const int depositsPerThread = 500;
            const int expected = threadCount * depositsPerThread;

            BankAccount account = new BankAccount();

            void RunConcurrent(Action work)
            {
                Thread[] threads = new Thread[threadCount];
                for (int i = 0; i < threadCount; i++)
                {
                    threads[i] = new Thread(() =>
                    {
                        for (int n = 0; n < depositsPerThread; n++)
                        {
                            work();
                        }
                    });
                    threads[i].Start();
                }

                foreach (Thread t in threads)
                {
                    t.Join();
                }
            }

            RunConcurrent(() => account.DepositUnsafe(1));
            RunConcurrent(() => account.DepositWithClassicLock(1));
            RunConcurrent(() => account.DepositWithModernDotNet10Lock(1));
            RunConcurrent(() => account.DepositWithMethodImplAttribute(1));

            Console.WriteLine($"  Expected balance:                  {expected:N0}");
            Console.WriteLine($"  Unsafe (race condition!):          {account.UnsafeBalance:N0}");
            Console.WriteLine($"  Classic lock (object):             {account.ClassicLockedBalance:N0}");
            Console.WriteLine($"  [NET 10] System.Threading.Lock:    {account.ModernLockedBalance:N0}");
            Console.WriteLine($"  [MethodImpl(Synchronized)]:        {account.SynchronizedAttrBalance:N0}\n");
        }

        // 2. Monitor.Enter / Monitor.Exit & Monitor.TryEnter with timeout (Student Guide pp. 10-50 to 10-52)
        static void DemoMonitorEnterAndTryEnter()
        {
            Console.WriteLine("--- 2. Monitor.Enter / Monitor.Exit & Monitor.TryEnter(timeout) ---");
            object ledgerLock = new object();
            using ManualResetEventSlim holderAcquired = new ManualResetEventSlim(false);

            Thread slowHolder = new Thread(() =>
            {
                bool lockTaken = false;
                try
                {
                    Monitor.Enter(ledgerLock, ref lockTaken);
                    Console.WriteLine("  [Holder] Acquired ledgerLock via Monitor.Enter (holding for 250ms).");
                    holderAcquired.Set();
                    Thread.Sleep(250);
                }
                finally
                {
                    if (lockTaken)
                    {
                        Monitor.Exit(ledgerLock);
                        Console.WriteLine("  [Holder] Released ledgerLock via Monitor.Exit.");
                    }
                }
            });

            Thread impatientWorker = new Thread(() =>
            {
                holderAcquired.Wait();
                bool acquired = false;
                try
                {
                    // TryEnter returns false if the lock is not obtained within the timeout (SG p. 10-52).
                    acquired = Monitor.TryEnter(ledgerLock, millisecondsTimeout: 80);
                    Console.WriteLine(acquired
                        ? "  [Impatient] Acquired ledgerLock on first try."
                        : "  [Impatient] Monitor.TryEnter(80ms) timed out — avoiding indefinite block!");
                }
                finally
                {
                    if (acquired)
                    {
                        Monitor.Exit(ledgerLock);
                    }
                }
            });

            slowHolder.Start();
            impatientWorker.Start();
            slowHolder.Join();
            impatientWorker.Join();
            Console.WriteLine();
        }

        // 3. Interlocked atomic operations (Student Guide p. 10-44)
        static void DemoInterlocked()
        {
            Console.WriteLine("--- 3. Interlocked (Lock-Free Atomic Counters) ---");
            int atomicCounter = 0;
            long totalCents = 0;

            Thread[] workers = new Thread[6];
            for (int i = 0; i < workers.Length; i++)
            {
                workers[i] = new Thread(() =>
                {
                    for (int k = 0; k < 10_000; k++)
                    {
                        Interlocked.Increment(ref atomicCounter);
                        Interlocked.Add(ref totalCents, 25);
                    }
                });
                workers[i].Start();
            }

            foreach (Thread t in workers)
            {
                t.Join();
            }

            int previous = Interlocked.CompareExchange(ref atomicCounter, 999_999, 60_000);
            Console.WriteLine($"  Interlocked.Increment result:       {previous:N0} (expected 60,000)");
            Console.WriteLine($"  Interlocked.Add total cents:        {totalCents:N0} (expected 1,500,000)");
            Console.WriteLine($"  After CompareExchange(60k -> 999k): {atomicCounter:N0}\n");
        }

        // 4. Mutex: WaitAny across a pool of 3 payment gateways + WaitAll shutdown + Named Mutex
        //    (Student Guide pp. 10-53 to 10-58)
        static void DemoMutexPoolAndNamedMutex()
        {
            Console.WriteLine("--- 4. Mutex (WaitAny / WaitAll Pool & Named Cross-Process Mutex) ---");
            Mutex[] gatewayLocks = { new Mutex(), new Mutex(), new Mutex() };

            try
            {
                Thread[] payments = new Thread[5];
                for (int i = 0; i < payments.Length; i++)
                {
                    int paymentId = i + 1;
                    payments[i] = new Thread(() =>
                    {
                        int gatewayIndex = WaitHandle.WaitAny(gatewayLocks);
                        try
                        {
                            Console.WriteLine($"  [Payment #{paymentId}] Using Gateway #{gatewayIndex + 1}...");
                            Thread.Sleep(60);
                        }
                        finally
                        {
                            gatewayLocks[gatewayIndex].ReleaseMutex();
                        }
                    });
                    payments[i].Start();
                }

                foreach (Thread t in payments)
                {
                    t.Join();
                }

                // WaitAll acquires every mutex before performing a coordinated shutdown (SG p. 10-56).
                WaitHandle.WaitAll(gatewayLocks);
                try
                {
                    Console.WriteLine("  [Shutdown] Acquired all 3 gateway mutexes via WaitAll -> safe shutdown.");
                }
                finally
                {
                    foreach (Mutex m in gatewayLocks)
                    {
                        m.ReleaseMutex();
                    }
                }
            }
            finally
            {
                foreach (Mutex m in gatewayLocks)
                {
                    m.Dispose();
                }
            }

            // Named Mutex (cross-process capable, SG p. 10-58)
            string mutexName = $"AdvNET_Demo_LedgerLock_{Environment.ProcessId}";
            using Mutex namedMutex = new Mutex(initiallyOwned: false, name: mutexName, out bool createdNew);
            if (namedMutex.WaitOne(TimeSpan.FromSeconds(1)))
            {
                try
                {
                    Console.WriteLine($"  [Named Mutex] Acquired '{mutexName}' (createdNew={createdNew}).\n");
                }
                finally
                {
                    namedMutex.ReleaseMutex();
                }
            }
        }

        // 5. SemaphoreSlim: bounding concurrency to N slots (Student Guide p. 10-44)
        static void DemoSemaphoreSlim()
        {
            Console.WriteLine("--- 5. SemaphoreSlim (Limiting Concurrent Resource Access to 2) ---");
            using SemaphoreSlim dbPool = new SemaphoreSlim(initialCount: 2, maxCount: 2);
            int activeConnections = 0;
            int peakConnections = 0;
            object statsLock = new object();

            Thread[] clients = new Thread[6];
            for (int i = 0; i < clients.Length; i++)
            {
                int clientId = i + 1;
                clients[i] = new Thread(() =>
                {
                    dbPool.Wait();
                    try
                    {
                        int current = Interlocked.Increment(ref activeConnections);
                        lock (statsLock)
                        {
                            if (current > peakConnections)
                            {
                                peakConnections = current;
                            }
                        }

                        Console.WriteLine($"  [Client #{clientId}] Entered DB pool (active={current}/2).");
                        Thread.Sleep(70);
                    }
                    finally
                    {
                        Interlocked.Decrement(ref activeConnections);
                        dbPool.Release();
                    }
                });
                clients[i].Start();
            }

            foreach (Thread t in clients)
            {
                t.Join();
            }

            Console.WriteLine($"  Peak concurrent connections observed: {peakConnections} (max allowed: 2).\n");
        }

        // 6. ReaderWriterLockSlim: multiple concurrent readers, exclusive writer (Student Guide p. 10-44)
        static void DemoReaderWriterLockSlim()
        {
            Console.WriteLine("--- 6. ReaderWriterLockSlim (Concurrent Readers, Exclusive Writer) ---");
            using ReaderWriterLockSlim rwLock = new ReaderWriterLockSlim();
            Dictionary<string, decimal> rateTable = new Dictionary<string, decimal>
            {
                ["EUR"] = 1.08m,
                ["GBP"] = 1.27m
            };

            Thread writer = new Thread(() =>
            {
                Thread.Sleep(30);
                rwLock.EnterWriteLock();
                try
                {
                    Console.WriteLine("  [Writer] Entered exclusive write lock -> updating EUR rate to 1.10.");
                    Thread.Sleep(60);
                    rateTable["EUR"] = 1.10m;
                }
                finally
                {
                    rwLock.ExitWriteLock();
                }
            });

            Thread[] readers = new Thread[3];
            for (int i = 0; i < readers.Length; i++)
            {
                int readerId = i + 1;
                readers[i] = new Thread(() =>
                {
                    for (int round = 1; round <= 2; round++)
                    {
                        rwLock.EnterReadLock();
                        try
                        {
                            Console.WriteLine($"  [Reader #{readerId}] Round {round}: EUR = {rateTable["EUR"]:F2}");
                            Thread.Sleep(45);
                        }
                        finally
                        {
                            rwLock.ExitReadLock();
                        }
                    }
                });
                readers[i].Start();
            }

            writer.Start();
            writer.Join();
            foreach (Thread r in readers)
            {
                r.Join();
            }

            Console.WriteLine();
        }

        // 7. Thread-safe access to a standard List<T> via lock + ToArray() snapshot
        //    (Student Guide pp. 10-60 to 10-62)
        static void DemoThreadSafeListSnapshot()
        {
            Console.WriteLine("--- 7. Thread-Safe List<T> Using lock + ToArray() Snapshot ---");
            List<string> auditEvents = new List<string>();

            void RecordEvents(object? tag)
            {
                for (int i = 1; i <= 3; i++)
                {
                    lock (auditEvents)
                    {
                        auditEvents.Add($"{tag}-Event-{i}");
                    }

                    Thread.Sleep(15);
                }

                // Copy to an array inside the lock so we do NOT hold the lock during enumeration.
                string[] snapshot;
                lock (auditEvents)
                {
                    snapshot = auditEvents.ToArray();
                }

                Console.WriteLine($"  [{tag}] Enumerated snapshot safely ({snapshot.Length} items).");
            }

            Thread t1 = new Thread(RecordEvents);
            Thread t2 = new Thread(RecordEvents);
            t1.Start("Billing");
            t2.Start("Shipping");
            t1.Join();
            t2.Join();
            Console.WriteLine($"  Final auditEvents count: {auditEvents.Count}\n");
        }

        // 8. Synchronizing writes to a shared StreamWriter via Monitor.Enter / Monitor.Exit
        //    (Models the exact pattern students apply in Lab 10.2 SharedLocks, using a Ledger domain.)
        static void DemoSynchronizedSharedStreamWriter()
        {
            Console.WriteLine("--- 8. Shared StreamWriter Synchronized with Monitor.Enter/Exit ---");
            string tempLogPath = Path.Combine(Path.GetTempPath(), $"AdvNET_AuditLedger_{Guid.NewGuid():N}.txt");

            try
            {
                using (StreamWriter sharedWriter = new StreamWriter(tempLogPath))
                {
                    Thread[] tellers = new Thread[4];
                    for (int i = 0; i < tellers.Length; i++)
                    {
                        int tellerId = i + 1;
                        tellers[i] = new Thread(() =>
                        {
                            for (int tx = 1; tx <= 5; tx++)
                            {
                                string line = $"Teller-{tellerId} | Tx#{tx:D2} | Amount=${tx * 10}";
                                bool lockTaken = false;
                                try
                                {
                                    Monitor.Enter(sharedWriter, ref lockTaken);
                                    sharedWriter.WriteLine(line);
                                }
                                finally
                                {
                                    if (lockTaken)
                                    {
                                        Monitor.Exit(sharedWriter);
                                    }
                                }
                            }
                        });
                        tellers[i].Start();
                    }

                    foreach (Thread t in tellers)
                    {
                        t.Join();
                    }
                }

                string[] writtenLines = File.ReadAllLines(tempLogPath);
                Console.WriteLine($"  4 teller threads safely wrote {writtenLines.Length} complete lines (expected 20).");
                Console.WriteLine($"  Sample lines: \"{writtenLines[0]}\" ... \"{writtenLines[^1]}\"");
            }
            finally
            {
                if (File.Exists(tempLogPath))
                {
                    File.Delete(tempLogPath);
                }
            }
        }
    }
}
