using System.Threading.Tasks;

namespace TaskParallelLibraryDemo
{
    // Interface & Mock for Task.FromResult demo (Student Guide pp. 11-29 to 11-30)
    interface IExchangeRateService
    {
        Task<decimal> GetRateAsync(string currencyPair);
    }
}
