using System.Collections.Concurrent;
using System.Threading.Channels;

namespace ConcurrentCollectionsDemo;

/// <summary>
/// Section 12-4: Concurrent Collections
///   1. ConcurrentDictionary: a thread-safe collection doesn't make "check then act" code safe — AddOrUpdate does
///   2. ConcurrentDictionary.GetOrAdd as a cache (and why Lazy&lt;T&gt; helps)
///   3. ConcurrentQueue and ConcurrentStack: use each type's own Try... methods
///   4. Channels: the modern async producer/consumer pipeline
/// </summary>
class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Module 12, Section 12-4: Concurrent Collections ===\n");

        DemoAddOrUpdate();
        DemoGetOrAddCache();
        DemoQueueAndStack();
        await DemoChannelPipeline();

        Console.WriteLine("Section 12-4 demo complete.");
    }

    // 1. Each single call on a ConcurrentDictionary is thread-safe. Two calls in a row are NOT.
    static void DemoAddOrUpdate()
    {
        Console.WriteLine("--- 1. ConcurrentDictionary: check-then-act vs. AddOrUpdate ---");

        string[] regions = { "East", "West", "North", "South" };
        ConcurrentDictionary<string, int> unsafeCounts = new ConcurrentDictionary<string, int>();
        ConcurrentDictionary<string, int> safeCounts = new ConcurrentDictionary<string, int>();

        Parallel.For(0, 100_000, i =>
        {
            string region = regions[i % regions.Length];

            // ❌ Two separate calls: another thread can update the count in between, and an order is lost.
            unsafeCounts.TryGetValue(region, out int current);
            unsafeCounts[region] = current + 1;

            // ✅ One atomic call: "add 1 if missing, otherwise old + 1".
            safeCounts.AddOrUpdate(region, 1, (key, oldCount) => oldCount + 1);
        });

        Console.WriteLine("  Expected total orders: 100,000");
        Console.WriteLine($"  TryGetValue + indexer: {unsafeCounts.Values.Sum():N0}   <- lost updates");
        Console.WriteLine($"  AddOrUpdate:           {safeCounts.Values.Sum():N0}\n");
    }

    // 2. GetOrAdd: "give me the value for this key, creating it only if it isn't there yet".
    static void DemoGetOrAddCache()
    {
        Console.WriteLine("--- 2. ConcurrentDictionary.GetOrAdd as a cache ---");

        // Plain GetOrAdd: if several threads miss the cache at the same moment, the factory can run more than once.
        int plainLoads = 0;
        ConcurrentDictionary<int, string> plainCache = new ConcurrentDictionary<int, string>();
        Parallel.For(0, 8, _ =>
            plainCache.GetOrAdd(42, id => LoadCustomer(id, ref plainLoads)));

        // Wrapping the value in Lazy<T> guarantees the expensive load runs once per key.
        int lazyLoads = 0;
        ConcurrentDictionary<int, Lazy<string>> lazyCache = new ConcurrentDictionary<int, Lazy<string>>();
        Parallel.For(0, 8, _ =>
        {
            Lazy<string> entry = lazyCache.GetOrAdd(42, id => new Lazy<string>(() => LoadCustomer(id, ref lazyLoads)));
            string customer = entry.Value;       // the first caller runs the load; everyone else gets the same result
        });

        Console.WriteLine("  8 threads asked for customer 42 at the same time:");
        Console.WriteLine($"  GetOrAdd(key, factory):       database load ran {plainLoads} time(s)  (only one result is kept)");
        Console.WriteLine($"  GetOrAdd + Lazy<T>:           database load ran {lazyLoads} time(s)\n");
    }

    static string LoadCustomer(int id, ref int loadCount)
    {
        Interlocked.Increment(ref loadCount);
        Thread.Sleep(100);                       // pretend this is a slow database query
        return $"Customer {id}";
    }

    // 3. ConcurrentQueue (first in, first out) and ConcurrentStack (last in, first out).
    //    Their "Try" methods return false instead of throwing when the collection is empty.
    static void DemoQueueAndStack()
    {
        Console.WriteLine("--- 3. ConcurrentQueue and ConcurrentStack ---");

        ConcurrentQueue<string> printQueue = new ConcurrentQueue<string>();
        Parallel.For(1, 6, i => printQueue.Enqueue($"Document {i}"));   // 5 threads add at once — safe

        while (printQueue.TryDequeue(out string? document))
        {
            Console.WriteLine($"  Printing {document}");
        }

        ConcurrentStack<string> undoHistory = new ConcurrentStack<string>();
        undoHistory.Push("Typed 'Hello'");
        undoHistory.Push("Made text bold");

        if (undoHistory.TryPop(out string? lastAction))      // Push / TryPop — not TryAdd / TryTake
        {
            Console.WriteLine($"  Undo: {lastAction}");
        }

        Console.WriteLine("  (Concurrent collections are slower than normal ones: use them only when threads share them.)\n");
    }

    // 4. A Channel connects a producer and a consumer. Neither blocks a thread while waiting,
    //    and a bounded channel makes a fast producer wait for a slow consumer.
    static async Task DemoChannelPipeline()
    {
        Console.WriteLine("--- 4. Channels: an async producer/consumer pipeline ---");

        Channel<WorkOrder> orders = Channel.CreateBounded<WorkOrder>(capacity: 3);   // at most 3 waiting orders

        Task producer = Task.Run(async () =>
        {
            for (int i = 1; i <= 6; i++)
            {
                WorkOrder order = new WorkOrder(i, "East", 50m * i);
                await orders.Writer.WriteAsync(order);      // waits (without blocking) if 3 orders are already waiting
                Console.WriteLine($"  [Producer] Queued order {order.OrderId}");
            }
            orders.Writer.Complete();                        // "no more orders are coming"
        });

        // The consumer reads until the producer calls Complete() and the channel is empty.
        await foreach (WorkOrder order in orders.Reader.ReadAllAsync())
        {
            await Task.Delay(100);                           // fulfilling an order takes a while
            Console.WriteLine($"  [Consumer]   Fulfilled order {order.OrderId} ({order.Amount:C})");
        }

        await producer;
        Console.WriteLine("  All orders fulfilled. (BlockingCollection<T> does the same job for thread-based code.)\n");
    }
}
