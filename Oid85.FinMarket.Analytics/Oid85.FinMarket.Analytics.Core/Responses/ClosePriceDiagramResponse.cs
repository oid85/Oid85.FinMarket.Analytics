namespace Oid85.FinMarket.Analytics.Core.Responses
{
    public class ClosePriceDiagramResponse
    {
        public List<ClosePriceDiagramItemResponse> Items { get; set; } = [];
    }

    public class ClosePriceDiagramItemResponse
    {
        public string Ticker { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public List<ClosePriceDiagramDateValueResponse> Data { get; set; } = [];
        public string TrendState { get; set; } = string.Empty;
        public double? DividendYield { get; set; }
    }

    public class ClosePriceDiagramDateValueResponse
    {
        public DateOnly? Date { get; set; } = null;
        public double? Value { get; set; } = null;
    }
}
