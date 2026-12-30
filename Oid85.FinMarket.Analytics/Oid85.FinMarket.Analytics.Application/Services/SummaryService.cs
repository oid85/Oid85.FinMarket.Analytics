using System.Text.Json;
using Oid85.FinMarket.Analytics.Application.Interfaces.Repositories;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services.Life;
using Oid85.FinMarket.Analytics.Common.KnownConstants;
using Oid85.FinMarket.Analytics.Common.Utils;
using Oid85.FinMarket.Analytics.Core.Models;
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
        IThreeEtfLifePortfolioService threeEtfLifePortfolioService,
        ILifePortfolioRepository lifePortfolioRepository) 
        : ISummaryService
    {
        public async Task<SummaryResponse> GetSummaryAsync(SummaryRequest request)
        {
            List<string> shareMomentumTickers = JsonSerializer.Deserialize<List<string>>(await parameterRepository.GetParameterValueAsync("ShareMomentumTickers") ?? string.Empty) ?? [];
            List<string> shareFollowTrendTickers = JsonSerializer.Deserialize<List<string>>(await parameterRepository.GetParameterValueAsync("ShareFollowTrendTickers") ?? string.Empty) ?? [];
            List<string> etfFollowTrendTickers = JsonSerializer.Deserialize<List<string>>(await parameterRepository.GetParameterValueAsync("EtfFollowTrendTickers") ?? string.Empty) ?? [];
            List<string> futureFollowTrendTickers = JsonSerializer.Deserialize<List<string>>(await parameterRepository.GetParameterValueAsync("FutureFollowTrendTickers") ?? string.Empty) ?? [];

            List<string> allTickers = 
                [
                    .. shareMomentumTickers, 
                    .. shareFollowTrendTickers,
                    .. etfFollowTrendTickers,
                    .. futureFollowTrendTickers
                ];

            List<string> tickers = [.. allTickers.Distinct()];

            const int momentumPeriod = 30;
            const int ultimateSmootherPeriod = 8;

            var instrumentData = await dataService.GetInstrumentDataAsync();

            var momentumData = await dataService.GetMomentumDataAsync(tickers, momentumPeriod);
            var ultimateSmootherDeltaData = await dataService.GetWeekUltimateSmootherDeltaDataAsync(tickers, ultimateSmootherPeriod);

            var bondLifePortfolio = await bondLifePortfolioService.GetPositionListAsync(new());
            var shareMomentumPortfolio = await shareMomentumLifePortfolioService.GetPositionListAsync(new());
            var shareFollowTrendPortfolio = await shareFollowTrendLifePortfolioService.GetPositionListAsync(new());
            var etfFollowTrendPortfolio = await etfFollowTrendLifePortfolioService.GetPositionListAsync(new());
            var sharePortfolio = await shareLifePortfolioService.GetPositionListAsync(new());
            var sevenEtfPortfolio = await sevenEtfLifePortfolioService.GetPositionListAsync(new());
            var threeEtfPortfolio = await threeEtfLifePortfolioService.GetPositionListAsync(new());

            var lifePortfolios = await lifePortfolioRepository.GetAsync();

            string bondLifePortfolioDescription = lifePortfolios.Find(x => x.Name == KnownLifePortfolioNames.Bond)?.Description ?? string.Empty;
            string shareMomentumPortfolioDescription = lifePortfolios.Find(x => x.Name == KnownLifePortfolioNames.Momentum)?.Description ?? string.Empty;
            string shareFollowTrendPortfolioDescription = lifePortfolios.Find(x => x.Name == KnownLifePortfolioNames.ShareWeekUltimateSmoother)?.Description ?? string.Empty;
            string etfFollowTrendPortfolioDescription = lifePortfolios.Find(x => x.Name == KnownLifePortfolioNames.EtfWeekUltimateSmoother)?.Description ?? string.Empty;
            string sharePortfolioDescription = lifePortfolios.Find(x => x.Name == KnownLifePortfolioNames.Share)?.Description ?? string.Empty;
            string sevenEtfPortfolioDescription = lifePortfolios.Find(x => x.Name == KnownLifePortfolioNames.SevenEtf)?.Description ?? string.Empty;
            string threeEtfPortfolioDescription = lifePortfolios.Find(x => x.Name == KnownLifePortfolioNames.ThreeEtf)?.Description ?? string.Empty;

            int countMomentumTopTickers = 10;
            string shareMomentumPortfolioDescriptionWithUnitInfo = $"{shareMomentumPortfolioDescription}. Ребалансировка 1 и 16 числа. Размер юнита: {shareMomentumPortfolio.TotalSum / countMomentumTopTickers:N2} руб.";
            string shareFollowTrendPortfolioDescriptionWithUnitInfo = $"{shareFollowTrendPortfolioDescription}. Вход в позиции по понедельникам. Размер юнита: {shareFollowTrendPortfolio.TotalSum / shareFollowTrendTickers.Count:N2} руб.";
            string etfFollowTrendPortfolioDescriptionWithUnitInfo = $"{etfFollowTrendPortfolioDescription}. Вход в позиции по понедельникам. Размер юнита: {etfFollowTrendPortfolio.TotalSum / etfFollowTrendTickers.Count:N2} руб.";

            return 
                new SummaryResponse
                {
                    SummaryMoneyPortfolios =
                        [
                            CreateSummaryMoneyPortfolio(bondLifePortfolioDescription, bondLifePortfolio.TotalSum, bondLifePortfolio.Money, moneyLimit: 1_000.0),
                            CreateSummaryMoneyPortfolio(sharePortfolioDescription, sharePortfolio.TotalSum, sharePortfolio.Money, moneyLimit: 1_000.0),
                            CreateSummaryMoneyPortfolio(shareMomentumPortfolioDescription, shareMomentumPortfolio.TotalSum, shareMomentumPortfolio.Money, moneyLimit: 1_000.0),
                            CreateSummaryMoneyPortfolio(shareFollowTrendPortfolioDescription, shareFollowTrendPortfolio.TotalSum, shareFollowTrendPortfolio.Money, moneyLimit: 1_000.0),
                            CreateSummaryMoneyPortfolio(etfFollowTrendPortfolioDescription, etfFollowTrendPortfolio.TotalSum, etfFollowTrendPortfolio.Money, moneyLimit: 1_000.0),
                            CreateSummaryMoneyPortfolio(sevenEtfPortfolioDescription, sevenEtfPortfolio.TotalSum, sevenEtfPortfolio.Money, moneyLimit: 100.0),
                            CreateSummaryMoneyPortfolio(threeEtfPortfolioDescription, threeEtfPortfolio.TotalSum, threeEtfPortfolio.Money, moneyLimit: 1_000.0)
                        ],
                    Momentum = CreateSummaryStrategyPortfolio(shareMomentumPortfolioDescriptionWithUnitInfo, shareMomentumPortfolio, shareMomentumTickers, momentumData, instrumentData),
                    ShareWeekUltimateSmoother = CreateSummaryStrategyPortfolio(shareFollowTrendPortfolioDescriptionWithUnitInfo, shareFollowTrendPortfolio, shareFollowTrendTickers, ultimateSmootherDeltaData, instrumentData),
                    EtfWeekUltimateSmoother = CreateSummaryStrategyPortfolio(etfFollowTrendPortfolioDescriptionWithUnitInfo, etfFollowTrendPortfolio, etfFollowTrendTickers, ultimateSmootherDeltaData, instrumentData),
                    FutureWeekUltimateSmoother = CreateSummaryStrategyPortfolio("Фьючерсы Следование тренду", null, futureFollowTrendTickers, ultimateSmootherDeltaData, instrumentData),
                    Share = CreateSummaryBalancePortfolio(sharePortfolioDescription, sharePortfolio, instrumentData),
                    SevenEtf = CreateSummaryBalancePortfolio(sevenEtfPortfolioDescription, sevenEtfPortfolio, instrumentData),
                    ThreeEtf = CreateSummaryBalancePortfolio(threeEtfPortfolioDescription, threeEtfPortfolio, instrumentData)
                };
        }

        private static SummaryMoneyPortfolio CreateSummaryMoneyPortfolio(string description, double totalSum, double money, double moneyLimit)
        {
            return new()
            {
                Description = description,
                TotalSum = totalSum,
                Money = money,
                ColorFill = GetColorFill(money, moneyLimit)
            };

            static string GetColorFill(double money, double moneyLimit)
            {
                if (money >= moneyLimit) return KnownColors.Green;
                if (money >= 0.0) return KnownColors.LightGreen;
                return KnownColors.LightRed;
            }
        }

        private static SummaryStrategyPortfolio CreateSummaryStrategyPortfolio(
            string description,
            LifePortfolioResponse? lifePortfolioResponse,
            List<string> tickers,
            Dictionary<string, double> data,
            Dictionary<string, Instrument> instrumentData)
        {
            List<SummaryStrategySignal> signals = [.. tickers
                    .Select(x =>
                    new SummaryStrategySignal
                    {
                        Ticker = x,
                        Name = GetInstrumentName(instrumentData, x),
                        Delta = data[x].RoundTo(2),
                        ColorFill = data[x] switch
                        {
                            > 0.0 => KnownColors.LightGreen,
                            < 0.0 => KnownColors.LightRed,
                            _ => KnownColors.White
                        }
                    })
                    .Where(x => x.Delta != 0.0)
                    .OrderByDescending(x => x.Delta)];

            List<string> positionTickers = lifePortfolioResponse is null ? [] : [.. lifePortfolioResponse.PortfolioPositions.Select(x => x.Ticker)];

            List<SummaryPositionTicker> summaryPositionTickers = [];

            foreach (var signal in signals)
                if (positionTickers.Contains(signal.Ticker))
                    summaryPositionTickers.Add(
                        new SummaryPositionTicker
                        {
                            Ticker = signal.Ticker,
                            Name = GetInstrumentName(instrumentData, signal.Ticker),
                            ColorFill = signal.ColorFill
                        });

            return new()
            {
                Description = description,
                PositionTickers = summaryPositionTickers,
                Signals = signals
            };
        }

        private static SummaryBalancePortfolio CreateSummaryBalancePortfolio(
            string description,
            LifePortfolioResponse lifePortfolioResponse,
            Dictionary<string, Instrument> instrumentData) =>
            new()
            {
                Description = description,
                PositionTickers = [
                    .. lifePortfolioResponse.PortfolioPositions.Select(x => 
                        new SummaryPositionTicker 
                        { 
                            Ticker = x.Ticker, 
                            Name = GetInstrumentName(instrumentData, x.Ticker), 
                            ColorFill = x.ColorFill 
                        })]
            };

        private static string GetInstrumentName(Dictionary<string, Instrument> instrumentData, string ticker)
        {
            instrumentData.TryGetValue(ticker, out var instrument);
            return instrument?.Name ?? string.Empty;
        }
    }
}
