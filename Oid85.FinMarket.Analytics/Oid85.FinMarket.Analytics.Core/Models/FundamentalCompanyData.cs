using Oid85.FinMarket.Analytics.Common.KnownConstants;

namespace Oid85.FinMarket.Analytics.Core.Models
{
    public class FundamentalCompanyData
    {
        public int Number { get; set; }
        public string Ticker { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string CompanySector { get; set; } = string.Empty;     
        public double? Price { get; set; }
        public string ColorFill { get; set; } = KnownColors.White;
        public double Score { get; set; }
        public Dictionary<string, FundamentalCompanyParameter?> Parameters { get; set; } = [];
        public DividendCriteria? DividendCriteria { get; set; } = new();
    }

    public class FundamentalCompanyParameter
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string MeasureUnit { get; set; } = string.Empty;
        public string ColorFill { get; set; } = KnownColors.White;
        public double Score { get; set; }
        public string ScoreText { get; set; } = string.Empty;
        public string ScoreShortText { get; set; } = string.Empty;
        public string? LastPeriod { get; set; } = string.Empty;
        public double? LastValue { get; set; }
        public bool IsActual { get; set; }
        public Dictionary<string, double?> History { get; set; } = [];
    }

    public class DividendCriteria
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ColorFill { get; set; } = KnownColors.White;
        public double Score { get; set; }
        public string ScoreText { get; set; } = string.Empty;
        public string ScoreShortText { get; set; } = string.Empty;
        public bool IsDividendAristocrat { get; set; }
    }
}
