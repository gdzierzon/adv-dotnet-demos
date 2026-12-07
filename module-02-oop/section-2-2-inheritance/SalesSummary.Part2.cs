namespace InheritanceDemo
{
    // Part 2 of a partial class (SG p. 2-65) — e.g., hand-written behavior
    public partial class SalesSummary
    {
        public string FormatReport()
        {
            return $"Region: {Region} | Total Sales: {TotalSales:C}";
        }
    }
}
