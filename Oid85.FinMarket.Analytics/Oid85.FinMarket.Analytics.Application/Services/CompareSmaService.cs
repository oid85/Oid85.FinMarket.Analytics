using System.Text.Json;
using Oid85.FinMarket.Analytics.Application.Interfaces.Repositories;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Common.KnownConstants;
using Oid85.FinMarket.Analytics.Common.Utils;
using Oid85.FinMarket.Analytics.Core.Models;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Services
{
    public class CompareSmaService(        
        IShareLifePositionRepository positionRepository,
        IParameterRepository parameterRepository,
        IDataServiceV2 dataService) 
        : ICompareSmaService
    {
        public async Task<CompareSmaResponse> GetCompareSmaAsync(CompareSmaRequest request)
        {
            int period = 10;
            int periodSma = 200;

            var from = DateOnly.FromDateTime(DateTime.Today.AddDays(-30));
            var to = DateOnly.FromDateTime(DateTime.Today);
            var dates = DateUtils.GetDates(from, to);
            
            List<string> compareTickers = JsonSerializer.Deserialize<List<string>>(await parameterRepository.GetParameterValueAsync("CompareTickers") ?? string.Empty) ?? [];

            List<string> tickerList = [                    
                    .. (await positionRepository.GetAsync()).Select(x => x.Ticker),
                    .. compareTickers
                ];

            var tickers = tickerList.Distinct().ToList();
            var candleData = await dataService.GetCandleDataAsync(tickers);
            var smaData = await dataService.GetSmaDataAsync(tickers, periodSma);

            var response = new CompareSmaResponse();

            foreach (var date in dates)
            {                
                List<CompareSmaItem> moreItems = [];
                List<CompareSmaItem> lessItems = [];

                bool CandleDateFilter(Candle candle) => candle.Date >= date.AddDays(-1 * period) && candle.Date <= date;

                foreach (var ticker in tickers)
                {
                    List<Candle> tickerCandles = [.. candleData[ticker].Where(CandleDateFilter)];

                    double tickerYield = GetPercentYield(tickerCandles);

                    double price = candleData[ticker].FindLast(x => x.Date <= date)?.Close ?? 0.0;
                    double sma = smaData[ticker].FindLast(x => x.Date <= date)?.Value ?? 0.0;

                    double deltaPercentSma = (price - sma) / price * 100.0;

                    var item = new CompareSmaItem
                    {
                        Date = date,
                        Ticker = ticker,
                        Yield = tickerYield.RoundTo(2),
                        Price = price.RoundTo(4),
                        ColorFill = GetColor(tickerYield),
                        DeltaPercentSma = deltaPercentSma.RoundTo(2)
                    };

                    if (deltaPercentSma > 0.0) moreItems.Add(item);
                    if (deltaPercentSma < 0.0) lessItems.Add(item);
                }

                response.Data.Add(
                    new CompareSmaData
                    {
                        Date = date,
                        MoreItems = [.. moreItems.OrderByDescending(x => x.DeltaPercentSma)],
                        LessItems = [.. lessItems.OrderByDescending(x => x.DeltaPercentSma)]
                    });
            }
            
            return response;            
        }

        private static string GetColor(double yield) =>
            yield switch
            {
                > 0.0 => KnownColors.LightGreen,
                < -1.0 => KnownColors.LightRed,
                <= 0.0 => KnownColors.LightYellow,                
                _ => KnownColors.White
            };

        private static double GetPercentYield(List<Candle> candles) => 
            candles.Count < 2 ? 0.0 : (candles[^1].Close - candles[0].Close) / candles[0].Close * 100.0;
    }
}
