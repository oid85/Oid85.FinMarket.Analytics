namespace Oid85.FinMarket.Analytics.Core.Responses.ApiClient
{
    public class GetFundamentalParameterListResponse
    {
        public GetFundamentalParameterListResult Result { get; set; }
    }

    public class GetFundamentalParameterListResult
    {
        public List<FundamentalParameterListItem> FundamentalParameters { get; set; }
    }

    public class FundamentalParameterListItem
    {
        public Guid Id { get; set; }
        public string Ticker { get; set; }
        public string Type { get; set; }
        public string Period { get; set; }
        public double Value { get; set; }
        public string ExtData { get; set; }
    }
}
