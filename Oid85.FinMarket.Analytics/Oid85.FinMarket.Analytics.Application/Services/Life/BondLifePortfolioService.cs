using System.Diagnostics.Metrics;
using Oid85.FinMarket.Analytics.Application.Helpers;
using Oid85.FinMarket.Analytics.Application.Interfaces.ApiClients;
using Oid85.FinMarket.Analytics.Application.Interfaces.Repositories;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Common.KnownConstants;
using Oid85.FinMarket.Analytics.Common.Utils;
using Oid85.FinMarket.Analytics.Core.Models;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Requests.ApiClient;
using Oid85.FinMarket.Analytics.Core.Responses;
using Oid85.FinMarket.Analytics.Core.Responses.ApiClient;

namespace Oid85.FinMarket.Analytics.Application.Services.Life
{
    public class BondLifePortfolioService(
        ITraderTinkoffEldApiClient traderTinkoffApiClient,
        IInstrumentService instrumentService,
        IBondLifePositionRepository positionRepository,
        IParameterRepository parameterRepository,
        IMoneyRepository moneyRepository) 
        : IBondLifePortfolioService
    {
        public async Task<LifeBondPortfolioResponse> GetPositionListAsync(LifePortfolioRequest request)
        {
            var portfolioResult = (await traderTinkoffApiClient.GetPortfolioInfoAsync(new () { AccountName = "Bonds" })).Result;
            var portfolioTickers = portfolioResult.Positions.Select(x => x.Ticker).ToList();

            var emitents = (await instrumentService.GetStorageEmitentsAsync()) ?? [];

            double totalSum = Convert.ToDouble(portfolioResult.TotalSum);
            double money = Convert.ToDouble(portfolioResult.Money);

            var response = new LifeBondPortfolioResponse
            {
                Money = money,
                TotalSum = totalSum,
                MoneyStatistics = await GetMoneyStatisticsAsync()
            };

            List<(Emitent Emitent, PositionData Position)> positionsWithEmitent = [];

            foreach (var position in portfolioResult.Positions)
                positionsWithEmitent.Add(new(emitents.Find(x => x.Name == GetEmitent(position.Name).Name)!, position));

            var positionEmitents = positionsWithEmitent.DistinctBy(x => x.Emitent.Name).Select(x => x.Emitent).OrderBy(x => x.Name).ToList();

            List<LifeBondEmitentPosition> emitentPositions = []; 

            foreach (var emitent in positionEmitents)
            {
                var lifeCost = Convert.ToDouble(positionsWithEmitent.Where(x => x.Emitent.Name == emitent.Name).Sum(x => x.Position.Cost));
                var lifePercent = lifeCost / totalSum * 100.0;

                emitentPositions.Add(
                    new LifeBondEmitentPosition
                    {
                        EmitentName = emitent.Name,
                        Rating = emitent.Rating ?? string.Empty,
                        ColorFill = KnownColors.White,
                        LifeCost = lifeCost.RoundTo(2),
                        LifePercent = lifePercent.RoundTo(2),
                        BondPositions = [.. positionsWithEmitent
                            .Where(x => x.Emitent.Name == emitent.Name)
                            .Select(x => 
                                new LifeBondPosition
                                {
                                    Ticker = x.Position.Ticker,
                                    Name = x.Position.Name,
                                    LifeSize = x.Position.Size,
                                    LifeCost = Convert.ToDouble(x.Position.Cost).RoundTo(2),
                                    ColorFill = KnownColors.LightGreen,
                                })]
                    });
            }

            response.EmitentPositions = [.. emitentPositions.OrderByDescending(x => x.LifeCost)];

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
        }

        private async Task<MoneyStatistics> GetMoneyStatisticsAsync() =>
            MoneyStatisticsHelper.GetMoneyStatisticsAsync(await moneyRepository.GetAsync("Bond"));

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
                    Size = int.Parse(x[3].Replace("\"", "")),
                    Weight = 1.0
                })
                .ToList();

            await positionRepository.DeleteAsync();
            await positionRepository.AddAsync(models);

            return new ();
        }
    }
}
