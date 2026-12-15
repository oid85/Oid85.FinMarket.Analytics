using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Interfaces.Services.Life
{
    public interface IShareLifePortfolioService
    {
        Task<LifePortfolioResponse> GetPositionListAsync(LifePortfolioRequest request);
        Task<LifePortfolioImportResponse> ImportPositionListAsync(LifePortfolioImportRequest request);
        Task<LifePortfolioUpdateSizeResponse> UpdateSizeAsync(LifePortfolioUpdateSizeRequest request);
    }
}
