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
            List<string> shareTickers = ["NMTP", "MRKP", "HEAD", "SIBN", "TRNFP", "MRKV", "MSRS", "MTSS", "SFIN", "IRAO", "SBER", "AQUA", "TATNP", "LKOH", "LSNGP", "MOEX"];
            List<string> etfTickers = ["TDIV", "TITR", "TMOS", "TRND", "TBRU", "TOFZ", "TGLD", "TLCB", "TCNY"];
            List<string> tickers = [.. shareTickers, .. etfTickers];

            int momentumPeriod = 30;
            int ultimateSmootherPeriod = 8;

            var momentumData = await dataService.GetMomentumDataAsync(tickers, momentumPeriod);
            var ultimateSmootherDeltaData = await dataService.GetWeekUltimateSmootherDeltaDataAsync(tickers, ultimateSmootherPeriod);

            var bondLifePortfolio = await bondLifePortfolioService.GetPositionListAsync(new());
            var shareMomentumPortfolio = await shareMomentumLifePortfolioService.GetPositionListAsync(new());
            var shareFollowTrendPortfolio = await shareFollowTrendLifePortfolioService.GetPositionListAsync(new());
            var etfFollowTrendPortfolio = await etfFollowTrendLifePortfolioService.GetPositionListAsync(new());
            var sharePortfolio = await shareLifePortfolioService.GetPositionListAsync(new());
            var sevenEtfPortfolio = await sevenEtfLifePortfolioService.GetPositionListAsync(new());
            var threeEtfPortfolio = await threeEtfLifePortfolioService.GetPositionListAsync(new());           

            var response = new SummaryResponse
            {
                SummaryMoneyPortfolios =
                    [
                        new SummaryMoneyPortfolio 
                        { 
                            Description = "Облигации Колесо (Т)", 
                            Money = bondLifePortfolio.Money, 
                            ColorFill = bondLifePortfolio.Money switch
                            {
                                > 1000.0 => KnownColors.Green,
                                > 0.0 => KnownColors.LightGreen,
                                _ => KnownColors.LightRed
                            }
                        },

                        new SummaryMoneyPortfolio 
                        { 
                            Description = "Акции Моментум (Ф)", 
                            Money = shareMomentumPortfolio.Money,
                            ColorFill = shareMomentumPortfolio.Money switch
                            {
                                > 1000.0 => KnownColors.Green,
                                > 0.0 => KnownColors.LightGreen,
                                _ => KnownColors.LightRed
                            }
                        },

                        new SummaryMoneyPortfolio 
                        { 
                            Description = "Акции Следование тренду (Ф)",
                            Money = shareFollowTrendPortfolio.Money,
                            ColorFill = shareFollowTrendPortfolio.Money switch
                            {
                                > 1000.0 => KnownColors.Green,
                                > 0.0 => KnownColors.LightGreen,
                                _ => KnownColors.LightRed
                            }
                        },

                        new SummaryMoneyPortfolio 
                        { 
                            Description = "ETF Следование тренду (Т)", 
                            Money = etfFollowTrendPortfolio.Money,
                            ColorFill = etfFollowTrendPortfolio.Money switch
                            {
                                > 1000.0 => KnownColors.Green,
                                > 0.0 => KnownColors.LightGreen,
                                _ => KnownColors.LightRed
                            }
                        },

                        new SummaryMoneyPortfolio 
                        { 
                            Description = "ETF Баланс (Т)", 
                            Money = sevenEtfPortfolio.Money,
                            ColorFill = sevenEtfPortfolio.Money switch
                            {
                                > 1000.0 => KnownColors.Green,
                                > 0.0 => KnownColors.LightGreen,
                                _ => KnownColors.LightRed
                            }
                        },

                        new SummaryMoneyPortfolio 
                        { 
                            Description = "ETF Баланс (Ф)", 
                            Money = threeEtfPortfolio.Money,
                            ColorFill = threeEtfPortfolio.Money switch
                            {
                                > 1000.0 => KnownColors.Green,
                                > 0.0 => KnownColors.LightGreen,
                                _ => KnownColors.LightRed
                            }
                        }
                    ]
            };

            response.Momentum.Description = "Акции Моментум (Ф)";
            response.Momentum.PositionTickers = [.. shareMomentumPortfolio.PortfolioPositions.Select(x => new SummaryPositionTicker { Ticker = x.Ticker, ColorFill = x.ColorFill })];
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
            response.ShareWeekUltimateSmoother.PositionTickers = [.. shareFollowTrendPortfolio.PortfolioPositions.Select(x => new SummaryPositionTicker { Ticker = x.Ticker, ColorFill = x.ColorFill })];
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
            response.EtfWeekUltimateSmoother.PositionTickers = [.. etfFollowTrendPortfolio.PortfolioPositions.Select(x => new SummaryPositionTicker { Ticker = x.Ticker, ColorFill = x.ColorFill })];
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
            response.Share.PositionTickers = [.. sharePortfolio.PortfolioPositions.Select(x => new SummaryPositionTicker { Ticker = x.Ticker, ColorFill = x.ColorFill })];

            response.SevenEtf.Description = "ETF Баланс (Т)";            
            response.SevenEtf.PositionTickers = [.. sevenEtfPortfolio.PortfolioPositions.Select(x => new SummaryPositionTicker { Ticker = x.Ticker, ColorFill = x.ColorFill })];

            response.ThreeEtf.Description = "ETF Баланс (Ф)";            
            response.ThreeEtf.PositionTickers = [.. threeEtfPortfolio.PortfolioPositions.Select(x => new SummaryPositionTicker { Ticker = x.Ticker, ColorFill = x.ColorFill })];

            return response;
        }
    }
}
