using Oid85.FinMarket.Analytics.Core.Models;

namespace Oid85.FinMarket.Analytics.Core.Responses
{
    public class DividendListResponse
    {
        public List<DividendListItem> Items { get; set; } = [];
    }

    public class DividendListItem
    {
        public int Number { get; set; }
        public string Ticker { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Sector { get; set; } = string.Empty;
        public double? Sum { get; set; } = null;
        public double? Yield { get; set; }
        public string Url { get; set; } = string.Empty;
        public string ColorFill { get; set; } = string.Empty;
    }
}
