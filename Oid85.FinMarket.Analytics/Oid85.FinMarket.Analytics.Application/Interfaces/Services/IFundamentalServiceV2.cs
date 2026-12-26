using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Interfaces.Services
{
    public interface IFundamentalServiceV2
    {
        Task<FundamentalListResponse> GetFundamentalListAsync(FundamentalListRequest request);
    }
}
