using System.Runtime.Loader;

namespace AppendixCProcessesAndAppDomains
{
    /// <summary>
    /// Helper class that will be loaded into an isolated collectible AssemblyLoadContext
    /// to prove type identity isolation and clean unloading in .NET 10.
    /// </summary>
    public static class IsolatedWorker
    {
        public static string DescribeExecutionContext(string label)
        {
            AssemblyLoadContext? currentContext = AssemblyLoadContext.GetLoadContext(typeof(IsolatedWorker).Assembly);
            return $"[{label}] Running inside AssemblyLoadContext '{currentContext?.Name ?? "(unnamed)"}' " +
                   $"(IsCollectible={currentContext?.IsCollectible})";
        }
    }
}
