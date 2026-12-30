using Oid85.FinMarket.Analytics.Common.KnownConstants;

namespace Oid85.FinMarket.Analytics.Core.Responses
{
    public class SummaryResponse
    {
        public List<SummaryMoneyPortfolio> SummaryMoneyPortfolios { get; set; } = [];
        public SummaryStrategyPortfolio Momentum { get; set; } = new();
        public SummaryStrategyPortfolio ShareWeekUltimateSmoother { get; set; } = new();
        public SummaryStrategyPortfolio EtfWeekUltimateSmoother { get; set; } = new();
        public SummaryStrategyPortfolio FutureWeekUltimateSmoother { get; set; } = new();
        public SummaryBalancePortfolio Share { get; set; } = new();
        public SummaryBalancePortfolio SevenEtf { get; set; } = new();
        public SummaryBalancePortfolio ThreeEtf { get; set; } = new();
    }

    public class SummaryMoneyPortfolio
    {
        public string Description { get; set; } = string.Empty;
        public double TotalSum { get; set; }
        public double Money { get; set; }
        public string ColorFill { get; set; } = KnownColors.White;
    }

    public class SummaryStrategyPortfolio
    {
        public string Description { get; set; } = string.Empty;
        public List<SummaryPositionTicker> PositionTickers { get; set; } = [];
        public List<SummaryStrategySignal> Signals { get; set; } = [];
    }

    public class SummaryPositionTicker
    {
        public string Ticker { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string ColorFill { get; set; } = KnownColors.White;
    }

    public class SummaryStrategySignal
    {
        public string Ticker { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string ColorFill { get; set; } = KnownColors.White;
        public double Delta { get; set; }
    }

    public class SummaryBalancePortfolio
    {
        public string Description { get; set; } = string.Empty;
        public List<SummaryPositionTicker> PositionTickers { get; set; } = [];
    }
}
