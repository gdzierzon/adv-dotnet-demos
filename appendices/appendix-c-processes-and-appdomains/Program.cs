using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace AppendixCProcessesAndAppDomains
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("=================================================================");
            Console.WriteLine(" Appendix C: Operating System Processes & AppDomains in .NET 10");
            Console.WriteLine("=================================================================");
            Console.WriteLine();

            DemoInspectCurrentProcess();
            DemoInspectRunningProcesses();
            DemoStartChildProcess();
            DemoLegacyAppDomainRemoval();
            DemoCollectibleAssemblyLoadContext();

            Console.WriteLine("All Appendix C demos completed successfully.");
        }

        private static void DemoInspectCurrentProcess()
        {
            Console.WriteLine("--- 1. Current Process, Threads, and Loaded Modules ---");

            using Process current = Process.GetCurrentProcess();
            Console.WriteLine($"Process Name:         {current.ProcessName}");
            Console.WriteLine($"Process ID:           {current.Id}");
            Console.WriteLine($"Start Time:           {current.StartTime:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine($"Total Processor Time: {current.TotalProcessorTime}");
            Console.WriteLine($"Working Set (MB):     {current.WorkingSet64 / (1024.0 * 1024.0):F2}");
            Console.WriteLine();

            // Student Guide page C-7: Examining Threads via Process.Threads (ProcessThreadCollection)
            ProcessThreadCollection threads = current.Threads;
            Console.WriteLine($"Threads in current process ({threads.Count} total; showing up to 5):");
            int threadShown = 0;
            foreach (ProcessThread thread in threads)
            {
                if (threadShown >= 5)
                {
                    break;
                }

                string priorityText;
                // [NET 10 NOTE]: ProcessThread.PriorityLevel is supported on Windows, Linux, and FreeBSD
                // (not macOS). Guard with OperatingSystem checks to avoid CA1416 warnings and runtime errors.
                if (OperatingSystem.IsWindows() || OperatingSystem.IsLinux() || OperatingSystem.IsFreeBSD())
                {
                    try
                    {
                        priorityText = thread.PriorityLevel.ToString();
                    }
                    catch (Exception ex) when (ex is Win32Exception or InvalidOperationException)
                    {
                        priorityText = "(restricted)";
                    }
                }
                else
                {
                    priorityText = "N/A on macOS";
                }

                Console.WriteLine($"  Thread Id: {thread.Id,-8} | State: {thread.ThreadState,-12} | Priority: {priorityText}");
                threadShown++;
            }

            Console.WriteLine();

            // Inspect loaded modules
            try
            {
                ProcessModuleCollection modules = current.Modules;
                Console.WriteLine($"Loaded modules ({modules.Count} total; showing up to 5):");
                int modShown = 0;
                foreach (ProcessModule module in modules)
                {
                    if (modShown >= 5)
                    {
                        break;
                    }

                    Console.WriteLine($"  {module.ModuleName,-35} ({module.ModuleMemorySize / 1024} KB)");
                    modShown++;
                }
            }
            catch (Exception ex) when (ex is Win32Exception or PlatformNotSupportedException)
            {
                Console.WriteLine($"  Loaded modules unavailable on this OS/privilege level: {ex.Message}");
            }

            Console.WriteLine();
        }

        private static void DemoInspectRunningProcesses()
        {
            Console.WriteLine("--- 2. Inspecting Running OS Processes (Process.GetProcesses) ---");

            // Student Guide page C-6: Process.GetProcesses()
            Process[] allProcesses = Process.GetProcesses();
            Console.WriteLine($"Total running processes on this machine: {allProcesses.Length}");
            Console.WriteLine("Sample of active named processes (first 8 by ProcessName):");

            foreach (Process proc in allProcesses
                .Where(p => !string.IsNullOrWhiteSpace(p.ProcessName))
                .OrderBy(p => p.ProcessName, StringComparer.OrdinalIgnoreCase)
                .Take(8))
            {
                string startTimeText;
                string threadCountText;
                try
                {
                    // [NET 10 NOTE]: On both Windows and macOS/Linux, querying StartTime or Threads
                    // for elevated/system processes throws Win32Exception or InvalidOperationException.
                    startTimeText = proc.StartTime.ToString("HH:mm:ss");
                }
                catch (Exception)
                {
                    startTimeText = "(restricted)";
                }

                try
                {
                    threadCountText = proc.Threads.Count.ToString();
                }
                catch (Exception)
                {
                    threadCountText = "N/A";
                }

                Console.WriteLine($"  PID {proc.Id,-7} | {proc.ProcessName,-28} | Started: {startTimeText,-12} | Threads: {threadCountText}");
            }

            foreach (Process proc in allProcesses)
            {
                proc.Dispose();
            }

            Console.WriteLine();
        }

        private static void DemoStartChildProcess()
        {
            Console.WriteLine("--- 3. Starting a Child Process & Capturing Output ---");

            // [NET 10 NOTE]:
            // In .NET Framework 4.x, ProcessStartInfo.UseShellExecute defaulted to true.
            // In .NET Core / .NET 10, UseShellExecute defaults to FALSE — which is required
            // when redirecting StandardOutput / StandardError and works identically across OSes.
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = "--version",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using Process? child = Process.Start(startInfo);
            if (child is null)
            {
                Console.WriteLine("  Failed to start child process.");
                return;
            }

            string stdout = child.StandardOutput.ReadToEnd().Trim();
            string stderr = child.StandardError.ReadToEnd().Trim();
            child.WaitForExit();

            Console.WriteLine($"  Launched:  {startInfo.FileName} {startInfo.Arguments}");
            Console.WriteLine($"  Child PID: {child.Id}");
            Console.WriteLine($"  Exit Code: {child.ExitCode}");
            Console.WriteLine($"  Output:    {stdout}");
            if (!string.IsNullOrEmpty(stderr))
            {
                Console.WriteLine($"  StdErr:    {stderr}");
            }

            Console.WriteLine();
        }

        private static void DemoLegacyAppDomainRemoval()
        {
            Console.WriteLine("--- 4. Legacy AppDomain.CreateDomain in .NET 10 ---");

            // AppDomain.CurrentDomain still exists for the single process-wide domain:
            Console.WriteLine($"  AppDomain.CurrentDomain.FriendlyName = {AppDomain.CurrentDomain.FriendlyName}");
            Console.WriteLine($"  AppDomain.CurrentDomain.BaseDirectory = {AppDomain.CurrentDomain.BaseDirectory}");

            // [NET 10 NOTE]: Student Guide page C-4 calls AppDomain.CreateDomain("Sidecar").
            // In .NET 10, multiple AppDomains are NOT supported — calling CreateDomain throws
            // PlatformNotSupportedException! (For true process/security isolation, spawn a separate OS Process;
            // for assembly loading/unloading isolation, use AssemblyLoadContext below.)
            try
            {
                // Intentionally suppress SYSLIB0024 on this single line so we can demonstrate
                // the exact runtime PlatformNotSupportedException thrown in .NET 10.
#pragma warning disable SYSLIB0024
                AppDomain sidecar = AppDomain.CreateDomain("Sidecar");
#pragma warning restore SYSLIB0024
                Console.WriteLine($"  Created AppDomain: {sidecar.FriendlyName}");
            }
            catch (PlatformNotSupportedException ex)
            {
                Console.WriteLine($"  [Expected in .NET 10] AppDomain.CreateDomain(\"Sidecar\") threw PlatformNotSupportedException:");
                Console.WriteLine($"    \"{ex.Message}\"");
            }

            Console.WriteLine();
        }

        private static void DemoCollectibleAssemblyLoadContext()
        {
            Console.WriteLine("--- 5. Modern .NET 10 Replacement: Collectible AssemblyLoadContext ---");

            // Run default context version first for comparison
            Console.WriteLine($"  {IsolatedWorker.DescribeExecutionContext("Default")}");

            // Load and execute in an isolated collectible AssemblyLoadContext inside a NoInlining helper
            // so all strong references go out of scope cleanly before GC runs.
            WeakReference alcWeakRef = ExecuteInIsolatedLoadContext();

            // Trigger GC to verify the collectible AssemblyLoadContext is actually unloaded
            for (int attempt = 0; alcWeakRef.IsAlive && attempt < 10; attempt++)
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

            Console.WriteLine($"  Collectible AssemblyLoadContext unloaded by GC? {!alcWeakRef.IsAlive}");
            Console.WriteLine();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static WeakReference ExecuteInIsolatedLoadContext()
        {
            CollectiblePluginLoadContext pluginContext = new CollectiblePluginLoadContext("SidecarPluginContext");
            WeakReference weakRef = new WeakReference(pluginContext, trackResurrection: true);

            string assemblyPath = Assembly.GetExecutingAssembly().Location;
            Assembly isolatedAssembly = pluginContext.LoadFromAssemblyPath(assemblyPath);

            Type? isolatedType = isolatedAssembly.GetType(typeof(IsolatedWorker).FullName!);
            MethodInfo? method = isolatedType?.GetMethod(nameof(IsolatedWorker.DescribeExecutionContext));

            bool sameTypeAsDefault = isolatedType == typeof(IsolatedWorker);
            Console.WriteLine($"  Loaded separate copy of '{isolatedAssembly.GetName().Name}' into '{pluginContext.Name}'.");
            Console.WriteLine($"  isolatedType == typeof(IsolatedWorker)? {sameTypeAsDefault} (False proves isolation!)");

            string? result = method?.Invoke(null, new object[] { "Isolated" }) as string;
            Console.WriteLine($"  {result}");

            // Initiate cooperative unload of the collectible AssemblyLoadContext
            pluginContext.Unload();
            return weakRef;
        }
    }
}
