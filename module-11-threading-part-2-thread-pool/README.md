# Module 11 — Threading Part II: Working with the Thread Pool

Instructor demonstration projects for **Module 11** of *Advanced .NET Framework Programming (.NET 10)*.

---

## Demo Projects

| Section | Folder | Type | Key Topics Covered |
| :--- | :--- | :--- | :--- |
| **11-1** | [section-11-1-thread-pool](section-11-1-thread-pool/) | Console (`net10.0`) | `ThreadPool.QueueUserWorkItem` (`WaitCallback` & generic overload), `IsThreadPoolThread`, `IsBackground`, coordinating pooled background work with `CountdownEvent` & `ManualResetEventSlim`, pool diagnostics |
| **11-2** | [section-11-2-task-parallel-library](section-11-2-task-parallel-library/) | Console (`net10.0`) | `Task.Run` vs. `Task.Factory.StartNew`, `new Task().Start()`, `Task<TResult>`, `Wait`/`WaitAll`/`WaitAny`, `WhenAll`/`WhenAny`, `AttachedToParent`, `ContinueWith`, `Task.FromResult`, `LongRunning`, `CancellationToken`, `AggregateException` |
| **11-3** | [section-11-3-async-await/AsyncAwaitConsole](section-11-3-async-await/AsyncAwaitConsole/) | Console (`net10.0`) | `async Task Main`, sync vs. sequential `await` vs. concurrent `Task.WhenAll`, `Task.WhenAny`, `IProgress<T>`, unwrapped exception handling, cancellation |
| **11-3** | [section-11-3-async-await/AsyncAwaitWinForms](section-11-3-async-await/AsyncAwaitWinForms/) | WinForms (`net10.0-windows`) | **Live Weather & Market Dashboard** comparing UI-freezing synchronous calls vs. non-blocking `async`/`await` (sequential) vs. `Task.WhenAll` (parallel), with a live UI responsiveness ping button |
| **11-4** | [section-11-4-threadpool-and-performance](section-11-4-threadpool-and-performance/) | Console (`net10.0`) | `GetMinThreads`/`GetMaxThreads`/`GetAvailableThreads`/`SetMinThreads`, benchmark of `new Thread` vs. `ThreadPool` vs. `Task.Run`, thread reuse counts, TLS (`ThreadLocal<T>`) reuse caveat vs. `AsyncLocal<T>` |
| **11-5** | [section-11-5-working-with-timers](section-11-5-working-with-timers/) | Console (`net10.0`) | `System.Threading.Timer`, `System.Timers.Timer`, and **modern .NET `PeriodicTimer`** with `WaitForNextTickAsync` |

---

## Key .NET 10 Notes to Highlight in Class

> [!TIP]
> **`Task.Run` vs. `Task.Factory.StartNew` (§11-2)**
> The Student Guide and Labs 11.1–11.2 use `Task.Factory.StartNew`. In modern .NET, **`Task.Run` is the preferred default** because it:
> 1. Always schedules on `TaskScheduler.Default` (never accidentally capturing a UI scheduler).
> 2. Applies `TaskCreationOptions.DenyChildAttach` by default.
> 3. Automatically unwraps `Func<Task>` / `Func<Task<T>>` lambdas (`StartNew` returns a nested `Task<Task>` unless you call `.Unwrap()`).
> Keep `Task.Factory.StartNew` specifically when you need `TaskCreationOptions.LongRunning` or `TaskCreationOptions.AttachedToParent`.

> [!NOTE]
> **`ThreadPool.SetMinThreads` Signature (§11-4)**
> Note that the Student Guide slide on p. 11-52 shows `ThreadPool.SetMinThreads(25)` with a single argument — in C# the actual method always requires **two** parameters: `ThreadPool.SetMinThreads(workerThreads, completionPortThreads)`.

> [!TIP]
> **`PeriodicTimer` (.NET 6+ / .NET 10) (§11-5)**
> Alongside `System.Threading.Timer` and `System.Timers.Timer`, .NET 10 offers `System.Threading.PeriodicTimer`, which works naturally with `await timer.WaitForNextTickAsync(ct)` — eliminating callback re-entrancy races and `async void` timer handlers.

---

## Demo vs. Lab Alignment (No Overlap)

| Module 11 Lab | Lab Task | Related Demo & How It Prepares Students |
| :--- | :--- | :--- |
| **Ex01 — `WordSearch`** | WinForms app searching dictionary words on background Tasks | **§11-1** & **§11-2** use an **Order Processing & Math Pipeline** domain to teach `ThreadPool`, `Task.Factory.StartNew`, `Task.Run`, and `Task<T>` |
| **Ex02 — `Payroll`** | Multi-stage payroll pipeline using `ContinueWith`, `Task.WhenAll`, `Task.WhenAny`, `LongRunning` | **§11-2** models a multi-stage **Order Fulfillment Pipeline** with the exact same TPL primitives (`LongRunning`, `ContinueWith`, `WhenAll`, `WhenAny`) without touching Payroll |
| **Ex03 — `ClassicBooks`** | CoreWCF book service + WinForms client fetching 5 slow book calls asynchronously | **§11-3 (`AsyncAwaitWinForms`)** builds a self-contained **Weather & Market Dashboard** (4 slow regional feeds, zero WCF/book overlap) proving Sync freeze vs. `async`/`await` vs. `Task.WhenAll` |

---

## Building and Running

```bash
# Run Console demos (cross-platform)
dotnet run --project section-11-1-thread-pool/ThreadPoolDemo.csproj
dotnet run --project section-11-2-task-parallel-library/TaskParallelLibraryDemo.csproj
dotnet run --project section-11-3-async-await/AsyncAwaitConsole/AsyncAwaitConsole.csproj
dotnet run --project section-11-4-threadpool-and-performance/ThreadPoolPerformanceDemo.csproj
dotnet run --project section-11-5-working-with-timers/TimersDemo.csproj

# Build WinForms demo (run on Windows)
dotnet build section-11-3-async-await/AsyncAwaitWinForms/AsyncAwaitWinForms.csproj
```
