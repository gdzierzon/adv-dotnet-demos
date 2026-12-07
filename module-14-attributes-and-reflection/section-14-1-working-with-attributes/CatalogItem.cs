using System.Diagnostics;

namespace WorkingWithAttributes;

// [DebuggerDisplay] controls how instances appear in the Visual Studio debugger Watch/Locals windows.
[DebuggerDisplay("CatalogItem: {Name} (SKU={Sku}, Price={UnitPrice:C})")]
public class CatalogItem
{
    public string Sku { get; }
    public string Name { get; set; }
    public decimal UnitPrice { get; set; }

    public CatalogItem(string sku, string name, decimal unitPrice)
    {
        Sku = sku;
        Name = name;
        UnitPrice = unitPrice;
    }

    // Student Guide §14-1 (pp. 14-9 to 14-10): [Obsolete] with positional parameters
    // Setting the second parameter (or named property) to true turns usage into a compile error:
    //   [Obsolete("Use Reorder(int) instead.", error: true)]
    [Obsolete("Use Reorder(int quantity) instead.", false)]
    public void Reorder()
    {
        Console.WriteLine($"  [Legacy Reorder()] Reordering default batch of 10 units for {Name}.");
    }

    public void Reorder(int quantity)
    {
        Console.WriteLine($"  [Reorder(int)] Reordering {quantity} units of {Name} (SKU {Sku}).");
    }
}
