using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Interfaces.Services.Life
{
    public interface ILifeSuperPortfolioService
    {
        Task<LifeSuperPortfolioResponse> GetLifeSuperPortfolioAsync(LifeSuperPortfolioRequest request);
        Task<LifeSuperPortfolioUpdateWeightResponse> UpdateWeightAsync(LifeSuperPortfolioUpdateWeightRequest request);
        Task SaveMoneyAsync();        
    }
}
