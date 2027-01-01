using Oid85.FinMarket.Analytics.Application.Helpers;
using Oid85.FinMarket.Analytics.Application.Interfaces.ApiClients;
using Oid85.FinMarket.Analytics.Application.Interfaces.Repositories;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services.Life;
using Oid85.FinMarket.Analytics.Common.KnownConstants;
using Oid85.FinMarket.Analytics.Common.Utils;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Services.Life
{
    public class ShareFollowTrendLifePortfolioService(        
        ITraderFinamApiClient traderFinamApiClient,
        IInstrumentService instrumentService,
        IMoneyRepository moneyRepository,
        IParameterRepository parameterRepository)
        : IShareFollowTrendLifePortfolioService
    {
        public async Task<LifePortfolioResponse> GetPositionListAsync(LifePortfolioRequest request)
        {
            var equityPeriod = int.Parse(await parameterRepository.GetParameterValueAsync("LifePortfolioEquityPeriodInDays") ?? "30");

            var lifePortfolioInfo = (await traderFinamApiClient.GetPortfolioInfoAsync(new() { AccountName = "OLEG_176683RN85G" })).Result;

            if (lifePortfolioInfo is null) return new();

            var portfolioPositionData = lifePortfolioInfo.Positions
                .Where(x => x.Size != 0)
                .ToDictionary(k => k.Ticker, v => v);

            var priceData = lifePortfolioInfo.Positions
                .Where(x => x.Size != 0)
                .ToDictionary(k => k.Ticker.Replace("@MISX", ""), v => Convert.ToDouble(v.CurrentPrice));

            var weightData = portfolioPositionData.ToDictionary(k => k.Key, v => GetWeight(v.Key));

            double totalSum = Convert.ToDouble(lifePortfolioInfo.TotalSum + lifePortfolioInfo.Money).RoundTo(2);

            var instrumentData = (await instrumentService.GetInstrumentListAsync())                                
                .ToDictionary(k => k.Ticker, v => v);

            var positions = portfolioPositionData.Values
                .Select(x =>
                {
                    priceData.TryGetValue(x.Ticker, out var priceValue);
                    portfolioPositionData.TryGetValue(x.Ticker, out var portfolioPosition);
                    instrumentData.TryGetValue(x.Ticker, out var instrument);

                    string name = x.Ticker == "FMMM" ? "Денежный рынок" : instrument?.Name ?? string.Empty;
                    var weight = GetWeight(x.Ticker);
                    var lifeSize = portfolioPosition?.Size ?? 0;
                    var price = priceValue.RoundTo(2);
                    var cost = Convert.ToDouble(portfolioPosition?.Cost ?? 0).RoundTo(2);
                    var size = portfolioPosition?.Size ?? 0;
                    var percent = (cost / totalSum * 100.0).RoundTo(2);
                    string colorFill = KnownColors.LightGreen;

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
            MoneyStatisticsHelper.GetMoneyStatisticsAsync("Капитал", await moneyRepository.GetAsync(KnownLifePortfolioNames.ShareWeekUltimateSmoother), equityPeriod);
    }
}