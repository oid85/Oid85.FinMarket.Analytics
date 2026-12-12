namespace Oid85.FinMarket.Analytics.Core.Responses.ApiClient
{
    public class GetEmitentListResponse
    {
        public GetEmitentListResult Result { get; set; } = new ();
    }

    public class GetEmitentListResult
    {
        public List<GetEmitentListItemResponse> Emitents { get; set; } = [];
    }

    public class GetEmitentListItemResponse
    {
        public string Name { get; set; } = string.Empty;
        public string? Alias { get; set; }
        public string? Rating { get; set; }
        public string? KeyWord { get; set; }
    }
}
