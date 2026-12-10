# Module 11 — Thread Pool, Tasks and async/await: Modern .NET 10 Equivalents

This is the most important module of the threading unit: `Task` and `async`/`await` are what you'll write in real applications every day. The Student Guide introduces them in their original (2012) form, using `Task.Factory.StartNew`, `.Result`, `.Wait()` and `ContinueWith`. This sheet shows how the same ideas are written in .NET 10, and corrects one important misconception along the way.

> **The key idea:** `async`/`await` does **not** mean "run on another thread". When you await real I/O — a web request, a file read, a database query — **no thread is used at all while you wait**. `Task.Run` is only for CPU-heavy work that you want to move off the current thread, usually the UI thread.

---

## Quick reference

| Student Guide (.NET Framework) | .NET 10 equivalent | Status |
| :--- | :--- | :--- |
| `ThreadPool.QueueUserWorkItem(callback, state)` | `Task.Run(() => ...)` | Still works; no result or error handling |
| Asynchronous delegates (`BeginInvoke`/`EndInvoke`) | `Task.Run` / `await` | **Removed** — throws `PlatformNotSupportedException` |
| `BackgroundWorker` | `async`/`await` + `IProgress<T>` | Legacy |
| `Task.Factory.StartNew(...)` | `Task.Run(...)` | Use `StartNew` only for special options |
| `new Task(...)` + `.Start()` | `Task.Run(...)` | Avoid |
| Passing a `state` object + cast | Lambda capturing typed values | Avoid the old way |
| `task.Result` / `task.Wait()` | `await task` | Blocking can deadlock UI apps |
| `Task.WaitAll(...)` | `await Task.WhenAll(...)` | Blocking |
| `ContinueWith(...)` | Code after `await` | Rarely needed |
| `AttachedToParent` child tasks | `await` + `Task.WhenAll` | Rarely used |
| `Task.WhenAll(...).ContinueWith(...).Wait()` | `T[] results = await Task.WhenAll(tasks);` | |
| `WhenAny` + scanning the list for `IsCompleted` | `var first = await Task.WhenAny(tasks);` | `WhenAny` returns the winner |
| — | `Task.WhenEach` (.NET 9+), `task.WaitAsync(timeout)` (.NET 6+) | New |
| `Task.FromResult` for mocks/tests | Same (plus `Task.CompletedTask`) | ✅ Current |
| `TaskCreationOptions.LongRunning` | Same, for long *blocking* loops only | ✅ Current |
| `static void Main` starting async work | `static async Task Main` | |
| `async void` helper methods | `async Task` (`async void` only for event handlers) | |
| `await Task.FromResult(...)` "for performance" | Just call the method | Gives no speed-up |
| `ThreadPool.SetMinThreads(n)` | `SetMinThreads(worker, io)` — usually a sign of blocking code | Takes two arguments |
| Thread-local storage on pool threads | `AsyncLocal<T>` for data that flows across `await` | |
| `System.Threading.Timer` | `PeriodicTimer` (.NET 6+) for async loops | Both current |
| `new Random()` shared across tasks | `Random.Shared` | `Random` isn't thread-safe |

---

## 1. Starting work on the thread pool (§11-1, §11-2)

The guide shows several ways to start background work. In .NET 10, **`Task.Run` is the default** for all of them.

```csharp
// Student Guide styles
ThreadPool.QueueUserWorkItem(new WaitCallback(Archive), "orders-2024");
Task t1 = Task.Factory.StartNew(() => Archive("orders-2024"));
var t2 = new Task(Archive, "orders-2024"); t2.Start();

// .NET 10
Task archive = Task.Run(() => Archive("orders-2024"));
```

Why `Task.Run` over `Task.Factory.StartNew`:

- It always uses the thread pool. `StartNew` uses the *current* scheduler, which can surprise you inside a UI app.
- It handles `async` lambdas correctly. `StartNew(async () => ...)` returns a `Task<Task>` that finishes too early unless you call `.Unwrap()`.

Use `Task.Factory.StartNew` only when you need a special option such as `TaskCreationOptions.LongRunning`.

## 2. Getting results: `await` instead of `.Result` and `.Wait()`

Student Guide style — blocks the calling thread until each task finishes:

```csharp
Task<decimal> north = Task.Factory.StartNew(() => CalculateSales("North"));
Task<decimal> south = Task.Factory.StartNew(() => CalculateSales("South"));
decimal total = north.Result + south.Result;
```

.NET 10 — waits without blocking:

```csharp
Task<decimal> north = Task.Run(() => CalculateSales("North"));
Task<decimal> south = Task.Run(() => CalculateSales("South"));
decimal total = await north + await south;
```

`.Result` and `.Wait()` block a thread. In a UI app (and in classic ASP.NET) they can **deadlock**, and on a server they waste pool threads. Use them only in simple console demos, if at all.

To use `await` in a console app's entry point:

```csharp
static async Task Main()
{
    await RunReportAsync();
}
```

## 3. Running things concurrently: `Task.WhenAll`

```csharp
// Student Guide style
Task.WhenAll(tasks).ContinueWith(t => ShowResults()).Wait();
foreach (Task<string> t in tasks) Console.WriteLine(t.Result);

// .NET 10
List<Task<string>> tasks = cities.Select(city => GetForecastAsync(city)).ToList();
string[] forecasts = await Task.WhenAll(tasks);   // results come back in the same order
foreach (string forecast in forecasts) Console.WriteLine(forecast);
```

## 4. First one wins: `Task.WhenAny`

`WhenAny` *returns* the task that finished first, so there's no need to search the list:

```csharp
Task<string> fastest = await Task.WhenAny(tasks);
string result = await fastest;     // also rethrows if that task failed
```

**Timeouts** (.NET 6+):

```csharp
string data = await GetDataAsync().WaitAsync(TimeSpan.FromSeconds(5));   // throws TimeoutException
```

**Handle each result as it arrives** (.NET 9+):

```csharp
await foreach (Task<string> done in Task.WhenEach(tasks))
{
    Console.WriteLine(await done);
}
```

## 5. Sequencing: `await` instead of `ContinueWith`

```csharp
// Student Guide style
Task t1 = Task.Run(() => ReserveStock());
t1.ContinueWith(t => ChargeCustomer());   // runs even if ReserveStock failed!

// .NET 10: reads top to bottom, stops on the first exception
await Task.Run(() => ReserveStock());
await Task.Run(() => ChargeCustomer());
```

Child tasks (`TaskCreationOptions.AttachedToParent`) are rarely used today; `Task.Run` doesn't even allow them. Compose work with `await` and `Task.WhenAll` instead.

## 6. CPU-bound vs. I/O-bound: when to use `Task.Run`

The guide builds every async method by wrapping synchronous code in `Task.Run`. That's correct for **CPU-bound** work, but not for **I/O**:

```csharp
// I/O-bound (network, disk, database): use the real async API. No Task.Run.
string html = await httpClient.GetStringAsync(url, token);
string text = await File.ReadAllTextAsync("orders.json", token);
List<Customer> customers = await db.Customers.ToListAsync(token);

// CPU-bound (calculations): move it off the UI thread with Task.Run
int primeCount = await Task.Run(() => CountPrimes(5_000_000), token);
```

| Work type | Example | How to make it async |
| :--- | :--- | :--- |
| I/O-bound | HTTP, files, SQL | Call the `...Async` API and `await` it |
| CPU-bound | Math, image processing, parsing | `await Task.Run(...)` — from UI code, not hidden inside library methods |

## 7. Async method rules

| Return type | Use for |
| :--- | :--- |
| `async Task` | Async methods with no result |
| `async Task<T>` | Async methods that return a value |
| `async void` | **Event handlers only** (`button1_Click`) |
| `ValueTask<T>` | High-performance code that often completes synchronously (advanced) |
| `IAsyncEnumerable<T>` | Streams of results, consumed with `await foreach` |

**Why not `async void`?** Callers can't await it, and an exception inside it crashes the process. The guide's example calls an `async void` helper from a click handler; write the helper as `async Task` instead:

```csharp
private async void btnLoad_Click(object sender, EventArgs e)    // event handler: async void is OK
{
    await LoadOrdersAsync();
}

private async Task LoadOrdersAsync()                           // helper: async Task
{
    lblStatus.Text = "Loading...";
    List<Order> orders = await _service.GetOrdersAsync();
    gridOrders.DataSource = orders;                             // back on the UI thread after await
    lblStatus.Text = $"{orders.Count} orders";
}
```

**Marking a method `async` doesn't make it asynchronous.** An `async` method with no `await` runs completely synchronously (compiler warning CS1998). And `await Task.FromResult(x)` doesn't speed anything up — `FromResult` returns a task that is *already finished*. Use `Task.FromResult` for what it's good at: returning a ready-made result from a method that must return a `Task`, such as a test mock:

```csharp
public class FakeQuoteService : IQuoteService
{
    public Task<string> GetQuoteAsync() => Task.FromResult("Stay hungry.");
}
```

**An `async Task` method can't `return` a task.** Either await it or drop `async`:

```csharp
async Task RunAllAsync() { await Task.WhenAll(jobs); }    // option 1
Task RunAllAsync() => Task.WhenAll(jobs);                 // option 2
```

## 8. Cancellation (not in the guide)

Every long-running async method should accept a `CancellationToken`:

```csharp
public async Task<Report> BuildReportAsync(int year, CancellationToken token)
{
    var rows = await _db.Sales.Where(s => s.Year == year).ToListAsync(token);
    token.ThrowIfCancellationRequested();
    return await Task.Run(() => Summarize(rows), token);
}

// Caller
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));   // auto-cancel after 30s
try
{
    Report report = await BuildReportAsync(2026, cts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Report cancelled.");
}
```

## 9. Exceptions

| How you wait | What you catch |
| :--- | :--- |
| `await task` | The original exception (e.g. `HttpRequestException`) |
| `task.Wait()` / `task.Result` | `AggregateException` wrapping it |
| `await Task.WhenAll(...)` | The first exception; all of them are in `whenAllTask.Exception.InnerExceptions` |

## 10. Progress and the UI thread

`await` returns to the UI thread automatically, because it captures the UI's *synchronization context*. For progress updates use `IProgress<T>`:

```csharp
var progress = new Progress<int>(p => progressBar1.Value = p);   // runs on the UI thread
await Task.Run(() => ImportFile(path, progress));
```

In **library code** that never touches the UI, add `ConfigureAwait(false)` so the continuation doesn't need to return to the caller's context:

```csharp
string json = await httpClient.GetStringAsync(url).ConfigureAwait(false);
```

## 11. Thread pool performance (§11-4)

- The pool adds threads gradually on purpose. Exact limits depend on the .NET version and machine; check them in code with `ThreadPool.GetMinThreads` and `ThreadPool.GetMaxThreads`.
- `SetMinThreads` takes **two** arguments: `ThreadPool.SetMinThreads(workerThreads: 50, completionPortThreads: 50);`
- If you think you need it, you are usually **blocking pool threads** (`.Result`, `.Wait()`, `Thread.Sleep`) — this is called *thread-pool starvation*. Fix the blocking (use `await`) instead of raising the minimum.
- Thread-local data (`[ThreadStatic]`, `ThreadLocal<T>`) isn't cleared when a pool thread is reused. And after an `await` your code may continue on a *different* thread. For per-operation data that should follow your code across `await`, use `AsyncLocal<T>`.
- `LongRunning` is still useful for a long, *blocking* loop. It has no effect on `async` code: after the first `await`, the work continues on normal pool threads.

## 12. Timers (§11-5)

| Timer | Use for |
| :--- | :--- |
| `PeriodicTimer` (.NET 6+) | **Modern default** for "every N seconds, run some async work" |
| `System.Threading.Timer` | Simple background callbacks |
| `System.Windows.Forms.Timer` | UI updates in WinForms (ticks on the UI thread) |

```csharp
using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
while (await timer.WaitForNextTickAsync(token))
{
    await CheckForUpdatesAsync(token);   // ticks never overlap
}
```

Gotchas with `System.Threading.Timer`: callbacks **can overlap** if the work takes longer than the interval, and you must keep a reference to the timer (for example in a field) or it can be garbage-collected. None of these timers is high-precision: on Windows they tick at roughly 15 ms granularity.

## 13. Random numbers in parallel code

`Random` isn't thread-safe. If several tasks share one `Random` instance, use `Random.Shared` (.NET 6+) instead:

```csharp
int roll = Random.Shared.Next(1, 7);
```

---

## Key takeaways

1. **Prefer `Task` over `Thread` and `ThreadPool`**, and `Task.Run` over `Task.Factory.StartNew`.
2. **`await` instead of `.Result`, `.Wait()` and `ContinueWith`** — "async all the way".
3. **I/O-bound → real async APIs. CPU-bound → `Task.Run`.** `async` doesn't mean a new thread.
4. **`async Task` everywhere; `async void` only for event handlers.**
5. **`Task.WhenAll`** to run work concurrently; **`Task.WhenAny`** for first-wins and timeouts.
6. **Pass a `CancellationToken`** to every async method.
7. **`IProgress<T>`** for progress; `ConfigureAwait(false)` in libraries.
8. **`PeriodicTimer`** for periodic async work.
