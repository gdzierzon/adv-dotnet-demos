using System.Reflection;
using System.Runtime.Loader;

namespace AppendixCProcessesAndAppDomains
{
    /// <summary>
    /// Modern .NET 10 replacement for secondary AppDomains: a collectible AssemblyLoadContext.
    /// </summary>
    // [NET 10 NOTE]: AppDomain.CreateDomain is NOT supported in .NET Core / .NET 5+ / .NET 10.
    // AssemblyLoadContext (System.Runtime.Loader) provides assembly load isolation and,
    // when created with isCollectible: true, supports dynamic unloading via Unload().
    internal sealed class CollectiblePluginLoadContext : AssemblyLoadContext
    {
        public CollectiblePluginLoadContext(string name)
            : base(name, isCollectible: true)
        {
        }

        protected override Assembly? Load(AssemblyName assemblyName)
        {
            // Fall back to the default load context for framework/shared assemblies.
            return null;
        }
    }
}
