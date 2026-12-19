using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services.Life;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Services
{
    public class SummaryService(
        ILifeSuperPortfolioService lifeSuperPortfolioService) 
        : ISummaryService
    {
        public async Task<SummaryResponse> GetSummaryAsync(SummaryRequest request)
        {
            var lifeSuperPortfolioResponse = await lifeSuperPortfolioService.GetLifeSuperPortfolioAsync(new ());

            var response = new SummaryResponse
            {
                Portfolios = [.. lifeSuperPortfolioResponse.Portfolios
                    .Where(x => x.Name != "Share")
                    .Select(x => 
                        new SummaryPortfolio
                        {
                            Description = x.Description,
                            Money = x.Money
                        })]
            };

            return response;
        }
    }
}
