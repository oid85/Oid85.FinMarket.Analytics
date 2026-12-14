namespace Oid85.FinMarket.Analytics.Core.Responses
{
    public class AnalyticInstrumentListResponse
    {
        public List<AnalyticInstrumentListItemResponse> Instruments { get; set; }
    }

    public class AnalyticInstrumentListItemResponse
    {
        public Guid Id { get; set; }
        public string Ticker { get; set; }
        public string Name { get; set; }
        public bool IsSelected { get; set; }
        public string Type { get; set; }
    }
}
