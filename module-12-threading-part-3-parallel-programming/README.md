# Module 12 — Threading Part III: Parallel Programming

Instructor demonstration projects for **Module 12** of *Advanced .NET Framework Programming (.NET 10)*.

> 📘 **Students:** see [module-12-modern-equivalents.md](module-12-modern-equivalents.md) for the modern .NET 10 equivalents of everything taught in this module.

---

## Section 12-1: Parallel Programming (Concept Overview)

Section 12-1 is conceptual (no standalone code demo). Key talking points before opening the demos:

- **Parallel Programming**: A subset of multithreading focused on saturating **multi-core CPUs** to shorten wall-clock computation time.
- **Three Core Steps**:
  1. **Partition** a large dataset or problem into independent chunks.
  2. **Execute** those chunks concurrently across CPU cores.
  3. **Collate** partial results back into a final answer.
- **Task Parallelism vs. Data Parallelism**:
  - *Task Parallelism* (Module 11 `Task`, `Parallel.Invoke`): running **different** operations concurrently.
  - *Data Parallelism* (`Parallel.For`, `Parallel.ForEach`, PLINQ): running the **same** operation over many data items concurrently.
- **Imperative vs. Declarative Parallelism**:
  - **Imperative (`Parallel` class)**: You write the loop body and explicitly aggregate results safely (`Interlocked`, thread-local state, or concurrent collections).
  - **Declarative (PLINQ)**: You add `.AsParallel()` to a LINQ-to-Objects query and let the runtime partition and merge results automatically.

---

## Demo Projects

| Section | Folder | Type | Key Topics Covered |
| :--- | :--- | :--- | :--- |
| **12-2** | [section-12-2-parallel-class](section-12-2-parallel-class/) | Console (`net10.0`) | `Parallel.For`, `Parallel.ForEach` + `ParallelOptions` (CPU work), **safe aggregation (race vs. `Interlocked` vs. thread-local subtotals)**, `Break()`, `Parallel.Invoke`, **`Parallel.ForEachAsync`** with `CancellationToken` |
| **12-3** | [section-12-3-using-plinq](section-12-3-using-plinq/) | Console (`net10.0`) | `.AsParallel()` vs. `.AsOrdered()`, **timing cheap vs. CPU-heavy queries**, offloading cancellable PLINQ via `await Task.Run(...)` + `.WithCancellation()` + `.WithDegreeOfParallelism()` |
| **12-4** | [section-12-4-concurrent-collections](section-12-4-concurrent-collections/) | Console (`net10.0`) | `ConcurrentDictionary` (**check-then-act race vs. `AddOrUpdate`**, async single-flight cache with `GetOrAdd` + `Lazy<Task<T>>`), `ConcurrentQueue` / `ConcurrentStack`, **`System.Threading.Channels`** producer/consumer pipeline |

---

## Key Classroom Insight: Why PLINQ Isn't Always Faster

> [!IMPORTANT]
> **PLINQ Overhead vs. Payoff (Critical Preparation for Lab 12.2)**
> Adding `.AsParallel()` is **not** a free speed boost! Partitioning input, scheduling worker tasks, and merging results all add fixed overhead:
> - **Cheap per-element queries** (e.g., `n % 7 == 0` on a moderate array) can be **slower** in PLINQ than in sequential LINQ.
> - **CPU-intensive per-element queries** (e.g., primality testing, hashing, image/signal math) amortize that overhead and deliver clear multi-core speedups.
> - Adding `.AsOrdered()` preserves input order at the cost of extra buffering/sorting overhead.
>
> Section 12-3 demonstrates both workloads back-to-back with `Stopwatch` so students see the tradeoff firsthand before Lab 12.2 (`PLINQPlay`).

---

## Demo vs. Lab Alignment (No Overlap)

| Module 12 Lab | Lab Task | Related Demo & How It Prepares Students |
| :--- | :--- | :--- |
| **Ex01 — `ParallelSearch`** | Scanning `5000Words.txt` to count words containing `'Z'` with `Parallel.For` / `Parallel.ForEach` | **§12-2** uses **squares, invoices and sales totals** (no word files or Z-counting) to model `Parallel.For`, `Parallel.ForEach`, `Break()`, and safe aggregation |
| **Ex02 — `PLINQPlay`** | Filtering lists of numbers/words with `.AsParallel()` and timing with `Stopwatch` | **§12-3** uses **order-number filtering** and a **prime-counting vs. simple modulo benchmark** to teach `.AsParallel()`, `.AsOrdered()`, and why cheap vs. heavy queries behave differently |

---

## Building and Running

```bash
dotnet run --project section-12-2-parallel-class/ParallelClassDemo.csproj
dotnet run --project section-12-3-using-plinq/PlinqDemo.csproj
dotnet run --project section-12-4-concurrent-collections/ConcurrentCollectionsDemo.csproj
```
