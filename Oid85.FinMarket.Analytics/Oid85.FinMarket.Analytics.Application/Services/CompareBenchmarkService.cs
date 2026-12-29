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
    public class CompareBenchmarkService(        
        IShareLifePositionRepository positionRepository,
        IParameterRepository parameterRepository,
        IDataService dataService) 
        : ICompareBenchmarkService
    {
        public async Task<CompareBenchmarkResponse> GetCompareBenchmarkAsync(CompareBenchmarkRequest request)
        {
            

            int period = 10;            

            var from = DateOnly.FromDateTime(DateTime.Today.AddDays(-30));
            var to = DateOnly.FromDateTime(DateTime.Today);
            var dates = DateUtils.GetDates(from, to);
            
            List<string> compareBenchmarkTickers = JsonSerializer.Deserialize<List<string>>(await parameterRepository.GetParameterValueAsync("CompareBenchmarkTickers") ?? string.Empty) ?? [];

            List<string> tickerList = [
                    KnownIndexTickers.MCFTR,
                    .. (await positionRepository.GetAsync()).Select(x => x.Ticker),
                    .. compareBenchmarkTickers
                ];

            var tickers = tickerList.Distinct().ToList();
            var candleData = await dataService.GetCandleDataAsync(tickers);
            
            var response = new CompareBenchmarkResponse();

            foreach (var date in dates)
            {                
                List<CompareBenchmarkItem> moreItems = [];
                List<CompareBenchmarkItem> lessItems = [];

                bool CandleDateFilter(Candle candle) => candle.Date >= date.AddDays(-1 * period) && candle.Date <= date;

                List<Candle> benchmarkCandles = [.. candleData[KnownIndexTickers.MCFTR].Where(CandleDateFilter)];
                double benchmarkYield = GetPercentYield(benchmarkCandles);

                var benchmarkItem = new CompareBenchmarkItem 
                { 
                    Date = date,
                    Ticker = KnownIndexTickers.MCFTR,
                    Yield = benchmarkYield.RoundTo(2),
                    Price = benchmarkCandles[^1].Close.RoundTo(4),
                    ColorFill = GetColor(benchmarkYield)
                };

                foreach (var ticker in tickers.Where(x => x != KnownIndexTickers.MCFTR))
                {
                    List<Candle> tickerCandles = [.. candleData[ticker].Where(CandleDateFilter)];

                    double tickerYield = GetPercentYield(tickerCandles);
                    double deltaYieldBenchmark = tickerYield - benchmarkYield;

                    var item = new CompareBenchmarkItem
                    {
                        Date = date,
                        Ticker = ticker,
                        DeltaYieldBenchmark = deltaYieldBenchmark.RoundTo(2),
                        Yield = tickerYield.RoundTo(2),
                        Price = tickerCandles[^1].Close.RoundTo(4),
                        ColorFill = GetColor(tickerYield)
                    };

                    if (deltaYieldBenchmark > 0.0) moreItems.Add(item);
                    if (deltaYieldBenchmark < 0.0) lessItems.Add(item);
                }

                response.Data.Add(
                    new CompareBenchmarkData
                    {
                        Date = date,
                        BenchmarkItem = benchmarkItem,
                        MoreItems = [.. moreItems.OrderByDescending(x => x.DeltaYieldBenchmark)],
                        LessItems = [.. lessItems.OrderByDescending(x => x.DeltaYieldBenchmark)]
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
