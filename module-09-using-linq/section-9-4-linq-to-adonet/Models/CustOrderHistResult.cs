namespace Section9_4_LinqToAdoNet.Models
{
    /// <summary>
    /// DTO for Northwind's CustOrderHist stored procedure results, mapped via EF Core 10
    /// Database.SqlQuery&lt;CustOrderHistResult&gt;($"EXEC CustOrderHist {customerId}").
    /// </summary>
    public class CustOrderHistResult
    {
        public string ProductName { get; set; } = string.Empty;
        public int Total { get; set; }
    }
}
