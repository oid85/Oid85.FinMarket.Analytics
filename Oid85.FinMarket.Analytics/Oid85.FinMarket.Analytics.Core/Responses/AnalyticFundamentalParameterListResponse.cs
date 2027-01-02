using Oid85.FinMarket.Analytics.Core.Models;

namespace Oid85.FinMarket.Analytics.Core.Responses
{
    public class AnalyticFundamentalParameterListResponse
    {
        public List<AnalyticFundamentalParameterListItem> FundamentalParameters { get; set; } = [];
    }

    public class AnalyticFundamentalParameterListItem
    {
        public int Number { get; set; }
        public string Ticker { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Sector { get; set; } = string.Empty;
        public FundamentalScore? Score { get; set; } = null;
        public double? BenchmarkChange { get; set; }
        public string? Concept { get; set; } = string.Empty;
        public List<string> Periods { get; set; } = [];
        public List<double?> Price { get; set; } = [];
        public List<double?> NumberShares { get; set; } = [];
        public List<double?> Ebitda { get; set; } = [];
        public List<double?> OwnCapital { get; set; } = [];
        public List<double?> Liabilities { get; set; } = [];
        public List<double?> Assets { get; set; } = [];
        public List<double?> Ev { get; set; } = [];
        public List<double?> MarketCap { get; set; } = [];
        public List<double?> Dividend { get; set; } = [];
        public List<DisplayScoreParameter<double?>?> Pe { get; set; } = [];
        public List<DisplayScoreParameter<double?>?> Pbv { get; set; } = [];
        public List<DisplayScoreParameter<double?>?> Revenue { get; set; } = [];
        public List<DisplayScoreParameter<double?>?> NetProfit { get; set; } = [];
        public List<DisplayScoreParameter<double?>?> Eps { get; set; } = [];
        public List<DisplayScoreParameter<double?>?> Fcf { get; set; } = [];
        public List<DisplayScoreParameter<double?>?> NetDebt { get; set; } = [];
        public List<DisplayScoreParameter<double?>?> DividendYield { get; set; } = [];
        public List<DisplayScoreParameter<double?>?> Roa { get; set; } = [];
        public List<DisplayScoreParameter<double?>?> Roe { get; set; } = [];
        public List<DisplayScoreParameter<double?>?> EvEbitda { get; set; } = [];
        public List<DisplayScoreParameter<double?>?> NetDebtEbitda { get; set; } = [];
        public List<DisplayScoreParameter<double?>?> DebtRatio { get; set; } = [];
        public List<DisplayScoreParameter<double?>?> DebtEquity { get; set; } = [];
        public List<DisplayScoreParameter<double?>?> EbitdaRevenue { get; set; } = [];
        public List<DisplayScoreParameter<double?>?> OwnCapitalNumberShares { get; set; } = [];
        public List<DisplayScoreParameter<double?>?> DeltaMinMax { get; set; } = [];
    }
}
