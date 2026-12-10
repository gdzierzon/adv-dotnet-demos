using System.Collections.Concurrent;
using System.Threading.Channels;

namespace ConcurrentCollectionsDemo;

/// <summary>
/// Section 12-4: Concurrent Collections &amp; Channels (.NET 10 Modern Style)
///   1. ConcurrentDictionary: check-then-act race vs. atomic AddOrUpdate
///   2. Async single-flight cache: ConcurrentDictionary + Lazy&lt;Task&lt;T&gt;&gt; (no Thread.Sleep)
///   3. ConcurrentQueue and ConcurrentStack: TryDequeue / TryPop
///   4. System.Threading.Channels: modern async producer/consumer pipeline
/// </summary>
class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Module 12, Section 12-4: Concurrent Collections & Channels (.NET 10) ===\n");

        DemoAddOrUpdate();
        await DemoAsyncGetOrAddCacheAsync();
        DemoQueueAndStack();
        await DemoChannelPipelineAsync();

        Console.WriteLine("Section 12-4 demo complete.");
    }

    // 1. Each single call on ConcurrentDictionary is thread-safe, but two calls in a row are NOT.
    static void DemoAddOrUpdate()
    {
        Console.WriteLine("--- 1. ConcurrentDictionary: check-then-act vs. AddOrUpdate ---");

        string[] regions = ["East", "West", "North", "South"];
        ConcurrentDictionary<string, int> unsafeCounts = new ConcurrentDictionary<string, int>();
        ConcurrentDictionary<string, int> safeCounts = new ConcurrentDictionary<string, int>();

        Parallel.For(0, 100_000, i =>
        {
            string region = regions[i % regions.Length];

            // ❌ Two separate calls: another thread can update between TryGetValue and indexer write.
            unsafeCounts.TryGetValue(region, out int current);
            unsafeCounts[region] = current + 1;

            // ✅ Single atomic call.
            safeCounts.AddOrUpdate(region, 1, (_, oldCount) => oldCount + 1);
        });

        Console.WriteLine("  Expected total orders: 100,000");
        Console.WriteLine($"  TryGetValue + indexer: {unsafeCounts.Values.Sum():N0}   <- lost updates");
        Console.WriteLine($"  AddOrUpdate:           {safeCounts.Values.Sum():N0}\n");
    }

    // 2. Async cache with ConcurrentDictionary + Lazy<Task<T>>:
    //    If 8 concurrent requests miss the cache at the exact same millisecond,
    //    the async DB/API call runs ONCE and all 8 callers await the exact same Task<string>!
    static async Task DemoAsyncGetOrAddCacheAsync()
    {
        Console.WriteLine("--- 2. Async single-flight cache: ConcurrentDictionary + Lazy<Task<T>> ---");

        int loadCount = 0;
        ConcurrentDictionary<int, Lazy<Task<string>>> cache = new();

        Task<string>[] callers = Enumerable.Range(1, 8).Select(async _ =>
        {
            Lazy<Task<string>> entry = cache.GetOrAdd(
                42,
                id => new Lazy<Task<string>>(() => LoadCustomerAsync(id, () => Interlocked.Increment(ref loadCount))));

            return await entry.Value; // all 8 callers await the exact same async fetch
        }).ToArray();

        string[] results = await Task.WhenAll(callers);

        Console.WriteLine($"  8 concurrent callers all received: \"{results[0]}\"");
        Console.WriteLine($"  Underlying async DB call ran only {loadCount} time(s) (no duplicate loads, no blocked threads).\n");
    }

    static async Task<string> LoadCustomerAsync(int id, Action onLoad)
    {
        onLoad();
        await Task.Delay(100); // non-blocking simulated DB/API call
        return $"Customer #{id}";
    }

    // 3. ConcurrentQueue (FIFO) and ConcurrentStack (LIFO):
    //    TryDequeue / TryPop return false instead of throwing when empty.
    static void DemoQueueAndStack()
    {
        Console.WriteLine("--- 3. ConcurrentQueue and ConcurrentStack ---");

        ConcurrentQueue<string> printQueue = new ConcurrentQueue<string>();
        Parallel.For(1, 6, i => printQueue.Enqueue($"Document {i}"));

        while (printQueue.TryDequeue(out string? document))
        {
            Console.WriteLine($"  Printing {document}");
        }

        ConcurrentStack<string> undoHistory = new ConcurrentStack<string>();
        undoHistory.Push("Typed 'Hello'");
        undoHistory.Push("Made text bold");

        if (undoHistory.TryPop(out string? lastAction))
        {
            Console.WriteLine($"  Undo: {lastAction}");
        }

        Console.WriteLine("  (Use concurrent collections only when shared across threads/tasks.)\n");
    }

    // 4. System.Threading.Channels: modern async producer/consumer pipeline with backpressure.
    static async Task DemoChannelPipelineAsync()
    {
        Console.WriteLine("--- 4. Channels: async producer/consumer pipeline ---");

        Channel<WorkOrder> orders = Channel.CreateBounded<WorkOrder>(capacity: 3);

        Task producer = Task.Run(async () =>
        {
            for (int i = 1; i <= 6; i++)
            {
                WorkOrder order = new WorkOrder(i, "East", 50m * i);
                await orders.Writer.WriteAsync(order); // backpressure without blocking a thread
                Console.WriteLine($"  [Producer] Queued order {order.OrderId}");
            }
            orders.Writer.Complete();
        });

        await foreach (WorkOrder order in orders.Reader.ReadAllAsync())
        {
            await Task.Delay(100);
            Console.WriteLine($"  [Consumer]   Fulfilled order {order.OrderId} ({order.Amount:C})");
        }

        await producer;
        Console.WriteLine("  All orders fulfilled cleanly without blocking threads.\n");
    }
}
