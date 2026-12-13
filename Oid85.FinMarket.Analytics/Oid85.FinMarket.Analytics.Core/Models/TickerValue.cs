namespace Oid85.FinMarket.Analytics.Core.Models
{
    /// <summary>
    /// Тикер - значение
    /// </summary>
    public class TickerValue<T>
    {
        public string Ticker { get; set; }
        public T Value { get; set; }
    }
}
