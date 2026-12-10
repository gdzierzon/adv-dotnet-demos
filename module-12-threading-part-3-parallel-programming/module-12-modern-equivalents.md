# Module 12 — Parallel Programming: Modern .NET 10 Equivalents

Good news: most of Module 12 is **still current**. `Parallel.For`, `Parallel.ForEach`, `Parallel.Invoke`, PLINQ and the concurrent collections work the same way on .NET 10 as they do in the Student Guide. This sheet fills in what the guide leaves out — when parallelism actually pays off, how to combine results safely — corrects a few out-of-date details, and introduces the newer tools: `Parallel.ForEachAsync` and `System.Threading.Channels`.

> **The key idea:** the `Parallel` class and PLINQ are for **CPU-bound** work — calculations that keep a processor busy. For many simultaneous **I/O** operations (web calls, file downloads, database queries), use `async`/`await` with `Task.WhenAll` or `Parallel.ForEachAsync` instead (Module 11).

---

## Quick reference

| Student Guide | .NET 10 | Status |
| :--- | :--- | :--- |
| `Parallel.For` / `Parallel.ForEach` | Same | ✅ Current |
| `ParallelLoopState.Break()` / `Stop()` | Same | ✅ Current |
| `Parallel.Invoke(new Action[] { ... })` | `Parallel.Invoke(MethodA, MethodB, () => ...)` | ✅ Current, simpler syntax |
| — | `ParallelOptions` (`MaxDegreeOfParallelism`, `CancellationToken`) | Add this |
| — | Thread-local aggregation overloads, `Interlocked` | Add this |
| — | `Parallel.ForEachAsync` (.NET 6+) for async loop bodies | New |
| `.AsParallel()`, `.AsOrdered()` | Same, plus `WithCancellation`, `WithDegreeOfParallelism`, `ForAll` | ✅ Current |
| "PLINQ doesn't work with LINQ to XML" | Works on any **in-memory** sequence, including XML; doesn't parallelize **database** queries | Corrected |
| PLINQ "cannot parallelize" operator list | Fewer restrictions today; measure | Updated |
| `ConcurrentBag` / `Queue` / `Stack` / `Dictionary` | Same | ✅ Current |
| `ConcurrentStack` with `TryAdd` / `TryTake` | `Push` / `TryPop` | Use the type's own methods |
| "Concurrent collections are linked lists" | Out of date for `ConcurrentQueue` and `ConcurrentBag` | Corrected |
| — | `ConcurrentDictionary.GetOrAdd` / `AddOrUpdate` | Add this |
| — | `System.Threading.Channels` for producer/consumer | New |

---

## 1. When parallelism pays off

Splitting work across cores has a fixed cost: partitioning the data, scheduling tasks and merging the results. So:

- **Cheap work per item** (a comparison, a small calculation) is often **slower** in parallel.
- **Expensive work per item** (prime testing, image processing, hashing, parsing large records) gets a real speed-up.
- Always **measure** before and after, with `Stopwatch` or a benchmarking library such as BenchmarkDotNet.

```csharp
var sw = Stopwatch.StartNew();
int count = numbers.AsParallel().Count(IsPrime);
Console.WriteLine($"{count} primes in {sw.ElapsedMilliseconds} ms");
```

> When you time code, don't call `Console.WriteLine` inside the loop body. Console output is serialized, so it dominates the measurement. Printing inside the loop is fine when you only want to *see* the execution order.

## 2. `Parallel.For` and `Parallel.ForEach` (§12-2)

These work just as the guide shows. Two things to add: options, and blocking.

```csharp
var options = new ParallelOptions
{
    MaxDegreeOfParallelism = Environment.ProcessorCount,   // cap the number of concurrent workers
    CancellationToken = token                              // allow cancellation
};

Parallel.ForEach(imageFiles, options, file =>
{
    ResizeImage(file);
});
```

The `Parallel` methods **block the calling thread** until every iteration is done. In a UI app, wrap the call so the window stays responsive:

```csharp
await Task.Run(() => Parallel.ForEach(imageFiles, options, ResizeImage));
```

If any iteration throws, the loop finishes and then throws an `AggregateException` that contains all the exceptions.

## 3. Combining results safely (not in the guide)

This is the most common bug in parallel loops:

```csharp
// ❌ Race condition: many threads update 'total' at the same time, and updates get lost
long total = 0;
Parallel.For(0, orders.Length, i => total += orders[i].Quantity);
```

Three correct options:

✅ **Option 1: `Interlocked`** — simple, fine for occasional updates.

```csharp
long total = 0;
Parallel.For(0, orders.Length, i => Interlocked.Add(ref total, orders[i].Quantity));
```

✅ **Option 2: thread-local subtotals** — fastest. Each worker keeps its own subtotal, and the subtotals are combined once per worker at the end.

```csharp
long total = 0;
Parallel.For(0, orders.Length,
    () => 0L,                                                        // localInit: each worker starts at 0
    (i, loopState, subtotal) => subtotal + orders[i].Quantity,       // body: add to this worker's subtotal
    subtotal => Interlocked.Add(ref total, subtotal));               // localFinally: combine once per worker
```

✅ **Option 3: let PLINQ do it.**

```csharp
long total = orders.AsParallel().Sum(o => (long)o.Quantity);
```

## 4. Stopping a loop early (§12-2)

`Break()` and `Stop()` work as described in the guide. After the loop, `ParallelLoopResult` tells you what happened:

```csharp
ParallelLoopResult result = Parallel.For(0, readings.Length, (i, state) =>
{
    if (readings[i] < 0)
    {
        state.Break();          // finish every iteration before i, then stop
        return;
    }
    Analyze(readings[i]);
});

if (!result.IsCompleted)
{
    Console.WriteLine($"Stopped at reading {result.LowestBreakIteration}");
}
```

For "the user clicked Cancel", use a `CancellationToken` in `ParallelOptions` rather than `Stop()`.

## 5. `Parallel.Invoke` (§12-2)

No need to build an `Action[]` array — pass method names or lambdas directly:

```csharp
Parallel.Invoke(
    LoadCustomers,
    LoadProducts,
    () => LoadOrders(year: 2026));
```

If the methods are *async* (I/O-bound), use `await Task.WhenAll(LoadCustomersAsync(), LoadProductsAsync())` instead.

## 6. Async loop bodies: `Parallel.ForEachAsync` (.NET 6+)

This compiles, but it's a bug:

```csharp
// ❌ The async lambda becomes 'async void': the loop returns immediately,
//    before the downloads finish, and exceptions are lost
Parallel.ForEach(urls, async url => await DownloadAsync(url));
```

**.NET 10:** `Parallel.ForEachAsync` awaits each item and limits how many run at once:

```csharp
await Parallel.ForEachAsync(urls,
    new ParallelOptions { MaxDegreeOfParallelism = 4, CancellationToken = token },
    async (url, ct) =>
    {
        string html = await httpClient.GetStringAsync(url, ct);
        await File.WriteAllTextAsync(FileNameFor(url), html, ct);
    });
```

## 7. PLINQ (§12-3)

The basics are unchanged:

```csharp
var largeOrders = orders
    .AsParallel()
    .Where(o => CalculateRiskScore(o) > 0.8)   // expensive per item, so PLINQ helps
    .ToList();
```

Useful additions:

| Method | Purpose |
| :--- | :--- |
| `.AsOrdered()` | Keep results in source order (costs extra) |
| `.WithDegreeOfParallelism(n)` | Limit the number of cores used |
| `.WithCancellation(token)` | Allow cancellation |
| `.ForAll(action)` | Process results in parallel without merging them back to one thread |
| `.AsSequential()` | Switch back to normal LINQ for the rest of the query |

**What PLINQ works on:** any in-memory `IEnumerable<T>` — arrays, lists, and LINQ to XML sequences such as `doc.Descendants("Order")`. It does **not** parallelize database queries: calling `.AsParallel()` on an EF Core `IQueryable` loads the whole table into memory first and then filters it there.

**Operator limitations:** the guide's list of operators that "cannot be parallelized" comes from early .NET 4. PLINQ handles more of them today, and only falls back to running sequentially for certain query shapes. The underlying advice still holds: operators like `OrderBy`, `GroupBy`, `Distinct` and `Join` add overhead, so measure.

## 8. Concurrent collections (§12-4)

The collections in `System.Collections.Concurrent` are all still current. Notes:

- **`ConcurrentDictionary<TKey,TValue>` is the one you'll use most** — shared caches and lookup tables.
- Use them **only when threads share the collection**. In single-threaded code, the normal collections are faster.
- The guide's remark that they are implemented as linked lists is out of date: `ConcurrentQueue<T>` has used arrays internally since .NET Core 2.0, and `ConcurrentBag<T>` keeps a separate list per thread.

### Use each collection's own methods

The guide calls `TryAdd`/`TryTake` on a `ConcurrentStack`. Those come from the `IProducerConsumerCollection<T>` interface and are hidden on the class itself, so they won't compile on a `ConcurrentStack<T>` variable. Use the stack's own methods:

```csharp
var undo = new ConcurrentStack<string>();
undo.Push("Typed 'Hello'");

if (undo.TryPop(out string? lastAction))
{
    Console.WriteLine($"Undoing: {lastAction}");
}
```

| Collection | Add | Remove |
| :--- | :--- | :--- |
| `ConcurrentStack<T>` | `Push` | `TryPop` |
| `ConcurrentQueue<T>` | `Enqueue` | `TryDequeue` |
| `ConcurrentBag<T>` | `Add` | `TryTake` |
| `ConcurrentDictionary<K,V>` | `TryAdd`, `GetOrAdd`, `AddOrUpdate` | `TryRemove` |

### A thread-safe collection doesn't make your code thread-safe

Each single call is safe, but two calls in a row are not:

```csharp
// ❌ Race: another thread can add the key between the check and the add
if (!wordCounts.ContainsKey(word))
    wordCounts[word] = 0;
wordCounts[word]++;

// ✅ One atomic call
wordCounts.AddOrUpdate(word, 1, (_, oldCount) => oldCount + 1);

// ✅ Get the existing value, or create it
Customer customer = cache.GetOrAdd(id, key => LoadCustomer(key));
```

Under heavy contention, the `GetOrAdd` factory can run more than once (only one result is kept). If creating the value is expensive, store `Lazy<T>` values so it's only created once:

```csharp
var cache = new ConcurrentDictionary<int, Lazy<Report>>();
Report report = cache.GetOrAdd(id, key => new Lazy<Report>(() => BuildReport(key))).Value;
```

### There's still no `ConcurrentList<T>`

Options: a `List<T>` protected by `lock` (Module 10), `ConcurrentQueue<T>` for append-only lists, or `ImmutableList<T>`.

## 9. Producer/consumer pipelines: Channels (new)

`BlockingCollection<T>` still works for thread-based pipelines. For async code, the modern tool is `System.Threading.Channels` — one part of the program writes items, another reads them, and neither blocks a thread while waiting:

```csharp
using System.Threading.Channels;

var channel = Channel.CreateBounded<Order>(capacity: 100);   // writers wait when it's full

// Producer
Task producer = Task.Run(async () =>
{
    foreach (Order order in IncomingOrders())
    {
        await channel.Writer.WriteAsync(order, token);
    }
    channel.Writer.Complete();             // tell readers no more items are coming
});

// Consumer
await foreach (Order order in channel.Reader.ReadAllAsync(token))
{
    await ProcessAsync(order);
}

await producer;
```

---

## Key takeaways

1. **`Parallel` and PLINQ are for CPU-bound work.** I/O-bound → `async` + `Task.WhenAll` / `Parallel.ForEachAsync`.
2. **Parallelism has overhead — measure.** Cheap work gets slower; heavy work gets faster.
3. **Never update a shared variable from a loop body** without `Interlocked`, thread-local subtotals, or PLINQ aggregates.
4. **Use `ParallelOptions`** for a concurrency limit and cancellation.
5. **Never pass an `async` lambda to `Parallel.ForEach`** — use `Parallel.ForEachAsync`.
6. **PLINQ is for in-memory data**, not database queries.
7. **`ConcurrentDictionary`** with `GetOrAdd` / `AddOrUpdate` — a thread-safe collection doesn't make check-then-act code safe.
8. **Channels** for async producer/consumer pipelines.
