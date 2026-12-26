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
using Oid85.FinMarket.Analytics.Core.Responses.ApiClient;

namespace Oid85.FinMarket.Analytics.Application.Services.Life
{
    public class BondLifePortfolioService(
        ITraderTinkoffEldApiClient traderTinkoffApiClient,
        IInstrumentService instrumentService,        
        IMoneyRepository moneyRepository,
        IParameterRepository parameterRepository) 
        : IBondLifePortfolioService
    {
        public async Task<LifeBondPortfolioResponse> GetPositionListAsync(LifePortfolioRequest request)
        {
            var equityPeriod = int.Parse(await parameterRepository.GetParameterValueAsync("LifePortfolioEquityPeriodInDays") ?? "30");

            var portfolioResult = (await traderTinkoffApiClient.GetPortfolioInfoAsync(new () { AccountName = "Bonds" })).Result;

            if (portfolioResult is null) return new();

            var portfolioTickers = portfolioResult.Positions.Where(x => x.Size != 0).Select(x => x.Ticker).ToList();

            var emitents = (await instrumentService.GetStorageEmitentsAsync()) ?? [];

            double totalSum = Convert.ToDouble(portfolioResult.TotalSum);
            double money = Convert.ToDouble(portfolioResult.Money);

            var response = new LifeBondPortfolioResponse
            {
                Money = money,
                TotalSum = totalSum,
                MoneyStatistics = await GetMoneyStatisticsAsync(equityPeriod)
            };

            List<(Emitent Emitent, PositionData Position)> positionsWithEmitent = [];

            foreach (var position in portfolioResult.Positions.Where(x => x.Size != 0))
                positionsWithEmitent.Add(new(emitents.Find(x => x.Name == GetEmitent(position.Name).Name)!, position));

            var positionEmitents = positionsWithEmitent.DistinctBy(x => x.Emitent.Name).Select(x => x.Emitent).OrderBy(x => x.Name).ToList();

            var weightData = positionEmitents.ToDictionary(k => k.Name, GetWeight);

            List<LifeBondEmitentPosition> emitentPositions = []; 

            foreach (var emitent in positionEmitents)
            {
                weightData.TryGetValue(emitent.Name, out var weight);

                var lifeCost = Convert.ToDouble(positionsWithEmitent.Where(x => x.Emitent.Name == emitent.Name).Sum(x => x.Position.Cost));
                var lifePercent = lifeCost / totalSum * 100.0;                
                var percent = weight / weightData.Values.Sum() * 100.0;
                var cost = totalSum * percent / 100.0;
                var (deltaPercent, deltaPercentText) = GetDeltaPercent(cost, lifeCost);
                string recommendation = GetRecommendation(deltaPercent);
                string colorFill = GetColor(deltaPercent);

                emitentPositions.Add(
                    new LifeBondEmitentPosition
                    {
                        EmitentName = emitent.Name,
                        Alias = emitent.Alias ?? string.Empty,
                        Rating = emitent.Rating ?? string.Empty,
                        ColorFill = colorFill,
                        Weight = weight,
                        LifeCost = lifeCost.RoundTo(2),
                        LifePercent = lifePercent.RoundTo(2),
                        Cost = cost.RoundTo(2),
                        Percent = percent.RoundTo(2),
                        DeltaPercentText = deltaPercentText,
                        Recommendation = recommendation,
                        BondPositions = [.. positionsWithEmitent
                            .Where(x => x.Emitent.Name == emitent.Name)
                            .Select(x => 
                                new LifeBondPosition
                                {
                                    Ticker = x.Position.Ticker,
                                    Name = x.Position.Name,
                                    LifeSize = x.Position.Size,
                                    LifeCost = Convert.ToDouble(x.Position.Cost).RoundTo(2),
                                    ColorFill = colorFill
                                })]
                    });
            }

            response.EmitentPositions = [
                    .. emitentPositions.Where(x => x.EmitentName == "ОФЗ"),
                    .. emitentPositions.Where(x => x.EmitentName != "ОФЗ").Where(x => x.Rating == "AAA").OrderByDescending(x => x.LifeCost),
                    .. emitentPositions.Where(x => x.EmitentName != "ОФЗ").Where(x => x.Rating == "AA").OrderByDescending(x => x.LifeCost),
                    .. emitentPositions.Where(x => x.EmitentName != "ОФЗ").Where(x => x.Rating == "A").OrderByDescending(x => x.LifeCost)
                ];

            for (int i = 0; i < response.EmitentPositions.Count; i++)
                response.EmitentPositions[i].Number = i + 1;

            return response;

            (string Name, string Rating) GetEmitent(string instrumentName)
            {
                foreach (var emitent in emitents)
                {
                    var keyWords = emitent.KeyWord!.Split(';').ToList();

                    foreach (var keyWord in keyWords)
                        if (instrumentName.Contains(keyWord))
                            return (emitent.Name ?? string.Empty, emitent.Rating ?? string.Empty);
                }

                return (string.Empty, string.Empty);
            }

            double GetWeight(Emitent emitent)
            {
                if (emitent.Name == "ОФЗ") return 20.0;

                if (emitent.Rating == "AAA") return 1.0;
                if (emitent.Rating == "AA") return 1.0;
                if (emitent.Rating == "A") return 1.0;

                return 1.0;
            }

            (double deltaPercent, string deltaPercentText) GetDeltaPercent(double cost, double lifeCost)
            {
                double delta = cost - lifeCost;

                double deltaPercent = (Convert.ToDouble(delta) / Convert.ToDouble(lifeCost) * 100.0).RoundTo(2);

                string deltaPercentText = deltaPercent switch
                {
                    > 0.0 => $"(-) меньше расч. на {Math.Abs(deltaPercent)} %",
                    < 0.0 => $"(+) больше расч. на {Math.Abs(deltaPercent)} %",
                    _ => string.Empty
                };

                return (deltaPercent, deltaPercentText);
            }

            string GetRecommendation(double deltaPercent)
            {
                const double deltaLimit = 10.0;

                return deltaPercent switch
                {
                    > deltaLimit => $"докупить",
                    < -1 * deltaLimit => $"сократить",
                    _ => string.Empty
                };
            }

            string GetColor(double deltaPercent)
            {
                    const double deltaLimit = 10.0;

                    return deltaPercent switch
                    {
                        > deltaLimit => KnownColors.LightYellow,
                        < -1 * deltaLimit => KnownColors.LightYellow,
                        _ => KnownColors.LightGreen
                    };
                }
            }

        private async Task<MoneyStatistics> GetMoneyStatisticsAsync(int equityPeriod) =>
            MoneyStatisticsHelper.GetMoneyStatisticsAsync(await moneyRepository.GetAsync(KnownLifePortfolioNames.Bond), equityPeriod);
    }
}
