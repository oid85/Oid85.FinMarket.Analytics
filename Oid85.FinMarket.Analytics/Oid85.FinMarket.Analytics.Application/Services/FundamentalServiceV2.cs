using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Common.KnownConstants;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Services
{
    public class FundamentalServiceV2(
        IDataServiceV2 dataService) 
        : IFundamentalServiceV2
    {
        public async Task<FundamentalListResponse> GetFundamentalListAsync(FundamentalListRequest request)
        {
            var instrumentData = (await dataService.GetInstrumentDataAsync())
                .Where(x => x.Value.Type == KnownInstrumentTypes.Share)
                .ToDictionary();

            List<string> tickers = [.. instrumentData.Keys];

            var fundamentalData = await dataService.GetFundamentalDataAsync(tickers);
            
            return new FundamentalListResponse { FundamentalData = fundamentalData };
        }
    }
}
