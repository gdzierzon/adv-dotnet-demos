using System;

namespace EventsDemo
{
    // ------------------------------------------------------------------------
    // Part 2: Modern Generic EventHandler<TEventArgs> Pattern (StockTicker)
    // ------------------------------------------------------------------------
    public class PriceChangedEventArgs : EventArgs
    {
        public string Symbol { get; }
        public decimal OldPrice { get; }
        public decimal NewPrice { get; }
        public decimal Change => NewPrice - OldPrice;

        public PriceChangedEventArgs(string symbol, decimal oldPrice, decimal newPrice)
        {
            Symbol = symbol;
            OldPrice = oldPrice;
            NewPrice = newPrice;
        }
    }
}
