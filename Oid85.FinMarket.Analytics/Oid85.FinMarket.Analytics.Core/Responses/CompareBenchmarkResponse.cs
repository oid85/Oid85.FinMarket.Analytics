namespace Oid85.FinMarket.Analytics.Core.Responses
{
    public class CompareBenchmarkResponse
    {
        public List<CompareBenchmarkData> Data { get; set; } = [];
    }

    public class CompareBenchmarkData
    {
        public DateOnly Date { get; set; }
        public CompareBenchmarkItem BenchmarkItem { get; set; } = new ();
        public List<CompareBenchmarkItem> MoreItems { get; set; } = [];
        public List<CompareBenchmarkItem> LessItems { get; set; } = [];
    }

    public class CompareBenchmarkItem
    {
        public DateOnly Date { get; set; }
        public string Ticker { get; set; } = string.Empty;        
        public double? DeltaYieldBenchmark { get; set; } = null;
		public double? Yield { get; set; } = null;
        public double? Price { get; set; } = null;
        public string ColorFill { get; set; } = string.Empty;
    }
}
