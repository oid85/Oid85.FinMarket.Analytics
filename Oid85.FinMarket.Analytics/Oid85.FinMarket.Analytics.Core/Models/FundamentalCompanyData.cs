namespace Oid85.FinMarket.Analytics.Core.Models
{
    public class FundamentalCompanyData
    {
        public string Ticker { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string CompanySector { get; set; } = string.Empty;
        public string CompanyDescription { get; set; } = string.Empty;        
        public double Price { get; set; }
        public string ColorFill { get; set; } = string.Empty;
        public double Rating { get; set; }
        public Dictionary<string, FundamentalCompanyParameter> Parameters { get; set; } = [];
    }

    public class FundamentalCompanyParameter
    {
        public string Name { get; set; } = string.Empty;
        public string ParameterDescription { get; set; } = string.Empty;
        public string EUnit { get; set; } = string.Empty;
        public string ColorFill { get; set; } = string.Empty;
        public double Ratio { get; set; }
        public string RatioDescription { get; set; } = string.Empty;
        public int ActualYear { get; set; }
        public double ActualValue { get; set; }
        public Dictionary<int, double> HistoryValues { get; set; } = [];
    }
}
