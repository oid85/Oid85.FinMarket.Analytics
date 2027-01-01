using Oid85.FinMarket.Analytics.Application.Helpers;
using Oid85.FinMarket.Analytics.Application.Interfaces.ApiClients;
using Oid85.FinMarket.Analytics.Application.Interfaces.Repositories;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services.Life;
using Oid85.FinMarket.Analytics.Common.KnownConstants;
using Oid85.FinMarket.Analytics.Common.Utils;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Requests.ApiClient;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Services.Life
{
    public class SevenEtfLifePortfolioService(
        ITraderTinkoffOidApiClient traderTinkoffApiClient,
        IInstrumentService instrumentService,
        IDataService dataService,        
        IMoneyRepository moneyRepository,
        IParameterRepository parameterRepository) 
        : ISevenEtfLifePortfolioService
    {
        public async Task<LifePortfolioResponse> GetPositionListAsync(LifePortfolioRequest request)
        {
            var rebalanceDeltaPercent = double.Parse(await parameterRepository.GetParameterValueAsync("RebalanceDeltaPercent") ?? "10");
            var equityPeriod = int.Parse(await parameterRepository.GetParameterValueAsync("LifePortfolioEquityPeriodInDays") ?? "30");

            List<string> shareTickers = ["TITR", "TDIV", "TMOS", "TRND"];
            List<string> bondTickers = ["TOFZ", "TBRU"];
            List<string> goldTickers = ["TGLD", "GOLD"];
            List<string> currencyTickers = ["TCNY", "TLCB"];
            List<string> moneyTickers = ["TMON", "TPAY"];

            var portfolioResponse = await traderTinkoffApiClient.GetPortfolioInfoAsync(
                new TinkoffPortfolioInfoRequest { AccountName = "ETF" });

            if (portfolioResponse.Result is null) return new();

            var portfolioPositionData = portfolioResponse.Result.Positions
                .Where(x => x.Size != 0)
                .ToDictionary(k => k.Ticker, v => v);

            var tickers = portfolioPositionData.Keys.ToList();

            var candleData = await dataService.GetCandleDataAsync(tickers);

            var instrumentData = (await instrumentService.GetInstrumentListAsync())
                .Where(x => x.Type == KnownInstrumentTypes.Etf)
                .Where(x => portfolioPositionData.ContainsKey(x.Ticker))
                .ToDictionary(k => k.Ticker, v => v);

            var weightData = portfolioPositionData.ToDictionary(k => k.Key, v => GetWeight(v.Key));

            double totalSum = Convert.ToDouble(portfolioResponse.Result.TotalSum);
            double money = Convert.ToDouble(portfolioResponse.Result.Money);

            var positions = portfolioPositionData.Values
                .Select(x =>
                {
                    instrumentData.TryGetValue(x.Ticker, out var instrument);
                    portfolioPositionData.TryGetValue(x.Ticker, out var portfolioPosition);
                    weightData.TryGetValue(x.Ticker, out var weight);

                    string name = portfolioPosition?.Name ?? string.Empty;                    
                    var lifeSize = portfolioPosition?.Size ?? 0;
                    var price = portfolioPosition?.CurrentPrice ?? 0;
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
                        Weight = weight,
                        Cost = cost,
                        Percent = percent,
                        Size = size,
                        LifeSize = lifeSize,
                        Price = Convert.ToDouble(price),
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

            var classActiveItems = new List<ClassActiveItem>
            {
                new() { Name = $"Акции ({string.Join(',', shareTickers.OrderBy(x => x))})", Percent = GetAssetClassPercent(shareTickers), Cost = GetAssetClassCost(shareTickers) },
                new() { Name = $"Облигации ({string.Join(',', bondTickers.OrderBy(x => x))})", Percent = GetAssetClassPercent(bondTickers), Cost = GetAssetClassCost(bondTickers) },
                new() { Name = $"Золото ({string.Join(',', goldTickers.OrderBy(x => x))})", Percent = GetAssetClassPercent(goldTickers), Cost = GetAssetClassCost(goldTickers) },
                new() { Name = $"Валюта ({string.Join(',', currencyTickers.OrderBy(x => x))})", Percent = GetAssetClassPercent(currencyTickers), Cost = GetAssetClassCost(currencyTickers) },
                new() { Name = $"Денежная часть ({string.Join(',', moneyTickers.OrderBy(x => x))})", Percent = GetAssetClassPercent(moneyTickers), Cost = GetAssetClassCost(moneyTickers) },
            };

            return new LifePortfolioResponse
            {
                TotalSum = totalSum,
                Money = money,
                PortfolioPositions = GetOrderedPositions(positions),
                ClassActiveItems = GetOrderedClassActives(classActiveItems),
                MoneyStatistics = await GetMoneyStatisticsAsync(equityPeriod)
            };

            double GetWeight(string ticker)
            {
                double shareWeight = 25.0;
                double bondWeight = 25.0;
                double moneyWeight = 25.0;
                double goldWeight = 12.5;
                double currencyWeight = 12.5;
                
                if (shareTickers.Contains(ticker)) return shareWeight / shareTickers.Count;
                if (bondTickers.Contains(ticker)) return bondWeight / bondTickers.Count;                
                if (currencyTickers.Contains(ticker)) return currencyWeight / currencyTickers.Count;
                if (moneyTickers.Contains(ticker)) return moneyWeight / moneyTickers.Count;

                if (goldTickers.Contains(ticker))
                {
                    if (ticker == "TGLD") return goldWeight * 5.0 / 100.0;
                    if (ticker == "GOLD") return goldWeight * 95.0 / 100.0;
                }

                return 0.0;
            }

            double GetAssetClassPercent(List<string> tickers)
            {
                double weightSum = weightData.Values.Sum();

                double weight = weightData
                    .Where(x => tickers.Contains(x.Key))
                    .Sum(x => x.Value);

                double percent = (weight / weightSum * 100.0).RoundTo(2);

                return percent;
            }

            double GetAssetClassCost(List<string> tickers) => 
                (totalSum * GetAssetClassPercent(tickers) / 100.0).RoundTo(2);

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

            int GetSize(string ticker)
            {
                instrumentData.TryGetValue(ticker, out var instrument);
                portfolioPositionData.TryGetValue(ticker, out var portfolioPosition);

                double tickerCost = GetCost(ticker);
                double price = Convert.ToDouble(portfolioPosition?.CurrentPrice ?? 0);

                return price == 0.0 ? 0 : Convert.ToInt32(Math.Truncate(tickerCost / price));
            }

            double GetCost(string ticker)
            {                
                weightData.TryGetValue(ticker, out var weight);

                double weightSum = weightData.Values.Sum();
                double share = weight / weightSum;

                return (totalSum * share).RoundTo(2);
            }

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
            List<LifePositionItem> positions)
        {
            List<LifePositionItem> orderedPositions = [.. positions.OrderByDescending(x => x.DeltaPercent)];

            for (int i = 0; i < orderedPositions.Count; i++)
                orderedPositions[i].Number = i + 1;

            return orderedPositions;
        }

        private static List<ClassActiveItem> GetOrderedClassActives(
            List<ClassActiveItem> items)
        {
            List<ClassActiveItem> orderedItems = [.. items.OrderByDescending(x => x.Percent)];

            for (int i = 0; i < orderedItems.Count; i++)
                orderedItems[i].Number = i + 1;

            return orderedItems;
        }

        private async Task<MoneyStatistics> GetMoneyStatisticsAsync(int equityPeriod) =>
            MoneyStatisticsHelper.GetMoneyStatisticsAsync("Капитал", await moneyRepository.GetAsync(KnownLifePortfolioNames.SevenEtf), equityPeriod);
    }
}
