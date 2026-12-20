using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services.Life;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Services
{
    public class SummaryService(
        ILifeSuperPortfolioService lifeSuperPortfolioService,
        IShareMomentumLifePortfolioService shareMomentumLifePortfolioService,
        IShareFollowTrendLifePortfolioService shareFollowTrendLifePortfolioService,
        IEtfFollowTrendLifePortfolioService etfFollowTrendLifePortfolioService,
        IShareLifePortfolioService shareLifePortfolioService,
        ISevenEtfLifePortfolioService sevenEtfLifePortfolioService,
        IThreeEtfLifePortfolioService threeEtfLifePortfolioService) 
        : ISummaryService
    {
        public async Task<SummaryResponse> GetSummaryAsync(SummaryRequest request)
        {
            var lifeSuperPortfolioResponse = await lifeSuperPortfolioService.GetLifeSuperPortfolioAsync(new ());

            var response = new SummaryResponse
            {
                SummaryMoneyPortfolios = [.. lifeSuperPortfolioResponse.Portfolios
                    .Where(x => x.Name != "Share")
                    .Select(x => 
                        new SummaryMoneyPortfolio
                        {
                            Description = x.Description,
                            Money = x.Money
                        })]
            };

            var shareMomentumPortfolio = await shareMomentumLifePortfolioService.GetPositionListAsync(new());
            var shareFollowTrendPortfolio = await shareFollowTrendLifePortfolioService.GetPositionListAsync(new());
            var etfFollowTrendPortfolio = await etfFollowTrendLifePortfolioService.GetPositionListAsync(new());
            var sharePortfolio = await shareLifePortfolioService.GetPositionListAsync(new());
            var sevenEtfPortfolio = await sevenEtfLifePortfolioService.GetPositionListAsync(new());
            var threeEtfPortfolio = await threeEtfLifePortfolioService.GetPositionListAsync(new());

            var momentumPositionTickers = shareMomentumPortfolio.PortfolioPositions.Select(x => x.Ticker).ToList();
            var shareFollowTrendPositionTickers = shareFollowTrendPortfolio.PortfolioPositions.Select(x => x.Ticker).ToList();
            var etfFollowTrendPositionTickers = etfFollowTrendPortfolio.PortfolioPositions.Select(x => x.Ticker).ToList();
            var sharePositionTickers = sharePortfolio.PortfolioPositions.Select(x => x.Ticker).ToList();
            var sevenEtfPositionTickers = sevenEtfPortfolio.PortfolioPositions.Select(x => x.Ticker).ToList();
            var threeEtfPositionTickers = threeEtfPortfolio.PortfolioPositions.Select(x => x.Ticker).ToList();

            response.Momentum.Description = "Акции Моментум (Ф)";
            response.Momentum.PositionTickers = momentumPositionTickers;

            response.ShareWeekUltimateSmoother.Description = "Акции Следование тренду (Ф)";
            response.ShareWeekUltimateSmoother.PositionTickers = shareFollowTrendPositionTickers;

            response.EtfWeekUltimateSmoother.Description = "ETF Следование тренду (Т)";
            response.EtfWeekUltimateSmoother.PositionTickers = etfFollowTrendPositionTickers;

            response.Share.Description = "Акции Баланс (А)";
            response.Share.PositionTickers = sharePositionTickers;

            response.SevenEtf.Description = "ETF Баланс (Т)";
            response.SevenEtf.PositionTickers = sevenEtfPositionTickers;

            response.ThreeEtf.Description = "ETF Баланс (Ф)";
            response.ThreeEtf.PositionTickers = threeEtfPositionTickers;

            return response;
        }
    }
}
