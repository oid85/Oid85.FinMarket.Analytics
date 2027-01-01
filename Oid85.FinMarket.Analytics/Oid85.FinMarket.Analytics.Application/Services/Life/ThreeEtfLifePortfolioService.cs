using Oid85.FinMarket.Analytics.Application.Helpers;
using Oid85.FinMarket.Analytics.Application.Interfaces.ApiClients;
using Oid85.FinMarket.Analytics.Application.Interfaces.Repositories;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services.Life;
using Oid85.FinMarket.Analytics.Common.KnownConstants;
using Oid85.FinMarket.Analytics.Common.Utils;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Services.Life
{
    public class ThreeEtfLifePortfolioService(        
        ITraderFinamApiClient traderFinamApiClient,
        IMoneyRepository moneyRepository,
        IParameterRepository parameterRepository)
        : IThreeEtfLifePortfolioService
    {
        public async Task<LifePortfolioResponse> GetPositionListAsync(LifePortfolioRequest request)
        {
            var rebalanceDeltaPercent = double.Parse(await parameterRepository.GetParameterValueAsync("RebalanceDeltaPercent") ?? "10");
            var equityPeriod = int.Parse(await parameterRepository.GetParameterValueAsync("LifePortfolioEquityPeriodInDays") ?? "30");

            var lifePortfolioInfo = (await traderFinamApiClient.GetPortfolioInfoAsync(new() { AccountName = "OLEG_176683RIK9C3" })).Result;

            if (lifePortfolioInfo is null) return new();

            var portfolioPositionData = lifePortfolioInfo.Positions
                .Where(x => x.Size != 0)
                .ToDictionary(k => k.Ticker, v => v);

            var tickers = portfolioPositionData.Keys.Select(x => $"{x}@MISX").ToList();

            var priceData = lifePortfolioInfo.Positions
                .Where(x => x.Size != 0)
                .ToDictionary(k => k.Ticker.Replace("@MISX", ""), v => Convert.ToDouble(v.CurrentPrice));

            var weightData = portfolioPositionData.ToDictionary(k => k.Key, v => GetWeight(v.Key));

            double totalSum = Convert.ToDouble(lifePortfolioInfo.TotalSum + lifePortfolioInfo.Money).RoundTo(2);

            var positions = portfolioPositionData.Values
                .Select(x =>
                {                    
                    priceData.TryGetValue(x.Ticker, out var priceValue);
                    portfolioPositionData.TryGetValue(x.Ticker, out var portfolioPosition);

                    string name = portfolioPosition?.Name ?? string.Empty;
                    var weight = GetWeight(x.Ticker);
                    var lifeSize = portfolioPosition?.Size ?? 0;
                    var price = priceValue.RoundTo(2);
                    var cost = GetCost(x.Ticker);
                    var size = GetSize(x.Ticker);
                    var percent = (cost / totalSum * 100.0).RoundTo(2);
                    var (delta, deltaText) = GetDelta(size, lifeSize);
                    var (deltaPercent, deltaPercentText) = GetDeltaPercent(size, lifeSize);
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
                        Price = price,
                        Delta = delta,
                        DeltaPercent = deltaPercent,
                        DeltaText = deltaText,
                        DeltaPercentText = deltaPercentText,
                        Recommendation = recommendation,
                        ColorFill = colorFill
                    };
                })
                .ToList();

            return new LifePortfolioResponse
            {
                TotalSum = totalSum,
                Money = Convert.ToDouble(lifePortfolioInfo.Money),
                PortfolioPositions = GetOrderedPositions(positions, request.OrderField),
                MoneyStatistics = await GetMoneyStatisticsAsync(equityPeriod)
            };

            double GetWeight(string ticker) => 1.0;

            int GetSize(string ticker)
            {
                priceData.TryGetValue(ticker, out var price);
                double tickerCost = GetCost(ticker);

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
            MoneyStatisticsHelper.GetMoneyStatisticsAsync("Капитал", await moneyRepository.GetAsync(KnownLifePortfolioNames.ThreeEtf), equityPeriod);
    }
}