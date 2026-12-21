using Oid85.FinMarket.Analytics.Application.Interfaces.Repositories;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services.Life;
using Oid85.FinMarket.Analytics.Common.KnownConstants;
using Oid85.FinMarket.Analytics.Common.Utils;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Services
{
    public class SummaryService(
        IDataServiceV2 dataService,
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
            List<string> shareTickers = ["NMTP", "MRKP", "HEAD", "SIBN", "TRNFP", "MRKV", "MSRS", "MTSS", "SFIN", "IRAO", "SBER", "AQUA", "TATNP", "LKOH", "LSNGP", "MOEX"];
            List<string> etfTickers = ["TDIV", "TITR", "TMOS", "TRND", "TBRU", "TOFZ", "TGLD", "TLCB", "TCNY"];
            List<string> tickers = [.. shareTickers, .. etfTickers];

            int momentumPeriod = 30;
            int ultimateSmootherPeriod = 8;

            var momentumData = await dataService.GetMomentumDataAsync(tickers, momentumPeriod);
            var ultimateSmootherDeltaData = await dataService.GetWeekUltimateSmootherDeltaDataAsync(tickers, ultimateSmootherPeriod);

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
            response.Momentum.Signals = [.. shareTickers
                .Select(x =>
                new SummaryStrategySignal
                {
                    Ticker = x,
                    Delta = momentumData[x].RoundTo(2),
                    ColorFill = momentumData[x] switch
                    {
                        > 0.0 => KnownColors.LightGreen,
                        < 0.0 => KnownColors.LightRed,
                        _ => KnownColors.White
                    }
                })
                .Where(x => x.Delta != 0.0)
                .OrderByDescending(x => x.Delta)];

            response.ShareWeekUltimateSmoother.Description = "Акции Следование тренду (Ф)";
            response.ShareWeekUltimateSmoother.PositionTickers = shareFollowTrendPositionTickers;
            response.ShareWeekUltimateSmoother.Signals = [.. shareTickers
                .Select(x =>
                new SummaryStrategySignal
                {
                    Ticker = x,
                    Delta = ultimateSmootherDeltaData[x].RoundTo(2),
                    ColorFill = ultimateSmootherDeltaData[x] switch
                    {
                        > 0.0 => KnownColors.LightGreen,
                        < 0.0 => KnownColors.LightRed,
                        _ => KnownColors.White
                    }
                })
                .Where(x => x.Delta != 0.0)
                .OrderByDescending(x => x.Delta)];

            response.EtfWeekUltimateSmoother.Description = "ETF Следование тренду (Т)";
            response.EtfWeekUltimateSmoother.PositionTickers = etfFollowTrendPositionTickers;
            response.EtfWeekUltimateSmoother.Signals = [.. etfTickers
                .Select(x =>
                new SummaryStrategySignal
                {
                    Ticker = x,
                    Delta = ultimateSmootherDeltaData[x].RoundTo(2),
                    ColorFill = ultimateSmootherDeltaData[x] switch
                    {
                        > 0.0 => KnownColors.LightGreen,
                        < 0.0 => KnownColors.LightRed,
                        _ => KnownColors.White
                    }
                })
                .Where(x => x.Delta != 0.0)
                .OrderByDescending(x => x.Delta)];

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
