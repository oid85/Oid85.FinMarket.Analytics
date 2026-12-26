using Oid85.FinMarket.Analytics.Core.Models.Base;

namespace Oid85.FinMarket.Analytics.Core.Models
{
    /// <summary>
    /// Фундаментальный параметр
    /// </summary>
    public class FundamentalParameter
    {
        public string Ticker { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Period { get; set; } = string.Empty;
        public double Value { get; set; }
    }
}
