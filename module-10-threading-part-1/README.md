# Module 10 — Threading Part I: Building and Synchronizing Threads

Instructor demonstration projects for **Module 10** of *Advanced .NET Framework Programming (.NET 10)*.

> 📘 **Students:** see [module-10-modern-equivalents.md](module-10-modern-equivalents.md) for the modern .NET 10 equivalents of everything taught in this module.

---

## Section 10-1: Threading Architecture (Concept Overview)

Section 10-1 is conceptual (no standalone code demo). Key talking points before opening the demos:

- **Process vs. Thread**: Every process starts with a primary thread running `Main()`. Additional threads execute other methods concurrently inside the same process address space.
- **OS Scheduling**: The operating system allocates CPU time slices (round-robin, ~20 ms quanta on Windows) across runnable threads.
- **Per-Thread State**: Each thread has its own Program Counter, CPU registers, **call stack** (local variables are isolated per thread), and Thread-Local Storage (TLS). Heap objects are shared across threads.
- **Why Use Threads?**
  1. Keep GUI applications responsive while running long operations off the UI thread.
  2. Keep the CPU productive while waiting on I/O, disk, or network calls.
  3. Serve multiple concurrent requests (e.g., web servers).
  4. Exploit multi-core CPUs via divide-and-conquer parallelism.
- **Why Avoid Unnecessary Threading?**
  1. Synchronization complexity when sharing mutable state.
  2. Context-switching overhead and memory cost (~1 MB default stack per thread) when too many threads exist.
  3. **Race conditions** (timing-dependent data corruption) and **deadlocks** (mutual waiting).

---

## Demo Projects

| Section | Folder | Type | Key Topics Covered |
| :--- | :--- | :--- | :--- |
| **10-2** | [section-10-2-using-threads](section-10-2-using-threads/) | Console (`net10.0`) | Starting a thread with a lambda (`Name`, `Start`, `Join`), each thread's own stack, getting a result back: `Thread` + shared variable vs. `Task<T>` |
| **10-3** | [section-10-3-managing-threads](section-10-3-managing-threads/) | Console (`net10.0`) | `Join(timeout)`, background vs. foreground threads, **`Thread.Abort()` throws `PlatformNotSupportedException`**, cooperative cancellation with `CancellationTokenSource` |
| **10-4** | [section-10-4-controls-from-other-threads](section-10-4-controls-from-other-threads/) | WinForms (`net10.0-windows`) | Three buttons: unsafe cross-thread update (`InvalidOperationException`), classic `Thread` + `InvokeRequired`/`Invoke`, and **modern `async`/`await` + `IProgress<T>`**, with cancellation |
| **10-5** | [section-10-5-synchronization](section-10-5-synchronization/) | Console (`net10.0`) | Race condition vs. `lock` (**`System.Threading.Lock`**, .NET 9+), `Interlocked`, `Monitor.TryEnter` with timeout, sharing a `StreamWriter` with `lock`, `SemaphoreSlim`, named `Mutex` (single-instance app) |

---

## Key .NET 10 Updates to Highlight in Class

> [!WARNING]
> **`Thread.Abort()` is NOT supported in .NET Core / .NET 5–10 (`SYSLIB0006`)**
> In .NET Framework 4.x (shown in the Student Guide §10-3), calling `t.Abort()` injected a `ThreadAbortException` into the target thread, which could leave shared state corrupted or locks orphaned. In **.NET 10**, `Thread.Abort()` always throws **`PlatformNotSupportedException`** at runtime.
> - **Replacement**: Use **cooperative cancellation** with `CancellationTokenSource` and `CancellationToken`.
> - Similarly, `Thread.Suspend()` and `Thread.Resume()` are obsolete and throw `PlatformNotSupportedException`; use `ManualResetEventSlim`, `SemaphoreSlim`, or `Monitor`.

> [!TIP]
> **`System.Threading.Lock` (.NET 9+ / .NET 10)**
> Alongside classic `lock (syncObj)` (which compiles to `Monitor.Enter`/`Exit`), .NET 9+ introduced a dedicated `System.Threading.Lock` class. Using `lock (myLock)` on a `Lock` instance compiles to `Lock.EnterScope()`, offering lower overhead and preventing accidental locking on arbitrary objects or strings.

---

## Demo vs. Lab Alignment (No Overlap)

| Module 10 Lab | Lab Task | Related Demo & How It Prepares Students |
| :--- | :--- | :--- |
| **Ex01 — `WordGenerator`** | WinForms app generating random words on a background thread and updating a `ProgressBar` safely | **§10-2** & **§10-4** use **report printing and a sensor monitor** (no word generation) to demonstrate starting threads, `InvokeRequired` + `Invoke`, and the modern `async`/`await` + `IProgress<T>` alternative |
| **Ex02 — `SharedLocks`** | Multiple threads writing generated words to a shared `StreamWriter` synchronized with `Monitor`/`lock` | **§10-5** uses a **bank account and teller log** (no word generation) to demonstrate race conditions, `lock`, `Monitor.TryEnter`, and locking around a shared `StreamWriter` |

---

## Building and Running

```bash
# Run Console demos (cross-platform: Windows, macOS, Linux)
dotnet run --project section-10-2-using-threads/UsingThreadsDemo.csproj
dotnet run --project section-10-3-managing-threads/ManagingThreadsDemo.csproj
dotnet run --project section-10-5-synchronization/SynchronizationDemo.csproj

# Build WinForms demo (compiles on all OSes via EnableWindowsTargeting; run on Windows)
dotnet build section-10-4-controls-from-other-threads/CrossThreadControlsDemo.csproj
# On Windows classroom machine:
dotnet run --project section-10-4-controls-from-other-threads/CrossThreadControlsDemo.csproj
```
