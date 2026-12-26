using Oid85.FinMarket.Analytics.Core.Models;

namespace Oid85.FinMarket.Analytics.Core.Responses
{
    public class FundamentalListResponse
    {
        public Dictionary<string, FundamentalCompanyData> FundamentalData { get; set; } = [];
    }
}
