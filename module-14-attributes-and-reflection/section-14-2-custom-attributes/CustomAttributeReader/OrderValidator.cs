using PluginContractsLib;

namespace CustomAttributeReader;

[DeveloperInfo("Maya Lin", Description = "Handles order validation", Tested = false)]
public class OrderValidator
{
    [DeveloperInfo("Maya Lin", Description = "Checks order subtotal limits", Tested = true)]
    public bool IsWithinLimit(decimal total) => total > 0 && total <= 10_000m;
}
