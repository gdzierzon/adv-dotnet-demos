# Module 4: Working with Collections

## Sections Covered

| Folder | Student Guide Section | Slide Topics |
| --- | --- | --- |
| [section-4-1-overview-of-collections](section-4-1-overview-of-collections/) | Section 4-1: Overview of Collections | `System.Array`, `List<T>` vs. legacy `ArrayList` (boxing & runtime `InvalidCastException`), shared interfaces (`IEnumerable<T>`, `ICollection<T>`, `IList<T>`) |
| [section-4-2-generic-collections](section-4-2-generic-collections/) | Section 4-2: Using `System.Collections.Generic` | `List<T>`, `Dictionary<TKey, TValue>`, nested `Dictionary<string, List<Book>>`, `Hashtable` vs. `Dictionary` missing-key exception, `Queue<T>`/`Stack<T>`, custom generic `Pair<T>`, constraints (`where T : IPowerable`), generic `Swap<T>` |
| [section-4-3-extension-methods](section-4-3-extension-methods/) | Section 4-3: Extension Methods | `static class`, `public static`, `this` first parameter; extending `int`, `string`, `decimal`, and `IEnumerable<T>` |
| [section-4-4-covariance-and-contravariance](section-4-4-covariance-and-contravariance/) | Section 4-4: Covariance and Contravariance | Base/derived assignment, unsafe array covariance (`ArrayTypeMismatchException`), covariant `IEnumerable<out T>`, contravariant `IComparer<in T>`, `IEqualityComparer<Employee>`, variance rules & limitations |
| [section-4-5-enumerable-collections](section-4-5-enumerable-collections/) | Section 4-5: Enumerable Collections | Manual `IEnumerator`/`IEnumerator<T>`, custom `Team : IEnumerable<string>` with nested `TeamEnumerator`, `Playlist : IEnumerable<Song>` with `yield return` |

## .NET Framework 4.x -> .NET 10 Callouts

- **Nullable `IEnumerator<T>.Current` Backing Field**: In `TeamEnumerator` (and Lab 4.3's `PreciousMetalsEnumerator`), `_currentItem` starts as `null` before `MoveNext()` is called. Under .NET 10's `<Nullable>enable</Nullable>`, declare `private string? _currentItem;` and guard `Current` (or throw `InvalidOperationException` if null) to eliminate `CS8603`/`CS8618` warnings.
- **`Dictionary.TryGetValue` Nullable `out` Parameter**: `dict.TryGetValue(key, out string? value)` uses a nullable `out` variable in .NET 10.
- **`IEqualityComparer<T>` Nullability**: `Equals(Employee? x, Employee? y)` and `GetHashCode([DisallowNull] Employee obj)` match the .NET 10 interface nullability annotations cleanly.
- **Collection Expressions (`[...]`)**: C# 12+ / .NET 10 collection expressions (`List<string> cities = ["Seattle", "Denver"];`) are shown as a modern sidebar note.

## Demo vs. Lab Comparison

| Topic | Instructor Demo Domain | Course Lab Domain |
| --- | --- | --- |
| `Dictionary<string, List<T>>` | Books grouped by genre (`section-4-2`) | Lab 4.1 (`MusicStore`): `Dictionary<string, List<CD>>` |
| Extension Methods | `int.IsBetween`, `string.WordCount`/`Truncate`, `decimal.ToCurrency`/`ApplyDiscount` (`section-4-3`) | Lab 4.2 (`Extenders`): `int.IsEven`/`IsOdd`/`IsInList`, `string.Left`/`Right` |
| Custom `IEnumerable<T>` + `IEnumerator<T>` | `Team` (SG) & `Playlist`/`Song` (`section-4-5`) | Lab 4.3 (`CommoditiesMarket`): `PreciousMetals`/`PreciousMetal` |

## Running the Demos

```bash
dotnet run --project section-4-1-overview-of-collections/OverviewOfCollections.csproj
dotnet run --project section-4-2-generic-collections/GenericCollections.csproj
dotnet run --project section-4-3-extension-methods/ExtensionMethods.csproj
dotnet run --project section-4-4-covariance-and-contravariance/CovarianceAndContravariance.csproj
dotnet run --project section-4-5-enumerable-collections/EnumerableCollections.csproj
```
