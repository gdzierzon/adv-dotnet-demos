# Module 10 — Threads and Synchronization: Modern .NET 10 Equivalents

The Student Guide teaches threading the way it worked in .NET Framework. Most of the **concepts** are still exactly right: what a thread is, why shared data causes race conditions and deadlocks, and why UI controls must only be touched from the UI thread. Many of the **APIs and coding patterns**, though, have modern replacements, and a few no longer work at all on .NET 10.

Use this sheet alongside the guide. For each topic it shows the guide's approach, what to write in .NET 10, and why.

> **Big picture:** In modern .NET you will rarely create a `Thread` yourself. You'll use `Task` and `async`/`await` (Module 11). Module 10 teaches what happens underneath, and the synchronization tools (`lock`, `Interlocked`, `SemaphoreSlim`) that you will use every day.

---

## Quick reference

| Student Guide (.NET Framework) | .NET 10 equivalent | Status |
| :--- | :--- | :--- |
| `new Thread(new ThreadStart(...))` / `ParameterizedThreadStart` | `Task.Run(() => ...)` — or `new Thread(() => ...)` if you really need a dedicated thread | Still works; rarely the best choice |
| Return results via `volatile` fields + polling | `Task<T>` + `await` | Avoid the old way |
| Return results via callback delegates/events | `Task<T>` + `await`; `IProgress<T>` for progress | Avoid the old way |
| `Thread.Abort()` | `CancellationTokenSource` / `CancellationToken` | **Removed** — throws `PlatformNotSupportedException` |
| `Thread.Suspend()` / `Resume()` | `SemaphoreSlim`, `ManualResetEventSlim` | **Removed** — throws `PlatformNotSupportedException` |
| `BeginCriticalRegion` / `EndCriticalRegion` | Not needed (no `Abort`) | Obsolete |
| `Thread.Interrupt()` | `CancellationToken` | Still works; cancellation is preferred |
| `Thread.Sleep(ms)` | `await Task.Delay(ms, token)` in async code | `Sleep` blocks a thread |
| `ThreadState` + bit masks | `await` the task, or check `task.IsCompleted` | For debugging only |
| `Thread.Priority` | Leave at default | Rarely helps |
| `InvokeRequired` + `Invoke(new MethodInvoker(...))` | `async`/`await` in the event handler; `IProgress<T>` | Old way still works |
| Custom delegate types for `Invoke` | A lambda: `BeginInvoke(() => ...)` | Old way still works |
| `lock (this)` / `lock ("someString")` | `lock` on a **private readonly** object, or `System.Threading.Lock` (.NET 9+) | Old way is a bug risk |
| `[MethodImpl(MethodImplOptions.Synchronized)]` | `lock` on a private object | Avoid |
| Hand-written `Monitor.Enter` / `Exit` | `lock` (it compiles to `Monitor` for you) | Use `lock` |
| `Monitor.TryEnter(obj, timeout)` | Same | ✅ Current |
| `Mutex` inside one process | `lock` or `SemaphoreSlim` | Avoid (slow, can't be used with `await`) |
| Named `Mutex` across processes | Same | ✅ Current |
| `Semaphore` | `SemaphoreSlim` | Use the Slim version |
| `ReaderWriterLock` | `ReaderWriterLockSlim` | Use the Slim version |
| `Interlocked` | Same | ✅ Current — use it often |
| `lock` a `List<T>` + copy with `ToArray()` before enumerating | Same, or a concurrent / immutable collection | ✅ Current |

---

## 1. Creating threads (§10-2)

The guide builds delegates explicitly and passes arguments as `object`, which then has to be cast back.

```csharp
// Student Guide style
var t = new Thread(new ParameterizedThreadStart(worker.Scan));
t.Start("inventory.csv");          // passed as object, cast inside Scan
```

**.NET 10:** start the work as a `Task`. A lambda passes typed arguments, and you can get a result back.

```csharp
int rowCount = await Task.Run(() => worker.Scan("inventory.csv"));
```

If you genuinely need a dedicated thread (a long-running loop that lives for the whole app), use a lambda there too:

```csharp
var listener = new Thread(() => ListenForMessages(port: 5000))
{
    IsBackground = true,      // won't keep the process alive
    Name = "MessageListener"  // shows up in the debugger
};
listener.Start();
```

## 2. Getting a result back from a thread (§10-2)

The guide shows three workarounds: shared fields checked in a polling loop, a callback delegate, and an event. All three exist because `Thread` can't return a value.

**.NET 10:** `Task<T>` returns a value, and `await` waits for it without blocking.

```csharp
// Old: poll a volatile flag in a loop with Thread.Sleep(100)
// New:
Task<bool> search = Task.Run(() => ContainsCustomer("ALFKI"));
// ... do other work ...
bool found = await search;
```

## 3. Stopping a thread: `Abort` is gone (§10-3)

`Thread.Abort()` could stop a thread in the middle of updating data or while holding a lock. It is **not supported on .NET 5 and later**: it throws `PlatformNotSupportedException`.

**.NET 10:** cancellation is *cooperative*. You ask the work to stop, and the work checks and stops at a safe point.

```csharp
using var cts = new CancellationTokenSource();
Task work = Task.Run(() => ProcessFiles(cts.Token));

// later, e.g. when the user clicks Cancel:
cts.Cancel();

try
{
    await work;
}
catch (OperationCanceledException)
{
    Console.WriteLine("Processing was cancelled.");
}

void ProcessFiles(CancellationToken token)
{
    foreach (string file in Directory.EnumerateFiles("in"))
    {
        token.ThrowIfCancellationRequested();   // safe stopping point
        Process(file);
    }
}
```

## 4. Sleeping and waiting (§10-3)

| Situation | Use |
| :--- | :--- |
| Pause inside async code | `await Task.Delay(500, token);` — no thread is blocked |
| Pause on a dedicated thread or in a quick demo | `Thread.Sleep(500);` |
| Wait for a thread to finish | `thread.Join();` |
| Wait for a task to finish | `await task;` |

Skip `Thread.Sleep(0)`, `Thread.Yield()` and `Thread.Priority` — they're low-level tuning knobs you won't need in application code.

**`ThreadState`:** Microsoft's documentation says thread state is for debugging only and should never be used to coordinate threads. Look at it in the debugger, not in code.

## 5. Updating the UI from another thread (§10-4)

The rule hasn't changed: **only the UI thread may touch controls.**

The guide marshals every call with `InvokeRequired` and `Invoke`, and needs a custom delegate type for each method signature.

**.NET 10:** write the event handler as `async`. Code after `await` automatically runs back on the UI thread, so there's nothing to marshal. Use `IProgress<T>` for progress updates.

```csharp
private async void btnCalculate_Click(object sender, EventArgs e)   // async void: OK for event handlers
{
    btnCalculate.Enabled = false;

    // Progress<T> is created on the UI thread, so its callback runs there too
    var progress = new Progress<int>(percent => progressBar1.Value = percent);

    long result = await Task.Run(() => CrunchNumbers(progress));

    lblResult.Text = $"Result: {result}";   // back on the UI thread — safe
    btnCalculate.Enabled = true;
}

private long CrunchNumbers(IProgress<int> progress)
{
    long total = 0;
    for (int i = 1; i <= 100; i++)
    {
        total += ExpensiveStep(i);
        progress.Report(i);                  // safe to call from any thread
    }
    return total;
}
```

If you still need to marshal by hand, use a lambda instead of a custom delegate type:

```csharp
BeginInvoke(() => { lblStatus.Text = "Downloading..."; });   // queues the update on the UI thread
```

## 6. Locking (§10-5)

`lock` is still the main tool. What changed is **what you lock on**.

```csharp
// Risky patterns from the guide
lock ("lock") { ... }   // string literals are shared app-wide: other code may lock the same string
lock (this)   { ... }   // any code with a reference to your object can lock it too

// .NET 10
private readonly object _gate = new();          // any version
private readonly Lock _balanceLock = new();     // .NET 9+: a dedicated lock type

public void Deposit(decimal amount)
{
    lock (_balanceLock)
    {
        _balance += amount;      // keep the locked section short
    }
}
```

Also avoid `[MethodImpl(MethodImplOptions.Synchronized)]`: it locks on `this` (or on the `Type` object for static methods), with the same problem as `lock (this)`.

**`Monitor`:** `lock` compiles to `Monitor.Enter`/`Exit` inside a safe `try`/`finally`, so you don't need to write that yourself. The one `Monitor` method worth knowing is `TryEnter` with a timeout:

```csharp
if (Monitor.TryEnter(_gate, TimeSpan.FromSeconds(3)))
{
    try { /* use the shared resource */ }
    finally { Monitor.Exit(_gate); }
}
else
{
    Console.WriteLine("Resource busy, try again later.");
}
```

## 7. Counters and flags: `Interlocked`

For a single number, you don't need a lock at all:

```csharp
private int _requestCount;

Interlocked.Increment(ref _requestCount);          // instead of lock + _requestCount++
int current = Volatile.Read(ref _requestCount);
```

## 8. Limiting access to N resources: `SemaphoreSlim` instead of `Mutex`

The guide uses an array of `Mutex` objects and `Mutex.WaitAny` to share a pool of devices. A `Mutex` is a slow operating-system object, and it must be released by the **same thread** that acquired it, which breaks as soon as you use `await`.

**.NET 10:** `SemaphoreSlim` lets up to N callers in at once, and supports `await`:

```csharp
private static readonly SemaphoreSlim _printers = new(initialCount: 3);   // 3 printers

public async Task PrintAsync(Document doc)
{
    await _printers.WaitAsync();       // waits without blocking a thread
    try
    {
        await SendToPrinterAsync(doc);
    }
    finally
    {
        _printers.Release();
    }
}
```

## 9. You can't `await` inside a `lock`

The compiler rejects `await` inside a `lock` block (error CS1996), because a `lock` must be released by the thread that took it. Use a `SemaphoreSlim` with a count of 1 as an async-friendly lock:

```csharp
private readonly SemaphoreSlim _fileGate = new(1, 1);

await _fileGate.WaitAsync();
try
{
    await File.AppendAllTextAsync("audit.log", line);
}
finally
{
    _fileGate.Release();
}
```

## 10. Cross-process locking: named `Mutex` (still current)

A named `Mutex` is still the right tool when **different processes** need to coordinate — for example, allowing only one copy of an app to run:

```csharp
using var mutex = new Mutex(initiallyOwned: true, name: "Contoso.InventoryApp", out bool createdNew);
if (!createdNew)
{
    Console.WriteLine("The app is already running.");
    return;
}
// ... run the app ...
```

## 11. Readers and writers

Use `ReaderWriterLockSlim`, not `ReaderWriterLock`, when many threads read and few write:

```csharp
private readonly ReaderWriterLockSlim _rw = new();

_rw.EnterReadLock();
try { /* read shared data */ } finally { _rw.ExitReadLock(); }

_rw.EnterWriteLock();
try { /* change shared data */ } finally { _rw.ExitWriteLock(); }
```

Measure first — a plain `lock` is often just as fast.

## 12. Thread-safe collections

The guide's pattern is still good: lock the collection for every change, and copy it to an array before enumerating so you don't hold the lock during the loop. Modern alternatives:

- `System.Collections.Concurrent` (`ConcurrentDictionary`, `ConcurrentQueue`, …) — covered in Module 12.
- Immutable collections (`ImmutableList<T>`) — every change produces a new list, so readers never see a half-finished update.

---

## Key takeaways

1. **Stack per thread, heap shared** — races happen when two threads change the same object.
2. **Avoid sharing mutable data** when you can; it's simpler than any lock.
3. **`lock` on a private readonly object** (or `Lock` on .NET 9+). Never `lock (this)` or lock on a string.
4. **`Interlocked`** for counters, **`SemaphoreSlim`** for "N at a time" and for locks around `await`.
5. **Only the UI thread touches the UI** — `async` event handlers and `IProgress<T>` handle that for you.
6. **`Thread.Abort` is gone.** Stop work with a `CancellationToken`.
7. Prefer **`Task`** over `Thread` — see Module 11.
