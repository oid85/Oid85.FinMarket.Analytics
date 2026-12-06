using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Interfaces.Services.Life
{
    public interface IEtfFollowTrendLifePortfolioService
    {
        Task<LifePortfolioResponse> GetPositionListAsync(LifePortfolioRequest request);
    }
}
