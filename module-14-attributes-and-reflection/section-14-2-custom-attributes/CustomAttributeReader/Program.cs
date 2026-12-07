using System.Reflection;
using PluginContractsLib;

namespace CustomAttributeReader;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Module 14 (§14-2): Custom Attributes & Reading Metadata ===\n");

        Type[] targetTypes = { typeof(InventoryWidget), typeof(OrderValidator) };

        foreach (Type ty in targetTypes)
        {
            Console.WriteLine($"Class: {ty.FullName}");

            // Classic Student Guide pattern (p. 14-34): GetCustomAttributes(typeof(...), inherit: false)
            if (ty.IsDefined(typeof(DeveloperInfoAttribute), inherit: false))
            {
                object[] devAttrs = ty.GetCustomAttributes(typeof(DeveloperInfoAttribute), inherit: false);
                foreach (DeveloperInfoAttribute dia in devAttrs)
                {
                    Console.WriteLine(
                        $"  [DeveloperInfo] {dia.DeveloperName} | Desc: \"{dia.Description}\" | " +
                        $"Tested: {dia.Tested} | Reviewed: {dia.ReviewedDate}");
                }
            }

            // Modern generic helper: GetCustomAttribute<T>()
            AuditTagAttribute? audit = ty.GetCustomAttribute<AuditTagAttribute>(inherit: false);
            if (audit is not null)
            {
                Console.WriteLine($"  [AuditTag] Category: {audit.Category}, Retention: {audit.RetentionDays} days");
            }

            // Inspect properties with [AuditTag]
            foreach (PropertyInfo prop in ty.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                AuditTagAttribute? propAudit = prop.GetCustomAttribute<AuditTagAttribute>();
                if (propAudit is not null)
                {
                    Console.WriteLine(
                        $"  Property {prop.Name} -> [AuditTag] Category: {propAudit.Category}, " +
                        $"Retention: {propAudit.RetentionDays} days");
                }
            }

            // Inspect methods with [DeveloperInfo]
            foreach (MethodInfo method in ty.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                IEnumerable<DeveloperInfoAttribute> methodDevs =
                    method.GetCustomAttributes<DeveloperInfoAttribute>(inherit: false);

                foreach (DeveloperInfoAttribute dia in methodDevs)
                {
                    Console.WriteLine(
                        $"  Method {method.Name}() -> [DeveloperInfo] {dia.DeveloperName} | " +
                        $"Desc: \"{dia.Description}\" | Tested: {dia.Tested}");
                }
            }

            Console.WriteLine();
        }
    }
}
