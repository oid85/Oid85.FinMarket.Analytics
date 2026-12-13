using System.Diagnostics;

namespace Oid85.FinMarket.Analytics.Core.Models
{
    /// <summary>
    /// Свеча
    /// </summary>
    [DebuggerDisplay("Date: {Date}, Close: {Close}")]
    public class Candle
    {
        /// <summary>
        /// Дата
        /// </summary>
        public DateOnly Date { get; set; }

        /// <summary>
        /// Открытие
        /// </summary>
        public double Open { get; set; }

        /// <summary>
        /// Закрытие
        /// </summary>
        public double Close { get; set; }

        /// <summary>
        /// Минимум
        /// </summary>
        public double Low { get; set; }

        /// <summary>
        /// Максимум
        /// </summary>
        public double High { get; set; }

        /// <summary>
        /// Объем
        /// </summary>
        public long Volume { get; set; }
    }
}
