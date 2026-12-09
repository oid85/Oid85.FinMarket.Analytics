using Oid85.FinMarket.Analytics.Application.Helpers;
using Oid85.FinMarket.Analytics.Application.Interfaces.Repositories;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Common.KnownConstants;
using Oid85.FinMarket.Analytics.Common.Utils;
using Oid85.FinMarket.Analytics.Core.Enums;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Services
{
    public class DiagramService(
        IDataService dataService,
        IInstrumentRepository instrumentRepository,
        IShareLifePositionRepository positionRepository)
        : IDiagramService
    {
        public async Task<GetTrendAggregateDiagramResponse> GetTrendAggregateDiagramAsync(GetTrendAggregateDiagramRequest request)
        {
            var tickers = (await positionRepository.GetAsync()).Select(x => x.Ticker).ToList();

            var instruments = ((await instrumentRepository.GetInstrumentsAsync()) ?? [])
                .Where(x => tickers.Contains(x.Ticker))
                .ToList();

            var ultimateSmootherData = await dataService.GetUltimateSmootherDataAsync(tickers);

            var from = DateOnly.FromDateTime(DateTime.Today.AddMonths(-6));
            var to = DateOnly.FromDateTime(DateTime.Today);
            var dates = DateUtils.GetDates(from, to);

            var response = new GetTrendAggregateDiagramResponse();
            
            var trendAggregateSeries = new TrendAggregateSeries()
            {
                Name = $"Акции с трендом вверх",
                Color = KnownColors.Black,
                ColorFill = KnownColors.Green,
                Data = []
            };

            foreach (var date in dates)
            {
                int countTrendUp = 0;

                foreach (var ticker in tickers)
                {
                    var trendState = GetTrendStateByDate(date, ticker);

                    if (trendState == TrendState.UpTrend)
                        countTrendUp++;
                }

                trendAggregateSeries.Data.Add(
                    new ()
                    {
                        Date = date,
                        Value = (Convert.ToDouble(countTrendUp) / Convert.ToDouble(tickers.Count) * 100.0).RoundTo(2)
                    });
            }

            response.Series = [ trendAggregateSeries ];

            return response;

            TrendState GetTrendStateByDate(DateOnly date, string ticker)
            {
                if (!ultimateSmootherData.TryGetValue(ticker, out var ultimateSmoother)) return TrendState.NoTrend;
                var ultimateSmootherFiltered = ultimateSmoother.Where(x => x.Date <= date).OrderBy(x => x.Date).TakeLast(5).ToList();
                if (ultimateSmootherFiltered.Count < 5)  return TrendState.NoTrend;
                var trendState = TrendStateHelper.GetTrendState(ultimateSmootherFiltered);
                return trendState.TrendState;
            }
        }
    }
}
