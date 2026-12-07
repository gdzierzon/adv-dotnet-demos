using PluginContractsLib;

namespace CustomAttributeReader;

// Multiple [DeveloperInfo] attributes allowed because AllowMultiple = true (Student Guide p. 14-17).
[DeveloperInfo("Siddalee Grace", Description = "Initial lightweight widget", Tested = true, ReviewedDate = "2026-01-15")]
[DeveloperInfo("Ian Auston", Description = "Added heavyweight batch mode", Tested = true, ReviewedDate = "2026-02-20")]
[AuditTag("Inventory", RetentionDays = 180)]
public class InventoryWidget
{
    [AuditTag("Pricing", RetentionDays = 365)]
    public decimal UnitCost { get; set; }

    [DeveloperInfo("Ezra Aiden", Description = "Computes restock threshold", Tested = true)]
    public int CalculateReorderPoint(int dailyUsage, int leadTimeDays)
    {
        return dailyUsage * leadTimeDays;
    }
}
