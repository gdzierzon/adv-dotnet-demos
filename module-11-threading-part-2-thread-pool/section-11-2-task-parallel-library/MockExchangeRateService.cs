using System.Threading.Tasks;

namespace TaskParallelLibraryDemo
{
    class MockExchangeRateService : IExchangeRateService
    {
        public Task<decimal> GetRateAsync(string currencyPair)
        {
            decimal rate = currencyPair switch
            {
                "USD/EUR" => 0.92m,
                "USD/GBP" => 0.79m,
                _ => 1.00m
            };

            // Returns an already-completed Task<decimal> with zero thread allocation!
            return Task.FromResult(rate);
        }
    }
}
