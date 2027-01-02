using Oid85.FinMarket.Analytics.Core.Models;

namespace Oid85.FinMarket.Analytics.Core.Responses
{
    public class FundamentalListResponse
    {
        public List<FundamentalListItem> FundamentalParameters { get; set; } = [];
    }

    public class FundamentalListItem
    {
        public int Number { get; set; }
        public string Ticker { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Sector { get; set; } = string.Empty;
        public List<string> Periods { get; set; } = [];
        public List<DisplayScoreParameter<double?>?> NetProfit { get; set; } = [];
    }
}
