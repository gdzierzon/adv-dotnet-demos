# Module 1: .NET Type Fundamentals

## Sections Covered

| Folder | Student Guide Section | Slide Topics |
| --- | --- | --- |
| [section-1-1-types-fundamentals](section-1-1-types-fundamentals/) | Section 1-1: .NET Types Fundamentals | CTS & CLS types, Value vs. Reference types, `by value`/`ref`/`out` parameter passing, `Convert`/`Parse`/`TryParse`, numeric & class-hierarchy casting (`as`/`is`), boxing & unboxing, nullable value types (`T?`, `HasValue`, `??`), implicit typing (`var`), `dynamic` & `ExpandoObject` |
| *(Skipped)* | Section 1-2: Improvements to VB.NET | VB.NET-only implicit line continuation — omitted from C# demos |

## .NET Framework 4.x -> .NET 10 Callouts

- **Nullable Reference Types (`<Nullable>enable</Nullable>`)**: Enabled by default in .NET 10 projects. Emphasize to students the distinction between **nullable value types** (`int?`, which wraps `Nullable<int>` at runtime) and **nullable reference types** (`string?`, which adds compile-time null-safety warnings `CS8600`, `CS8602`, `CS8618`).
- **Operator Precedence with `??`**: In SG p. 1-21 (`octSales ?? 0 + novSales ?? 0`), `+` binds tighter than `??`; parentheses `(octSales ?? 0M) + (novSales ?? 0M)` are required for the intended sum.
- **Dynamic Properties (`ExpandoObject`)**: SG p. 1-25 attaches ad-hoc properties to a `dynamic` variable; in runnable C#, `System.Dynamic.ExpandoObject` provides this dynamic property bag.
- **Pattern Matching (`is Type variable`)**: Shown alongside classic `as` + `null` checks from SG p. 1-14.

## Demo vs. Lab Comparison

| Aspect | Instructor Demo | Course Labs |
| --- | --- | --- |
| Scope | Self-contained console walkthrough of every Section 1-1 concept | Module 1 has **no lab exercises** |

## Running the Demo

```bash
dotnet run --project section-1-1-types-fundamentals/TypesFundamentals.csproj
```
