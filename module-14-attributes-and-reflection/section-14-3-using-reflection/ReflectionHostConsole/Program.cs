using System.Reflection;
using System.Runtime.Loader;
using ToolContractsLib;

namespace ReflectionHostConsole;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Module 14 (§14-3): Reflection & Dynamic Loading (Console Host) ===\n");

        string? dllPath = ResolvePluginAssemblyPath(args);
        if (dllPath is null)
        {
            Console.WriteLine("Could not locate SampleToolsLib.dll.");
            Console.WriteLine("Build SampleToolsLib first (dotnet build ../SampleToolsLib), or pass a DLL path as an argument:");
            Console.WriteLine("  dotnet run -- /path/to/SampleToolsLib.dll");
            return;
        }

        Console.WriteLine($"Loading plugin assembly dynamically via Assembly.LoadFrom:\n  {dllPath}\n");
        Assembly pluginAsm = Assembly.LoadFrom(dllPath);
        Console.WriteLine($"Loaded Assembly FullName: {pluginAsm.FullName}\n");

        // 1. Discover types (gracefully handling WinForms types when hosted in a plain net10.0 console process)
        List<Type> loadableTypes = GetLoadableTypes(pluginAsm, out int skippedWinFormsCount);

        Console.WriteLine($"1. Discovered {loadableTypes.Count} loadable type(s) in {pluginAsm.GetName().Name}:");
        if (skippedWinFormsCount > 0)
        {
            Console.WriteLine(
                $"   (Skipped {skippedWinFormsCount} WinForms Form type(s) because this plain net10.0 console host " +
                "does not load System.Windows.Forms; run ReflectionHostWinForms on Windows to launch those screens!)");
        }

        foreach (Type ty in loadableTypes)
        {
            Console.WriteLine($"\n   Type: {ty.FullName} (Base: {ty.BaseType?.Name})");

            // Check for [ToolScreenAttribute]
            ToolScreenAttribute? screenAttr = ty.GetCustomAttribute<ToolScreenAttribute>(inherit: false);
            if (screenAttr is not null)
            {
                Console.WriteLine($"     [ToolScreen] Title=\"{screenAttr.Title}\", Category=\"{screenAttr.Category}\"");
            }

            // Student Guide p. 14-31: Public declared members
            Console.WriteLine("     Public declared members:");
            foreach (MemberInfo mi in ty.GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                Console.WriteLine($"       - {mi.MemberType,-11} {mi.Name}");
            }

            // Student Guide p. 14-32: BindingFlags.NonPublic | BindingFlags.Instance
            FieldInfo[] privateFields = ty.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            if (privateFields.Length > 0)
            {
                Console.WriteLine("     Non-public instance fields (BindingFlags.NonPublic | BindingFlags.Instance):");
                foreach (FieldInfo fi in privateFields)
                {
                    Console.WriteLine($"       - {fi.FieldType.Name} {fi.Name}");
                }
            }
        }

        // 2. Dynamically instantiate IToolPlugin implementations with Activator.CreateInstance
        Console.WriteLine("\n2. Instantiating IToolPlugin types via Activator.CreateInstance:");
        List<Type> pluginTypes = loadableTypes
            .Where(t => typeof(IToolPlugin).IsAssignableFrom(t) && t.IsClass && !t.IsAbstract)
            .ToList();

        string sampleInput = "Reflection in dotnet 10 enables plugin architectures in dotnet";

        foreach (Type pluginType in pluginTypes)
        {
            object? rawInstance = Activator.CreateInstance(pluginType);
            if (rawInstance is IToolPlugin plugin)
            {
                Console.WriteLine($"   [{plugin.Name}] {plugin.Description}");
                Console.WriteLine($"     Interface call Run(...) -> {plugin.Run(sampleInput)}");
            }
        }

        // 3. Late-bound method invocation via MethodInfo.Invoke (Student Guide p. 14-42)
        Console.WriteLine("\n3. Late-bound invocation via MethodInfo.Invoke (Student Guide p. 14-42):");
        Type? textStatsType = loadableTypes.FirstOrDefault(t => t.Name == "TextStatsPlugin");
        if (textStatsType is not null)
        {
            object? instance = pluginAsm.CreateInstance(textStatsType.FullName!);
            MethodInfo? analyzeMethod = textStatsType.GetMethod("AnalyzeWords");
            if (instance is not null && analyzeMethod is not null)
            {
                object[] invokeArgs = { "Hello hello WORLD world", true };
                object? result = analyzeMethod.Invoke(instance, invokeArgs);
                Console.WriteLine($"   TextStatsPlugin.AnalyzeWords(\"Hello hello WORLD world\", true) -> {result}");
            }
        }

        // 4. Late-bound invocation via C# 'dynamic' (Student Guide p. 14-40)
        Console.WriteLine("\n4. Late-bound invocation via C# 'dynamic' (Student Guide p. 14-40):");
        Type? hashType = loadableTypes.FirstOrDefault(t => t.Name == "HashChecksumPlugin");
        if (hashType is not null)
        {
            dynamic? dynPlugin = Activator.CreateInstance(hashType);
            if (dynPlugin is not null)
            {
                string tag = dynPlugin.FormatTag("BUILD", 8);
                Console.WriteLine($"   dynamic HashChecksumPlugin.FormatTag(\"BUILD\", 8) -> {tag}");
            }
        }

        // 5. .NET 10 Collectible AssemblyLoadContext demo (modern replacement for AppDomain plugin unloading)
        Console.WriteLine("\n5. .NET 10 AssemblyLoadContext (Collectible / Unloadable Plugin Context):");
        DemonstrateCollectibleLoadContext(dllPath);
    }

    private static void DemonstrateCollectibleLoadContext(string dllPath)
    {
        AssemblyLoadContext alc = new AssemblyLoadContext("DemoPluginContext", isCollectible: true);
        try
        {
            Assembly isolatedAsm = alc.LoadFromAssemblyPath(Path.GetFullPath(dllPath));
            Console.WriteLine($"   Loaded '{isolatedAsm.GetName().Name}' inside collectible ALC '{alc.Name}'.");
            Console.WriteLine($"   IsCollectible = {alc.IsCollectible}");
        }
        finally
        {
            alc.Unload();
            Console.WriteLine("   Called alc.Unload() — assembly memory can now be reclaimed by GC.");
        }
    }

    private static List<Type> GetLoadableTypes(Assembly asm, out int skippedCount)
    {
        skippedCount = 0;
        try
        {
            return asm.GetTypes().ToList();
        }
        catch (ReflectionTypeLoadException ex)
        {
            List<Type> valid = new List<Type>();
            foreach (Type? t in ex.Types)
            {
                if (t is not null)
                {
                    valid.Add(t);
                }
                else
                {
                    skippedCount++;
                }
            }
            return valid;
        }
    }

    private static string? ResolvePluginAssemblyPath(string[] args)
    {
        if (args.Length > 0 && File.Exists(args[0]))
        {
            return Path.GetFullPath(args[0]);
        }

        // Search relative to current working directory and AppContext.BaseDirectory
        string[] candidateRoots =
        {
            Directory.GetCurrentDirectory(),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."))
        };

        string[] relativeCandidates =
        {
            Path.Combine("..", "SampleToolsLib", "bin", "Debug", "net10.0-windows", "SampleToolsLib.dll"),
            Path.Combine("..", "SampleToolsLib", "bin", "Release", "net10.0-windows", "SampleToolsLib.dll")
        };

        foreach (string root in candidateRoots)
        {
            foreach (string rel in relativeCandidates)
            {
                string full = Path.GetFullPath(Path.Combine(root, rel));
                if (File.Exists(full))
                {
                    return full;
                }
            }
        }

        return null;
    }
}
