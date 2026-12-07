using System;

namespace EventsDemo
{
    public class StockTicker
    {
        private decimal _price;

        public string Symbol { get; }

        public StockTicker(string symbol, decimal initialPrice)
        {
            Symbol = symbol;
            _price = initialPrice;
        }

        // [NET 10 NOTE]: Standard EventHandler<TEventArgs> eliminates the need to define a separate
        // custom delegate type for every event.
        public event EventHandler<PriceChangedEventArgs>? PriceChanged;

        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice == _price) return;

            decimal oldPrice = _price;
            _price = newPrice;
            PriceChanged?.Invoke(this, new PriceChangedEventArgs(Symbol, oldPrice, newPrice));
        }
    }
}
