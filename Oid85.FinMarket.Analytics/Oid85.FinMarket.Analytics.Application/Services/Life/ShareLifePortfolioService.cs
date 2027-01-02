using Oid85.FinMarket.Analytics.Application.Helpers;
using Oid85.FinMarket.Analytics.Application.Interfaces.ApiClients;
using Oid85.FinMarket.Analytics.Application.Interfaces.Repositories;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services.Life;
using Oid85.FinMarket.Analytics.Common.KnownConstants;
using Oid85.FinMarket.Analytics.Common.Utils;
using Oid85.FinMarket.Analytics.Core.Models;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Services.Life
{
    public class ShareLifePortfolioService(
        IStorageApiClient storageApiClient,
        IFundamentalScoreService fundamentalScoreService,
        IInstrumentService instrumentService,
        IDataService dataService,
        IShareLifePositionRepository positionRepository,
        IParameterRepository parameterRepository,
        IMoneyRepository moneyRepository) 
        : IShareLifePortfolioService
    {
        public async Task<LifePortfolioResponse> GetPositionListAsync(LifePortfolioRequest request)
        {
            var rebalanceDeltaPercent = double.Parse(await parameterRepository.GetParameterValueAsync("RebalanceDeltaPercent") ?? "10");
            var equityPeriod = int.Parse(await parameterRepository.GetParameterValueAsync("LifePortfolioEquityPeriodInDays") ?? "30");

            var keyRates = (await storageApiClient.GetKeyRateListAsync(new())).Result.KeyRates.OrderBy(x => x.Date).ToList();
            double currentKeyRate = keyRates.Last().Value ?? 0.0;

            var lifePositionData = (await positionRepository.GetAsync())
                .ToDictionary(k => k.Ticker, v => v);
            
            var tickers = lifePositionData.Keys.ToList();

            var candleData = await dataService.GetCandleDataAsync(tickers);

            var priceData = candleData.ToDictionary(k => k.Key, v => v.Value.LastOrDefault()?.Close ?? 0.0);

            Dictionary<string, FundamentalScore?> fundamentalData = [];

            foreach (var ticker in tickers)
                fundamentalData.Add(ticker, await fundamentalScoreService.GetFundamentalScoreAsync(ticker));

            var instrumentData = (await instrumentService.GetInstrumentListAsync())
                .Where(x => x.Type == KnownInstrumentTypes.Share)
                .Where(x => lifePositionData.ContainsKey(x.Ticker))
                .ToDictionary(k => k.Ticker, v => v);

            var weightData = lifePositionData.ToDictionary(k => k.Key, v => GetWeight(v.Key));

            double totalSum = GetTotalSum();

            var positions = lifePositionData.Values
                .Select(x =>
                {
                    instrumentData.TryGetValue(x.Ticker, out var instrument);
                    lifePositionData.TryGetValue(x.Ticker, out var lifePosition);
                    fundamentalData.TryGetValue(x.Ticker, out var fundamental);
                    priceData.TryGetValue(x.Ticker, out var price);

                    string name = instrument?.Name ?? string.Empty;
                    string sector = instrument?.Sector ?? string.Empty;
                    var weight = GetWeight(x.Ticker);
                    var yield = fundamental?.DividendYield?.Value ?? 0.0;
                    var lifeSize = lifePosition?.Size ?? 0;                    
                    var cost = GetCost(x.Ticker);
                    var size = GetSize(x.Ticker);
                    var percent = (cost / totalSum * 100.0).RoundTo(2);
                    var (delta, deltaText) = GetDelta(size, lifeSize);
                    var (deltaPercent, deltaPercentText) = GetDeltaPercent(size, lifeSize);
                    var monthDeltaPercent = GetMonthDeltaPercent(x.Ticker).RoundTo(2);
                    string recommendation = GetRecommendation(deltaPercent);
                    string colorFill = GetColor(deltaPercent);

                    return new LifePositionItem
                    {
                        Ticker = x.Ticker,
                        Name = name,
                        Sector = sector,
                        Weight = weight,
                        Yield = yield,
                        Cost = cost,
                        Percent = percent,
                        Size = size,
                        LifeSize = lifeSize,
                        Price = price,
                        Delta = delta,
                        DeltaPercent = deltaPercent,
                        DeltaText = deltaText,
                        DeltaPercentText = deltaPercentText,
                        Recommendation = recommendation,
                        MonthDeltaPercent = monthDeltaPercent,
                        ColorFill = colorFill
                    };
                })
                .ToList();

            return new LifePortfolioResponse
            {
                TotalSum = totalSum,
                PortfolioPositions = GetOrderedPositions(positions, request.OrderField),
                MoneyStatistics = await GetMoneyStatisticsAsync(equityPeriod)
            };

            double GetMonthDeltaPercent(string ticker)
            {
                candleData.TryGetValue(ticker, out var candles);

                if (candles is null) return 0.0;
                if (candles is []) return 0.0;

                var firstCandle = candles.FindLast(x => x.Date <= DateOnly.FromDateTime(DateTime.Today.AddMonths(-1)));
                var lastCandle = candles.FindLast(x => x.Date <= DateOnly.FromDateTime(DateTime.Today));                

                if (firstCandle is null) return 0.0;
                if (lastCandle is null) return 0.0;

                return (lastCandle.Close - firstCandle.Close) / firstCandle.Close * 100.0;
            }

            double GetWeight(string ticker) =>
                GetMarketCapCoefficient(ticker) + GetFundamentalScoreCoefficient(ticker) + GetDividendCoefficient(ticker);

            double GetMarketCapCoefficient(string ticker)
            {
                fundamentalData.TryGetValue(ticker, out var fundamental);

                return fundamental?.MarketCap?.Score switch
                {
                    0.5 => 1.0,
                    0.75 => 2.0,
                    1.0 => 3.0,
                    _ => 1.0
                };
            }

            double GetFundamentalScoreCoefficient(string ticker)
            {
                fundamentalData.TryGetValue(ticker, out var fundamental);
                return fundamental?.Score.Value ?? 1.0;
            }

            double GetDividendCoefficient(string ticker)
            {
                fundamentalData.TryGetValue(ticker, out var fundamental);

                double dividendCoefficient = 1.0;
                const double hiLimitCoefficient = 5.0;
                const double loLimitCoefficient = 3.0;
                double hiLimitYield = currentKeyRate;
                double loLimitYield = hiLimitYield / 3.0 * 2.0;

                var yield = fundamental?.DividendYield?.Value ?? 0.0;

                if (yield >= hiLimitYield) dividendCoefficient = hiLimitCoefficient;
                else if (yield <= loLimitYield) dividendCoefficient = 1.0;
                else dividendCoefficient = (yield - loLimitYield) * (hiLimitCoefficient - loLimitCoefficient) / (hiLimitYield - loLimitYield) + loLimitCoefficient;

                return dividendCoefficient;
            }

            int GetSize(string ticker)
            {
                instrumentData.TryGetValue(ticker, out var instrument);
                priceData.TryGetValue(ticker, out var price);

                double tickerCost = GetCost(ticker);                
                int lot = instrument?.Lot ?? 1;

                return price == 0.0 ? 0 : Convert.ToInt32(Math.Truncate(tickerCost / price / lot) * lot);
            }

            double GetCost(string ticker)
            {
                lifePositionData.TryGetValue(ticker, out var lifePosition);
                weightData.TryGetValue(ticker, out var weight);

                double totalSum = GetTotalSum();
                double weightSum = weightData.Values.Sum();
                double share = weight / weightSum;

                return (totalSum * share).RoundTo(2);
            }

            double GetTotalSum() =>
                lifePositionData.Values.Sum(x =>
                {
                    instrumentData.TryGetValue(x.Ticker, out var instrument);
                    priceData.TryGetValue(x.Ticker, out var price);

                    return (x.Size ?? 0) * price;
                });

            string GetRecommendation(double deltaPercent)
            {
                if (deltaPercent > rebalanceDeltaPercent) return $"докупить";
                if (deltaPercent < -1 * rebalanceDeltaPercent) return $"сократить";
                return string.Empty;
            }

            string GetColor(double deltaPercent)
            {
                if (deltaPercent > rebalanceDeltaPercent) return KnownColors.LightYellow;
                if (deltaPercent < -1 * rebalanceDeltaPercent) return KnownColors.LightYellow;
                return KnownColors.LightGreen;
            }
        }

        private static (int delta, string deltaText) GetDelta(int size, int lifeSize)
        {
            int delta = size - lifeSize;

            string deltaText = delta switch
            {
                > 0 => $"купить {Math.Abs(delta)} шт.",
                < 0 => $"продать {Math.Abs(delta)} шт.",
                _ => string.Empty
            };

            return (delta, deltaText);
        }

        private static (double deltaPercent, string deltaPercentText) GetDeltaPercent(int size, int lifeSize)
        {
            int delta = size - lifeSize;

            double deltaPercent = (Convert.ToDouble(delta) / Convert.ToDouble(lifeSize) * 100.0).RoundTo(2);

            string deltaPercentText = deltaPercent switch
            {
                > 0.0 => $"(-) меньше расч. на {Math.Abs(deltaPercent)} %",
                < 0.0 => $"(+) больше расч. на {Math.Abs(deltaPercent)} %",
                _ => string.Empty
            };

            return (deltaPercent, deltaPercentText);
        }

        private static List<LifePositionItem> GetOrderedPositions(
            List<LifePositionItem> positions, string? orderField)
        {
            List<LifePositionItem> orderedPositions = orderField switch
            {
                "Percent" => [.. positions.OrderByDescending(x => x.Percent)],
                "Yield" => [.. positions.OrderByDescending(x => x.Yield)],
                "DeltaPercent" => [.. positions.OrderByDescending(x => x.DeltaPercent)],
                _ => [.. positions.OrderByDescending(x => x.DeltaPercent)]
            };

            for (int i = 0; i < orderedPositions.Count; i++)
                orderedPositions[i].Number = i + 1;

            return orderedPositions;
        }

        private async Task<MoneyStatistics> GetMoneyStatisticsAsync(int equityPeriod) =>
            MoneyStatisticsHelper.GetMoneyStatisticsAsync("Капитал", await moneyRepository.GetAsync(KnownLifePortfolioNames.Share), equityPeriod);

        public async Task<LifePortfolioImportResponse> ImportPositionListAsync(LifePortfolioImportRequest request)
        {
            var path = await parameterRepository.GetParameterValueAsync("SnowballHoldingsFilePath");

            var models =
                (await File.ReadAllLinesAsync(path!))
                .Skip(1)
                .Select(x => x.Split(','))
                .Select(x => new LifePosition
                {
                    Ticker = x[0].Replace("\"", ""),
                    Name = x[1].Replace("\"", ""),
                    Size = int.Parse(x[3].Replace("\"", ""))
                })
                .ToList();

            await positionRepository.DeleteAsync();
            await positionRepository.AddAsync(models);

            return new();
        }

        public async Task<LifePortfolioUpdateSizeResponse> UpdateSizeAsync(LifePortfolioUpdateSizeRequest request)
        {
            await positionRepository.UpdateSizeAsync(request.Ticker, request.Size);
            return new();
        }
    }
}
