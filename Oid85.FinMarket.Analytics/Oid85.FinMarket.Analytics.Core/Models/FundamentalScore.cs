namespace Oid85.FinMarket.Analytics.Core.Models
{
    public class FundamentalScore
    {
        public DisplayScoreParameter<double?>? MarketCap { get; set; } = null;
        public DisplayScoreParameter<double?>? Pe { get; set; } = null;
        public DisplayScoreParameter<double?>? Pbv { get; set; } = null;
        public DisplayScoreParameter<double?>? EvEbitda { get; set; } = null;
        public DisplayScoreParameter<double?>? NetDebtEbitda { get; set; } = null;
        public DisplayScoreParameter<double?>? NetDebt { get; set; } = null;
        public DisplayScoreParameter<double?>? DebtRatio { get; set; } = null;
        public DisplayScoreParameter<double?>? DebtEquity { get; set; } = null;
        public DisplayScoreParameter<double?>? NetProfit { get; set; } = null;
        public DisplayScoreParameter<double?>? Fcf { get; set; } = null;
        public DisplayScoreParameter<double?>? Eps { get; set; } = null;
        public DisplayScoreParameter<double?>? Roa { get; set; } = null;
        public DisplayScoreParameter<double?>? Roe { get; set; } = null;
        public DisplayScoreParameter<double?>? EbitdaRevenue { get; set; } = null;
        public DisplayScoreParameter<double?>? DividendYield { get; set; } = null;
        public DisplayScoreParameter<bool?>? DividendAristocrat { get; set; } = null;
        public DisplayParameter<double> Score { get; set; } = new();
    }
}
