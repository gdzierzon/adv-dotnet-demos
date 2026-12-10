namespace TaskParallelLibraryDemo;

// An async service interface. The real version would call a web API.
interface IExchangeRateService
{
    Task<decimal> GetRateAsync(string currencyPair);
}
