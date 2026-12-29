namespace Oid85.FinMarket.Analytics.Core.Responses
{
    public class CompareSmaResponse
    {
        public List<CompareSmaData> Data { get; set; } = [];
    }

    public class CompareSmaData
    {
        public DateOnly Date { get; set; }        
        public List<CompareSmaItem> MoreItems { get; set; } = [];
        public List<CompareSmaItem> LessItems { get; set; } = [];
    }

    public class CompareSmaItem
    {
        public DateOnly Date { get; set; }
        public string Ticker { get; set; } = string.Empty;        
        public double? DeltaPercentSma { get; set; } = null;
		public double? Yield { get; set; } = null;
        public double? Price { get; set; } = null;
        public string ColorFill { get; set; } = string.Empty;
    }
}
