# Module 5: Delegates and Events

## Sections Covered

| Folder | Student Guide Section | Slide Topics |
| --- | --- | --- |
| [section-5-1-delegates](section-5-1-delegates/) | Section 5-1: Delegates | Defining delegate types (`LogInvoker`, `MathOp`), static & instance method targets, multicast delegates (`+=`, `-=`, `GetInvocationList`), return values on multicast delegates, delegate covariance (`Asset`/`House`) and contravariance (`EventArgs`/`PointerDetailArgs`), `Action<T>`/`Func<T, TResult>` |
| [section-5-2-asynchronous-delegates](section-5-2-asynchronous-delegates/) | Section 5-2: Asynchronous Delegates | Why `BeginInvoke()`/`EndInvoke()` fail on .NET 10 (`PlatformNotSupportedException`), polling with `Task.Run` + `IsCompleted`, timeout with `Task.Wait`, callback replacement with `Task.Run().ContinueWith(...)` reading `completed.Result`, modern `async`/`await` + `Task.WhenAll` |
| [section-5-3-events](section-5-3-events/) | Section 5-3: Events | Custom `EventArgs` (`MissileLaunchedEventArgs`), publisher/subscriber (`Missile`/`CommandCenter`), multicast event handlers (`+=`/`-=`), inherited events via `protected virtual OnLaunched(...)` (`GuidedMissile`), generic `EventHandler<PriceChangedEventArgs>` (`StockTicker`) |

## .NET Framework 4.x -> .NET 10 Callouts

- **CRITICAL — `Delegate.BeginInvoke()` / `EndInvoke()` Throws `PlatformNotSupportedException` (Section 5-2)**:
  - On .NET 10, `myDelegate.BeginInvoke(...)` **compiles with 0 warnings** but **always throws `PlatformNotSupportedException` at runtime**, and `System.Runtime.Remoting.Messaging.AsyncResult` does not exist in .NET 10.
  - Section 5-2 catches `PlatformNotSupportedException` live so instructors can show students *why* the legacy slide code fails, then demonstrates the exact .NET 10 replacements:
    - **Callback style (matches Lab 5.2)**: `Task<int> t = Task.Run(() => myDelegate(arg)); t.ContinueWith(completed => Callback(completed));` (reading `completed.Result`).
    - **Modern style**: `int result = await Task.Run(() => myDelegate(arg));` and `await Task.WhenAll(...)`.
- **Nullable Event Declarations & Safe Invocation (Section 5-3)**:
  - Declare events as nullable (`public event MissileLaunchedHandler? Launched;`, `public event EventHandler<PriceChangedEventArgs>? PriceChanged;`) to satisfy `<Nullable>enable</Nullable>` (avoids `CS8618`).
  - Raise events with null-conditional `Launched?.Invoke(this, e);` (thread-safe and concise).
- **Built-In Generic Delegates**: `Action<...>` / `Func<...>` (Section 5-1) and `EventHandler<TEventArgs>` (Section 5-3) are highlighted alongside custom delegate declarations.

## Demo vs. Lab Comparison

| Topic | Instructor Demo Domain | Student Lab Domain |
| --- | --- | --- |
| Synchronous Delegates | `Dispatcher` logging & `Calculator` math (`section-5-1`) | Lab 5.1 (`DisplayInts`): `DisplayInvoker` formatting `int[]` |
| Asynchronous Delegates -> `Task.Run` | `PrimeEngine.CountPrimesUpTo` + `ContinueWith` & `await` (`section-5-2`) | Lab 5.2 (`DisplayInts`): `SumInvoker` / `SumTheNumbers` + `AddingIsDone` |
| Custom Events | `Missile` / `GuidedMissile` (SG) & `StockTicker` (`section-5-3`) | Lab 5.3 (`MiniCraps`): `CrapsGame` / `CrapsEventArgs` (`Winner`/`Loser`) |

## Running the Demos

```bash
dotnet run --project section-5-1-delegates/DelegatesDemo.csproj
dotnet run --project section-5-2-asynchronous-delegates/AsyncDelegatesDemo.csproj
dotnet run --project section-5-3-events/EventsDemo.csproj
```
