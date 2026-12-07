# Module 2: Object-Oriented Programming

## Sections Covered

| Folder | Student Guide Section | Slide Topics |
| --- | --- | --- |
| [section-2-1-oop](section-2-1-oop/) | Section 2-1: Object Oriented Programming | Classes, fields, properties (traditional & auto-implemented), `this`, overloaded & chained constructors (`: this(...)`), static fields/methods/constructors, `const`, `readonly`, indexers (`this[int]`), object initializers |
| [section-2-2-inheritance](section-2-2-inheritance/) | Section 2-2: Inheritance | Inheritance (`Shape`/`Circle`/`Square`), up-casting & type testing (`is`), `: base(...)` constructor chaining, `virtual`/`override` polymorphism vs. `new` shadowing (`InsurancePolicy`/`AutoPolicy`), `abstract` classes & methods (`Asset`/`House`/`CommercialProperty`), `sealed` classes & methods (`Account`/`CertificateOfDeposit`), `partial` classes |
| [section-2-3-object-methods](section-2-3-object-methods/) | Section 2-3: Working with Object Methods | Overriding `ToString()`, `Equals(object?)`, `GetHashCode()`; static `object.ReferenceEquals()`, `GetType()`, `MemberwiseClone()` |
| [section-2-4-interfaces](section-2-4-interfaces/) | Section 2-4: Working with Interfaces | Interface contracts (`IPowerable`, `IIntelligent`, `IPowerful`), single base class + multiple interfaces (`Robot`), interface polymorphism |
| [section-2-5-common-dotnet-interfaces](section-2-5-common-dotnet-interfaces/) | Section 2-5: Implementing Common .NET Interfaces | `IComparable<T>`, `IComparer<T>` nested helper, `ICloneable` (reference vs. shallow vs. deep copy), `IDisposable` + finalizer pattern & `using` statement |

## .NET Framework 4.x -> .NET 10 Callouts

- **Nullability in `IComparable<T>` and `IComparer<T>` (CS8767)**: Under .NET 10's `<Nullable>enable</Nullable>`, `CompareTo(T? other)` and `Compare(T? x, T? y)` must annotate parameters as nullable (`T?`) to avoid compiler warning `CS8767`.
- **Nullability in `Object.Equals` (CS8765)**: `public override bool Equals(object? rhs)` requires nullable `object?` and should use `if (rhs is not Employee e) return false;` rather than an unchecked cast.
- **Non-nullable Property Initialization (CS8618)**: Reference-type auto-properties (`public string Title { get; set; } = "";`) must be initialized either inline or in all constructors.
- **Modern Helpers**: `HashCode.Combine(...)`, `ObjectDisposedException.ThrowIf(...)`, and Default Interface Methods (C# 8+ / .NET 10) are highlighted with inline `[NET 10 NOTE]` comments.

## Demo vs. Lab Comparison

| Concept | Instructor Demo Domain | Student Lab Domain |
| --- | --- | --- |
| `StreamReader` + `IComparable<T>` sorting | `Product` + `products.txt` (`section-2-5`) | Lab 2.1 (`FamilyList`): `Person` + `FamilyList.txt` |
| `abstract` base class + `override` valuation | `Asset` / `House` / `CommercialProperty` (`section-2-2`) | Lab 2.2 (`PortfolioManager`): `Investment` / `Stock` / `Bond` |

## Running the Demos

```bash
dotnet run --project section-2-1-oop/OopFundamentals.csproj
dotnet run --project section-2-2-inheritance/InheritanceDemo.csproj
dotnet run --project section-2-3-object-methods/ObjectMethodsDemo.csproj
dotnet run --project section-2-4-interfaces/InterfacesDemo.csproj
dotnet run --project section-2-5-common-dotnet-interfaces/CommonDotNetInterfaces.csproj
```
