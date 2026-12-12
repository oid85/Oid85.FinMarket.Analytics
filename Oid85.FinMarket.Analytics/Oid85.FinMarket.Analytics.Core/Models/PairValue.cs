namespace Oid85.FinMarket.Analytics.Core.Models
{
    /// <summary>
    /// Пара значений
    /// </summary>
    public class PairValue<TLeft, TRight>
    {
        public TLeft? Left { get; set; }
        public TRight? Right { get; set; }
    }
}
