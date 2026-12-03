using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Interfaces.Services
{
    public interface IBondLifePortfolioService
    {
        Task<LifeBondPortfolioResponse> GetPositionListAsync(LifePortfolioRequest request);
        Task<LifePortfolioImportResponse> ImportPositionListAsync(LifePortfolioImportRequest request);
    }
}
