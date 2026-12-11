# How a Unit Test Runner Uses Attributes & Reflection

When you click **Run All Tests** in Visual Studio or run `dotnet test`, you are seeing **Module 14 (Attributes + Reflection + Late Binding)** in action in a real-world framework.

The **Test Runner** (`dotnet test` / Visual Studio Test Explorer / MSTest adapter) was compiled years before you ever wrote `BankAccountTests`. It has **zero compile-time reference** to your code—yet it still finds and runs every test automatically. Here is how.

---

## Step-by-Step: What the Test Runner Does Behind the Scenes

### 1. Dynamically Loads Your Test Assembly
When you build `BankingTests`, the compiler produces `BankingTests.dll`.
The Test Runner starts up and loads that DLL at runtime (just like `Assembly.LoadFrom` / `AssemblyLoadContext` in Section 14-3):

```csharp
Assembly testAssembly = Assembly.LoadFrom("BankingTests.dll");
```

### 2. Discovers Test Classes & Methods via Attributes
The runner inspects the assembly's metadata using reflection—scanning for classes decorated with **`[TestClass]`** and methods decorated with **`[TestMethod]`** *(or `[Fact]` in xUnit / `[Test]` in NUnit)*:

```csharp
foreach (Type type in testAssembly.GetTypes())
{
    if (type.GetCustomAttribute<TestClassAttribute>() is null)
        continue;

    MethodInfo? initMethod = type.GetMethods()
        .FirstOrDefault(m => m.GetCustomAttribute<TestInitializeAttribute>() is not null);

    foreach (MethodInfo method in type.GetMethods())
    {
        if (method.GetCustomAttribute<TestMethodAttribute>() is null)
            continue; // Skips helper methods like CreateStandardAccount()!

        // Found a test!
    }
}
```

> **Notice:** `CreateStandardAccount()` in `BankAccountTests.cs` has **no `[TestMethod]` attribute**, so the reflection loop skips right over it.

### 3. Instantiates the Test Class & Invokes Each Test (Late Binding)
For every discovered `[TestMethod]` (and for every `[DataRow(...)]` attribute on parameterized tests), the runner:
1. Creates a **fresh instance** of the test class with `Activator.CreateInstance(type)` so tests never leak state into each other.
2. Runs `[TestInitialize]` (if present) via `initMethod.Invoke(instance, null)`.
3. Invokes the test method via **`method.Invoke(instance, args)`** inside a `try` / `catch`:

```csharp
// Simplified mental model of what the MSTest runner executes per test:
object instance = Activator.CreateInstance(type)!;

try
{
    initMethod?.Invoke(instance, null);
    method.Invoke(instance, dataRowArgs); // null for 0-parameter tests, or [DataRow] values
    Console.WriteLine($"PASS: {method.Name}");
}
catch (TargetInvocationException ex)
{
    // Assert.AreEqual / Assert.ThrowsExactly failed by throwing AssertFailedException!
    Console.WriteLine($"FAIL: {method.Name} -> {ex.InnerException?.Message}");
}
```

---

## How Each MSTest Attribute Maps to Module 14 Concepts

| Attribute in `BankAccountTests.cs` | What the Test Runner Does with It |
| :--- | :--- |
| **`[TestClass]`** | Marks a class for reflection discovery (`type.GetCustomAttribute<TestClassAttribute>()`) |
| **`[TestInitialize]`** | Invoked automatically before every test method to set up a clean `_account` |
| **`[TestMethod]`** | Marks a method to be executed via `MethodInfo.Invoke(...)` |
| **`[DataRow(10.00, 110.00)]`** | Supplies the `object[]` arguments passed into `MethodInfo.Invoke(instance, args)`—running the method once per `[DataRow]` |
| *(No attribute — `CreateStandardAccount`)* | Ignored by discovery; exists only as a normal helper for your tests |

---

## Why This Matters
Because the Test Runner relies on **attributes + reflection**, you can add a brand-new test method (or an entire new test class) and **never register it anywhere**. The next time you run `dotnet test`, the runner discovers it, passes its `[DataRow]` parameters, executes it, and reports pass/fail automatically.
