using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ConcurrentCollectionsDemo
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Module 12, Section 12-4: Concurrent Collections ===\n");

            DemoConcurrentStack();
            DemoConcurrentQueue();
            DemoConcurrentBag();
            DemoConcurrentDictionary();
            await DemoBlockingCollectionProducerConsumer();

            Console.WriteLine("\nSection 12-4 demo complete.");
        }

        // 1. ConcurrentStack<T> (LIFO) + IProducerConsumerCollection<T> (Student Guide pp. 12-28 to 12-29)
        static void DemoConcurrentStack()
        {
            Console.WriteLine("--- 1. ConcurrentStack<T> (LIFO & IProducerConsumerCollection<T>) ---");
            ConcurrentStack<string> undoStack = new ConcurrentStack<string>();

            // Push from parallel workers safely without any external lock
            Parallel.For(1, 7, i => undoStack.Push($"Edit-{i}"));

            // Also implements IProducerConsumerCollection<T> (TryAdd / TryTake, SG p. 12-28)
            IProducerConsumerCollection<string> pc = undoStack;
            pc.TryAdd("Edit-Final");

            List<string> popped = new List<string>();
            while (undoStack.TryPop(out string? item))
            {
                popped.Add(item);
            }

            Console.WriteLine($"  Popped {popped.Count} items (top was '{popped[0]}'): {string.Join(" -> ", popped)}\n");
        }

        // 2. ConcurrentQueue<T> (FIFO) (Student Guide p. 12-27)
        static void DemoConcurrentQueue()
        {
            Console.WriteLine("--- 2. ConcurrentQueue<T> (Thread-Safe FIFO Queue) ---");
            ConcurrentQueue<string> ticketQueue = new ConcurrentQueue<string>();

            // Single producer enqueues in order, multiple consumers drain concurrently
            for (int i = 1; i <= 8; i++)
            {
                ticketQueue.Enqueue($"Ticket-#{i:D2}");
            }

            int dequeuedCount = 0;
            Parallel.For(0, 4, workerId =>
            {
                while (ticketQueue.TryDequeue(out string? ticket))
                {
                    Interlocked.Increment(ref dequeuedCount);
                    Console.WriteLine($"  [Agent {workerId + 1}] Claimed {ticket}");
                }
            });

            Console.WriteLine($"  Total tickets claimed without duplicates: {dequeuedCount} (remaining={ticketQueue.Count})\n");
        }

        // 3. ConcurrentBag<T> (Unordered, optimized for threads that both produce & consume)
        static void DemoConcurrentBag()
        {
            Console.WriteLine("--- 3. ConcurrentBag<T> (Unordered, Thread-Local Optimized) ---");
            ConcurrentBag<int> sensorReadings = new ConcurrentBag<int>();

            Parallel.For(1, 21, i =>
            {
                sensorReadings.Add(i * 10);
            });

            int takenCount = 0;
            while (sensorReadings.TryTake(out _))
            {
                takenCount++;
            }

            Console.WriteLine($"  Added 20 sensor readings concurrently and drained all {takenCount} via TryTake().\n");
        }

        // 4. ConcurrentDictionary<TKey, TValue> (TryAdd, GetOrAdd, AddOrUpdate, TryUpdate, TryRemove)
        static void DemoConcurrentDictionary()
        {
            Console.WriteLine("--- 4. ConcurrentDictionary<TKey, TValue> (Atomic Keyed Aggregation) ---");
            string[] regions = { "East", "West", "Central", "South" };
            ConcurrentDictionary<string, int> ordersByRegion = new ConcurrentDictionary<string, int>();

            // 400 parallel orders aggregated safely with AddOrUpdate (no manual lock needed!)
            Parallel.For(0, 400, i =>
            {
                string region = regions[i % regions.Length];
                ordersByRegion.AddOrUpdate(
                    key: region,
                    addValue: 1,
                    updateValueFactory: (_, existing) => existing + 1);
            });

            // GetOrAdd creates a default entry only if absent
            int northCount = ordersByRegion.GetOrAdd("North", 0);
            bool removedNorth = ordersByRegion.TryRemove("North", out _);

            foreach (KeyValuePair<string, int> kvp in ordersByRegion.OrderBy(k => k.Key))
            {
                Console.WriteLine($"  Region {kvp.Key,-8}: {kvp.Value} orders");
            }
            Console.WriteLine($"  GetOrAdd('North') returned {northCount}; TryRemove('North')={removedNorth}\n");
        }

        // 5. BlockingCollection<T>: Bounded Producer-Consumer Pipeline
        static async Task DemoBlockingCollectionProducerConsumer()
        {
            Console.WriteLine("--- 5. BlockingCollection<T> (Bounded Producer-Consumer Pipeline) ---");

            // Bounded capacity = 4: producers automatically throttle (block) if consumers fall behind!
            using BlockingCollection<WorkOrder> orderPipeline = new BlockingCollection<WorkOrder>(boundedCapacity: 4);

            // Launch 2 consumer tasks using GetConsumingEnumerable()
            int totalFulfilled = 0;
            Task[] consumers = Enumerable.Range(1, 2).Select(consumerId => Task.Run(() =>
            {
                foreach (WorkOrder order in orderPipeline.GetConsumingEnumerable())
                {
                    Thread.Sleep(35); // Simulate fulfillment work
                    Interlocked.Increment(ref totalFulfilled);
                    Console.WriteLine($"  [Consumer {consumerId}] Fulfilled Order #{order.OrderId:D2} ({order.Region}, ${order.Amount:F2})");
                }
                Console.WriteLine($"  [Consumer {consumerId}] Pipeline completed — shutting down.");
            })).ToArray();

            // Producer adds 8 orders, then signals CompleteAdding() so consumers exit gracefully.
            Task producer = Task.Run(() =>
            {
                string[] regions = { "East", "West", "Central" };
                for (int i = 1; i <= 8; i++)
                {
                    WorkOrder order = new WorkOrder(i, regions[i % regions.Length], 50m + i * 12.5m);
                    orderPipeline.Add(order);
                    Console.WriteLine($"  [Producer]   Queued Order #{order.OrderId:D2} (buffer count={orderPipeline.Count}/4)");
                    Thread.Sleep(10);
                }

                orderPipeline.CompleteAdding();
                Console.WriteLine("  [Producer]   Called CompleteAdding().");
            });

            await producer;
            await Task.WhenAll(consumers);
            Console.WriteLine($"  Pipeline finished cleanly: {totalFulfilled} orders fulfilled.");
        }
    }
}
