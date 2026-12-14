namespace Oid85.FinMarket.Analytics.Core.Responses
{
    public class CompareTrendResponse
    {
        public List<CompareTrendSeriesResponse> Series { get; set; } = [];
    }

    public class CompareTrendSeriesResponse
    {
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public List<CompareTrendSeriesItemResponse> Data { get; set; } = [];
    }

    public class CompareTrendSeriesItemResponse
    {
        public DateOnly Date { get; set; }
        public double? Value { get; set; } = null;
    }
}
