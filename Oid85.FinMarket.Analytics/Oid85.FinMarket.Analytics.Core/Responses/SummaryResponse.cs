namespace Oid85.FinMarket.Analytics.Core.Responses
{
    public class SummaryResponse
    {
        public List<SummaryPortfolio> Portfolios { get; set; } = [];
    }

    public class SummaryPortfolio
    {
        public string Description { get; set; } = string.Empty;
        public double Money { get; set; }
    }
}
