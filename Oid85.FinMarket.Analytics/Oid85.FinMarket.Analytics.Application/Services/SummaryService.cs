using System.Text.Json;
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
        IParameterRepository parameterRepository,
        IBondLifePortfolioService bondLifePortfolioService,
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
            const string bondLifePortfolioDescription = "Облигации Колесо (Т)";
            const string shareMomentumPortfolioDescription = "Акции Моментум (Ф)";
            const string shareFollowTrendPortfolioDescription = "Акции Следование тренду (Ф)";
            const string etfFollowTrendPortfolioDescription = "ETF Следование тренду (Т)";
            const string sharePortfolioDescription = "Акции Баланс (А)";
            const string sevenEtfPortfolioDescription = "ETF Баланс (Т)";
            const string threeEtfPortfolioDescription = "ETF Баланс (Ф)";

            List<string> shareTickers = JsonSerializer.Deserialize<List<string>>(await parameterRepository.GetParameterValueAsync("ShareTickers") ?? string.Empty) ?? [];
            List<string> etfTickers = JsonSerializer.Deserialize<List<string>>(await parameterRepository.GetParameterValueAsync("EtfTickers") ?? string.Empty) ?? [];

            List<string> tickers = [.. shareTickers, .. etfTickers];

            const int momentumPeriod = 30;
            const int ultimateSmootherPeriod = 8;

            var momentumData = await dataService.GetMomentumDataAsync(tickers, momentumPeriod);
            var ultimateSmootherDeltaData = await dataService.GetWeekUltimateSmootherDeltaDataAsync(tickers, ultimateSmootherPeriod);

            var bondLifePortfolio = await bondLifePortfolioService.GetPositionListAsync(new());
            var shareMomentumPortfolio = await shareMomentumLifePortfolioService.GetPositionListAsync(new());
            var shareFollowTrendPortfolio = await shareFollowTrendLifePortfolioService.GetPositionListAsync(new());
            var etfFollowTrendPortfolio = await etfFollowTrendLifePortfolioService.GetPositionListAsync(new());
            var sharePortfolio = await shareLifePortfolioService.GetPositionListAsync(new());
            var sevenEtfPortfolio = await sevenEtfLifePortfolioService.GetPositionListAsync(new());
            var threeEtfPortfolio = await threeEtfLifePortfolioService.GetPositionListAsync(new());

            return 
                new SummaryResponse
                {
                    SummaryMoneyPortfolios =
                        [
                            CreateSummaryMoneyPortfolio(bondLifePortfolioDescription, bondLifePortfolio.TotalSum, bondLifePortfolio.Money),
                            CreateSummaryMoneyPortfolio(sharePortfolioDescription, sharePortfolio.TotalSum, sharePortfolio.Money),
                            CreateSummaryMoneyPortfolio(shareMomentumPortfolioDescription, shareMomentumPortfolio.TotalSum, shareMomentumPortfolio.Money),
                            CreateSummaryMoneyPortfolio(shareFollowTrendPortfolioDescription, shareFollowTrendPortfolio.TotalSum, shareFollowTrendPortfolio.Money),
                            CreateSummaryMoneyPortfolio(etfFollowTrendPortfolioDescription, etfFollowTrendPortfolio.TotalSum, etfFollowTrendPortfolio.Money),
                            CreateSummaryMoneyPortfolio(sevenEtfPortfolioDescription, sevenEtfPortfolio.TotalSum, sevenEtfPortfolio.Money),
                            CreateSummaryMoneyPortfolio(threeEtfPortfolioDescription, threeEtfPortfolio.TotalSum, threeEtfPortfolio.Money)
                        ],
                    Momentum = CreateSummaryStrategyPortfolio(shareMomentumPortfolioDescription, shareMomentumPortfolio, shareTickers, momentumData),
                    ShareWeekUltimateSmoother = CreateSummaryStrategyPortfolio(shareFollowTrendPortfolioDescription, shareFollowTrendPortfolio, shareTickers, ultimateSmootherDeltaData),
                    EtfWeekUltimateSmoother = CreateSummaryStrategyPortfolio(etfFollowTrendPortfolioDescription, etfFollowTrendPortfolio, etfTickers, ultimateSmootherDeltaData),
                    Share = CreateSummaryBalancePortfolio(sharePortfolioDescription, sharePortfolio),
                    SevenEtf = CreateSummaryBalancePortfolio(sevenEtfPortfolioDescription, sevenEtfPortfolio),
                    ThreeEtf = CreateSummaryBalancePortfolio(threeEtfPortfolioDescription, threeEtfPortfolio)
                };
        }

        private static SummaryMoneyPortfolio CreateSummaryMoneyPortfolio(string description, double totalSum, double money) =>
            new()
            {
                Description = description,
                TotalSum = totalSum,
                Money = money,
                ColorFill = money switch
                {
                    > 1000.0 => KnownColors.Green,
                    >= 0.0 => KnownColors.LightGreen,
                    _ => KnownColors.LightRed
                }
            };

        private static SummaryStrategyPortfolio CreateSummaryStrategyPortfolio(
            string description, 
            LifePortfolioResponse lifePortfolioResponse, 
            List<string> tickers, Dictionary<string, double> data) => 
            new()
            {
                Description = description,
                PositionTickers = [
                    .. lifePortfolioResponse.PortfolioPositions.Where(x => x.Ticker != "TMON" && x.Ticker != "FMMM").Select(x => new SummaryPositionTicker { Ticker = x.Ticker, ColorFill = x.ColorFill }),
                    .. lifePortfolioResponse.PortfolioPositions.Where(x => x.Ticker == "TMON" || x.Ticker == "FMMM").Select(x => new SummaryPositionTicker { Ticker = x.Ticker, ColorFill = x.ColorFill })
                    ],
                Signals = [.. tickers
                    .Select(x =>
                    new SummaryStrategySignal
                    {
                        Ticker = x,
                        Delta = data[x].RoundTo(2),
                        ColorFill = data[x] switch
                        {
                            > 0.0 => KnownColors.LightGreen,
                            < 0.0 => KnownColors.LightRed,
                            _ => KnownColors.White
                        }
                    })
                    .Where(x => x.Delta != 0.0)
                    .OrderByDescending(x => x.Delta)]
            };

        private static SummaryBalancePortfolio CreateSummaryBalancePortfolio(
            string description,
            LifePortfolioResponse lifePortfolioResponse) =>
            new()
            {
                Description = description,
                PositionTickers = [
                    .. lifePortfolioResponse.PortfolioPositions.Select(x => new SummaryPositionTicker { Ticker = x.Ticker, ColorFill = x.ColorFill })
                    ]
            };
    }
}
