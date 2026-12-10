namespace TaskParallelLibraryDemo;

// A mock for testing: returns fixed rates without calling any web service.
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

        // The interface requires a Task, but we already have the answer:
        // Task.FromResult wraps it in a task that is already finished.
        return Task.FromResult(rate);
    }
}
