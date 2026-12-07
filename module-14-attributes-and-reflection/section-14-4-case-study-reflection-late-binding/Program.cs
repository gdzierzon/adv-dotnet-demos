using System.Reflection;

namespace CalculationEngineDemo;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Module 14 (§14-4): Case Study — Reflection Calculation Engine ===\n");

        Assembly asm = Assembly.GetExecutingAssembly();

        // Step 1: Discover all classes marked with [CalcCategory] (Student Guide p. 14-52)
        List<Type> calcTypes = asm.GetTypes()
            .Where(t => t.IsDefined(typeof(CalcCategoryAttribute), inherit: false))
            .OrderBy(t => t.Name)
            .ToList();

        Console.WriteLine("Discovered Calculation Categories & Operations:");
        foreach (Type ty in calcTypes)
        {
            CalcCategoryAttribute cat = ty.GetCustomAttribute<CalcCategoryAttribute>()!;
            Console.WriteLine($"\n  Category: {cat.DisplayName} ({ty.FullName})");

            foreach (MethodInfo mi in GetCalcMethods(ty))
            {
                CalcMethodAttribute meta = mi.GetCustomAttribute<CalcMethodAttribute>()!;
                string paramList = string.Join(", ",
                    mi.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"));
                Console.WriteLine($"    - {mi.Name}({paramList}) : {meta.Summary}");
            }
        }

        if (args.Contains("--interactive", StringComparer.OrdinalIgnoreCase))
        {
            RunInteractive(asm, calcTypes);
            return;
        }

        // Step 2: Automated showcase of late-bound invocation via Assembly.CreateInstance + MethodInfo.Invoke
        Console.WriteLine("\n--- Dynamic Late-Bound Execution Showcase ---\n");

        InvokeAndPrint(asm, typeof(GeometryCalc), nameof(GeometryCalc.PiConstant));
        InvokeAndPrint(asm, typeof(GeometryCalc), nameof(GeometryCalc.CircleArea), 5.0);
        InvokeAndPrint(asm, typeof(GeometryCalc), nameof(GeometryCalc.RectanglePerimeter), 8.5, 4.0);
        InvokeAndPrint(asm, typeof(GeometryCalc), nameof(GeometryCalc.Hypotenuse), 3.0, 4.0);
        InvokeAndPrint(asm, typeof(FinanceCalc), nameof(FinanceCalc.SimpleInterest), 10000.0, 0.05, 3.0);
        InvokeAndPrint(asm, typeof(FinanceCalc), nameof(FinanceCalc.CompoundFutureValue), 10000.0, 0.05, 3.0);

        Console.WriteLine("\nTip: Run with `dotnet run -- --interactive` to pick operations and enter values live.");
    }

    private static void InvokeAndPrint(Assembly asm, Type calcType, string methodName, params double[] values)
    {
        // Mirrors Student Guide p. 14-58: CreateInstance + GetMethod + Invoke(instance, object[])
        object instance = asm.CreateInstance(calcType.FullName!)
            ?? throw new InvalidOperationException($"Could not instantiate {calcType.FullName}");

        MethodInfo method = calcType.GetMethod(methodName)
            ?? throw new MissingMethodException(calcType.FullName, methodName);

        ParameterInfo[] parameters = method.GetParameters();
        object[] boxedArgs = values.Cast<object>().ToArray();

        string formattedArgs = string.Join(", ",
            parameters.Zip(values, (p, v) => $"{p.Name}={v}"));

        object? answer = method.Invoke(instance, boxedArgs);
        Console.WriteLine($"  {calcType.Name}.{method.Name}({formattedArgs}) => {answer:F4}");
    }

    private static IEnumerable<MethodInfo> GetCalcMethods(Type ty)
    {
        return ty.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => m.IsDefined(typeof(CalcMethodAttribute), inherit: false));
    }

    private static void RunInteractive(Assembly asm, List<Type> calcTypes)
    {
        Console.WriteLine("\n--- Interactive Mode ---");
        for (int i = 0; i < calcTypes.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {calcTypes[i].GetCustomAttribute<CalcCategoryAttribute>()!.DisplayName}");
        }

        Console.Write("Choose category number: ");
        if (!int.TryParse(Console.ReadLine(), out int catChoice) || catChoice < 1 || catChoice > calcTypes.Count)
        {
            Console.WriteLine("Invalid category.");
            return;
        }

        Type selectedType = calcTypes[catChoice - 1];
        List<MethodInfo> methods = GetCalcMethods(selectedType).ToList();

        for (int i = 0; i < methods.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {methods[i].Name}");
        }

        Console.Write("Choose operation number: ");
        if (!int.TryParse(Console.ReadLine(), out int opChoice) || opChoice < 1 || opChoice > methods.Count)
        {
            Console.WriteLine("Invalid operation.");
            return;
        }

        MethodInfo selectedMethod = methods[opChoice - 1];
        ParameterInfo[] parameters = selectedMethod.GetParameters();
        double[] values = new double[parameters.Length];

        for (int i = 0; i < parameters.Length; i++)
        {
            Console.Write($"Enter double value for '{parameters[i].Name}': ");
            if (!double.TryParse(Console.ReadLine(), out values[i]))
            {
                Console.WriteLine("Invalid number.");
                return;
            }
        }

        InvokeAndPrint(asm, selectedType, selectedMethod.Name, values);
    }
}
