using Oid85.FinMarket.Analytics.Application.Helpers;
using Oid85.FinMarket.Analytics.Application.Interfaces.ApiClients;
using Oid85.FinMarket.Analytics.Application.Interfaces.Repositories;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services.Life;
using Oid85.FinMarket.Analytics.Common.KnownConstants;
using Oid85.FinMarket.Analytics.Common.Utils;
using Oid85.FinMarket.Analytics.Core.Models;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Services.Life
{
    public class LifeSuperPortfolioService(
        ITraderFinamApiClient traderFinamApiClient,
        IShareLifePortfolioService shareLifePortfolioService,
        IBondLifePortfolioService bondLifePortfolioService,
        ISevenEtfLifePortfolioService sevenEtfLifePortfolioService,
        IEtfFollowTrendLifePortfolioService etfFollowTrendLifePortfolioService,
        ILifePortfolioRepository lifePortfolioRepository,
        IMoneyRepository moneyRepository,
        IParameterRepository parameterRepository)
        : ILifeSuperPortfolioService
    {
        public async Task<LifeSuperPortfolioResponse> GetLifeSuperPortfolioAsync(LifeSuperPortfolioRequest request)
        {
            var rebalanceDeltaPercent = double.Parse(await parameterRepository.GetParameterValueAsync("RebalanceDeltaPercent") ?? "10");
            var equityPeriod = int.Parse(await parameterRepository.GetParameterValueAsync("LifePortfolioEquityPeriodInDays") ?? "30");

            var lifePortfolioData = (await lifePortfolioRepository.GetAsync()).ToDictionary(k => k.Name, v => v);
            
            var lifePortfolioItemData = lifePortfolioData.ToDictionary(k => k.Key, v => new LifePortfolioItem { Name = v.Key, BrokerName = v.Value.BrokerName, Description = v.Value.Description, Weight = v.Value.Weight ?? 0.0, Type = v.Value.Type });
            var shareBondBalanceLifePortfolioItemData = lifePortfolioItemData.Where(x => x.Value.Type == "ShareBondBalance").ToDictionary(k => k.Key, v => v.Value);
            var etfBalanceLifePortfolioItemData = lifePortfolioItemData.Where(x => x.Value.Type == "EtfBalance").ToDictionary(k => k.Key, v => v.Value);
            var algoBalanceLifePortfolioItemData = lifePortfolioItemData.Where(x => x.Value.Type == "AlgoBalance").ToDictionary(k => k.Key, v => v.Value);

            var bondLifePortfolio = await bondLifePortfolioService.GetPositionListAsync(new ());
            var shareLifePortfolio = await shareLifePortfolioService.GetPositionListAsync(new ());
            var sevenEtfLifePortfolio = await sevenEtfLifePortfolioService.GetPositionListAsync(new ());
            var etfFollowTrendPortfolio = await etfFollowTrendLifePortfolioService.GetPositionListAsync(new());
            var threeEtfLifePortfolio = await traderFinamApiClient.GetPortfolioInfoAsync(new() { AccountName = "OLEG_176683RIK9C3" });
            var shareMomentumLifePortfolio = await traderFinamApiClient.GetPortfolioInfoAsync(new() { AccountName = "OLEG_176683RK3DV" });
            var shareFollowTrendPortfolio = await traderFinamApiClient.GetPortfolioInfoAsync(new() { AccountName = "OLEG_176683RN85G" });

            double shareBondBalanceTotalSum = (shareLifePortfolio.TotalSum + bondLifePortfolio.TotalSum).RoundTo(2);
            double etfBalanceTotalSum = (sevenEtfLifePortfolio.TotalSum + Convert.ToDouble(threeEtfLifePortfolio.Result.TotalSum)).RoundTo(2);
            double algoBalanceTotalSum = (etfFollowTrendPortfolio.TotalSum + Convert.ToDouble(shareFollowTrendPortfolio.Result.TotalSum) + Convert.ToDouble(shareMomentumLifePortfolio.Result.TotalSum)).RoundTo(2);
            double totalSum = (shareBondBalanceTotalSum + etfBalanceTotalSum + algoBalanceTotalSum).RoundTo(2);

            double weightSum = lifePortfolioItemData.Values.Sum(x => x.Weight);
            double shareBondBalanceWeightSum = shareBondBalanceLifePortfolioItemData.Values.Sum(x => x.Weight);
            double etfBalanceWeightSum = etfBalanceLifePortfolioItemData.Values.Sum(x => x.Weight);
            double algoBalanceWeightSum = algoBalanceLifePortfolioItemData.Values.Sum(x => x.Weight);

            shareBondBalanceLifePortfolioItemData[KnownLifePortfolioNames.Bond].LifeCost = bondLifePortfolio.TotalSum.RoundTo(2);
            shareBondBalanceLifePortfolioItemData[KnownLifePortfolioNames.Share].LifeCost = shareLifePortfolio.TotalSum.RoundTo(2);
            etfBalanceLifePortfolioItemData[KnownLifePortfolioNames.SevenEtf].LifeCost = sevenEtfLifePortfolio.TotalSum.RoundTo(2);
            etfBalanceLifePortfolioItemData[KnownLifePortfolioNames.ThreeEtf].LifeCost = Convert.ToDouble(threeEtfLifePortfolio.Result.TotalSum).RoundTo(2);
            algoBalanceLifePortfolioItemData[KnownLifePortfolioNames.EtfWeekUltimateSmoother].LifeCost = etfFollowTrendPortfolio.TotalSum.RoundTo(2);
            algoBalanceLifePortfolioItemData[KnownLifePortfolioNames.Momentum].LifeCost = Convert.ToDouble(shareMomentumLifePortfolio.Result.TotalSum).RoundTo(2);
            algoBalanceLifePortfolioItemData[KnownLifePortfolioNames.ShareWeekUltimateSmoother].LifeCost = Convert.ToDouble(shareFollowTrendPortfolio.Result.TotalSum).RoundTo(2);

            shareBondBalanceLifePortfolioItemData[KnownLifePortfolioNames.Bond].Money = bondLifePortfolio.Money.RoundTo(2);
            shareBondBalanceLifePortfolioItemData[KnownLifePortfolioNames.Share].Money = shareLifePortfolio.Money.RoundTo(2);
            etfBalanceLifePortfolioItemData[KnownLifePortfolioNames.SevenEtf].Money = sevenEtfLifePortfolio.Money.RoundTo(2);
            etfBalanceLifePortfolioItemData[KnownLifePortfolioNames.ThreeEtf].Money = Convert.ToDouble(threeEtfLifePortfolio.Result.Money).RoundTo(2);
            algoBalanceLifePortfolioItemData[KnownLifePortfolioNames.EtfWeekUltimateSmoother].Money = etfFollowTrendPortfolio.Money.RoundTo(2);
            algoBalanceLifePortfolioItemData[KnownLifePortfolioNames.Momentum].Money = Convert.ToDouble(shareMomentumLifePortfolio.Result.Money).RoundTo(2);
            algoBalanceLifePortfolioItemData[KnownLifePortfolioNames.ShareWeekUltimateSmoother].Money = Convert.ToDouble(shareFollowTrendPortfolio.Result.Money).RoundTo(2);

            lifePortfolioItemData = FillLifePortfolioItemData(lifePortfolioItemData, rebalanceDeltaPercent, weightSum, totalSum);
            shareBondBalanceLifePortfolioItemData = FillLifePortfolioItemData(shareBondBalanceLifePortfolioItemData, rebalanceDeltaPercent, shareBondBalanceWeightSum, shareBondBalanceTotalSum);
            etfBalanceLifePortfolioItemData = FillLifePortfolioItemData(etfBalanceLifePortfolioItemData, rebalanceDeltaPercent, etfBalanceWeightSum, etfBalanceTotalSum);
            algoBalanceLifePortfolioItemData = FillLifePortfolioItemData(algoBalanceLifePortfolioItemData, rebalanceDeltaPercent, algoBalanceWeightSum, algoBalanceTotalSum);

            var orderedLifePortfolioItems = lifePortfolioItemData.Values.OrderByDescending(x => x.LifeCost).ToList();
            var orderedShareBondBalanceLifePortfolioItems = shareBondBalanceLifePortfolioItemData.Values.OrderByDescending(x => x.LifeCost).ToList();
            var orderedEtfBalanceLifePortfolioItems = etfBalanceLifePortfolioItemData.Values.OrderByDescending(x => x.LifeCost).ToList();
            var orderedAlgoBalanceLifePortfolioItems = algoBalanceLifePortfolioItemData.Values.OrderByDescending(x => x.LifeCost).ToList();

            for (int i = 0; i < orderedLifePortfolioItems.Count; i++) orderedLifePortfolioItems[i].Number = i + 1;
            for (int i = 0; i < orderedShareBondBalanceLifePortfolioItems.Count; i++) orderedShareBondBalanceLifePortfolioItems[i].Number = i + 1;
            for (int i = 0; i < orderedEtfBalanceLifePortfolioItems.Count; i++) orderedEtfBalanceLifePortfolioItems[i].Number = i + 1;
            for (int i = 0; i < orderedAlgoBalanceLifePortfolioItems.Count; i++) orderedAlgoBalanceLifePortfolioItems[i].Number = i + 1;

            return new LifeSuperPortfolioResponse
            {
                TotalSum = totalSum,
                Portfolios = orderedLifePortfolioItems,
                ShareBondBalancePortfolios = orderedShareBondBalanceLifePortfolioItems,
                EtfBalancePortfolios = orderedEtfBalanceLifePortfolioItems,
                AlgoBalancePortfolios = orderedAlgoBalanceLifePortfolioItems,
                MoneyStatistics = await GetMoneyStatisticsAsync(equityPeriod),
                ShareBondBalanceMoneyStatistics = await GetShareBondBalanceMoneyStatisticsAsync(equityPeriod),
                EtfBalanceMoneyStatistics = await GetEtfBalanceMoneyStatisticsAsync(equityPeriod),
                AlgoBalanceMoneyStatistics = await GetAlgoBalanceMoneyStatisticsAsync(equityPeriod)
            };
        }

        public static Dictionary<string, LifePortfolioItem> FillLifePortfolioItemData(
            Dictionary<string, LifePortfolioItem> data,
            double rebalanceDeltaPercent,
            double weightSum,
            double totalSum)
        {
            foreach (var (_, portfolio) in data)
            {                
                portfolio.Percent = (portfolio.Weight / weightSum * 100.0).RoundTo(2);
                portfolio.Cost = (portfolio.Weight / weightSum * totalSum).RoundTo(2);

                double delta = portfolio.Cost - portfolio.LifeCost;
                double deltaPercent = (delta / portfolio.LifeCost * 100.0).RoundTo(2);

                string recommendation = string.Empty;
                if (deltaPercent > rebalanceDeltaPercent) recommendation = $"докупить";
                if (deltaPercent < -1 * rebalanceDeltaPercent) recommendation = $"сократить";

                string deltaPercentText = deltaPercent switch
                {
                    > 0.0 => $"(-) меньше расч. на {Math.Abs(deltaPercent)} %",
                    < 0.0 => $"(+) больше расч. на {Math.Abs(deltaPercent)} %",
                    _ => string.Empty
                };

                string colorFill = KnownColors.LightGreen;
                if (deltaPercent > rebalanceDeltaPercent) colorFill = KnownColors.LightYellow;
                if (deltaPercent < -1 * rebalanceDeltaPercent) colorFill = KnownColors.LightYellow;

                portfolio.Recommendation = recommendation;
                portfolio.DeltaPercent = deltaPercent;
                portfolio.DeltaPercentText = deltaPercentText;
                portfolio.ColorFill = colorFill;
            }

            return data;
        }

        public async Task SaveMoneyAsync()
        {
            var bondLifePortfolio = await bondLifePortfolioService.GetPositionListAsync(new());
            var shareLifePortfolio = await shareLifePortfolioService.GetPositionListAsync(new());
            var sevenEtfLifePortfolio = await sevenEtfLifePortfolioService.GetPositionListAsync(new());
            var etfFollowTrendPortfolio = await etfFollowTrendLifePortfolioService.GetPositionListAsync(new());
            var threeEtfLifePortfolio = await traderFinamApiClient.GetPortfolioInfoAsync(new() { AccountName = "OLEG_176683RIK9C3" });
            var shareMomentumLifePortfolio = await traderFinamApiClient.GetPortfolioInfoAsync(new() { AccountName = "OLEG_176683RK3DV" });
            var shareFollowTrendPortfolio = await traderFinamApiClient.GetPortfolioInfoAsync(new() { AccountName = "OLEG_176683RN85G" });

            double totalSum =
                (bondLifePortfolio.TotalSum +
                shareLifePortfolio.TotalSum +
                sevenEtfLifePortfolio.TotalSum +
                etfFollowTrendPortfolio.TotalSum +
                Convert.ToDouble(threeEtfLifePortfolio.Result.TotalSum) +
                Convert.ToDouble(shareMomentumLifePortfolio.Result.TotalSum) +
                Convert.ToDouble(shareFollowTrendPortfolio.Result.TotalSum))
                .RoundTo(2);

            var today = DateOnly.FromDateTime(DateTime.Today);

            await moneyRepository.AddAsync([
                new MoneyDateValue { Date = today, Money = totalSum, PortfolioName = KnownLifePortfolioNames.SuperPortfolio },
                new MoneyDateValue { Date = today, Money = bondLifePortfolio.TotalSum.RoundTo(2), PortfolioName = KnownLifePortfolioNames.Bond },
                new MoneyDateValue { Date = today, Money = shareLifePortfolio.TotalSum.RoundTo(2), PortfolioName = KnownLifePortfolioNames.Share },
                new MoneyDateValue { Date = today, Money = sevenEtfLifePortfolio.TotalSum.RoundTo(2), PortfolioName = KnownLifePortfolioNames.SevenEtf },
                new MoneyDateValue { Date = today, Money = etfFollowTrendPortfolio.TotalSum.RoundTo(2), PortfolioName = KnownLifePortfolioNames.EtfWeekUltimateSmoother },
                new MoneyDateValue { Date = today, Money = Convert.ToDouble(threeEtfLifePortfolio.Result.TotalSum).RoundTo(2), PortfolioName = KnownLifePortfolioNames.ThreeEtf },
                new MoneyDateValue { Date = today, Money = Convert.ToDouble(shareMomentumLifePortfolio.Result.TotalSum).RoundTo(2), PortfolioName = KnownLifePortfolioNames.Momentum },
                new MoneyDateValue { Date = today, Money = Convert.ToDouble(shareFollowTrendPortfolio.Result.TotalSum).RoundTo(2), PortfolioName = KnownLifePortfolioNames.ShareWeekUltimateSmoother }
            ]);
        }

        public async Task<LifeSuperPortfolioUpdateWeightResponse> UpdateWeightAsync(LifeSuperPortfolioUpdateWeightRequest request)
        {
            await lifePortfolioRepository.UpdateWeightAsync(request.Name, request.Weight);
            return new();
        }

        private async Task<MoneyStatistics> GetMoneyStatisticsAsync(int equityPeriod) =>
            MoneyStatisticsHelper.GetMoneyStatisticsAsync("Капитал", await moneyRepository.GetAsync(KnownLifePortfolioNames.SuperPortfolio), equityPeriod);
        private async Task<MoneyStatistics> GetShareBondBalanceMoneyStatisticsAsync(int equityPeriod)
        {
            var moneyDateValues1 = await moneyRepository.GetAsync(KnownLifePortfolioNames.Share);
            var moneyDateValues2 = await moneyRepository.GetAsync(KnownLifePortfolioNames.Bond);

            List<DateOnly> dates = [.. moneyDateValues1.Select(x => x.Date), .. moneyDateValues2.Select(x => x.Date)];
            List<DateOnly> orderedDates = [.. dates.Distinct().OrderBy(x => x)];

            var moneyDateValues = orderedDates
                .Select(x => new MoneyDateValue
                {
                    Date = x,
                    Money = (moneyDateValues1.FindLast(xx => xx.Date <= x)?.Money ?? 0.0) + (moneyDateValues2.FindLast(xx => xx.Date <= x)?.Money ?? 0.0)
                })
                .ToList();

            return MoneyStatisticsHelper.GetMoneyStatisticsAsync("Акции и облигации", moneyDateValues, equityPeriod);
        }

        private async Task<MoneyStatistics> GetEtfBalanceMoneyStatisticsAsync(int equityPeriod)
        {
            var moneyDateValues1 = await moneyRepository.GetAsync(KnownLifePortfolioNames.SevenEtf);
            var moneyDateValues2 = await moneyRepository.GetAsync(KnownLifePortfolioNames.ThreeEtf);

            List<DateOnly> dates = [.. moneyDateValues1.Select(x => x.Date), .. moneyDateValues2.Select(x => x.Date)];
            List<DateOnly> orderedDates = [.. dates.Distinct().OrderBy(x => x)];

            var moneyDateValues = orderedDates
                .Select(x => new MoneyDateValue
                {
                    Date = x,
                    Money = (moneyDateValues1.FindLast(xx => xx.Date <= x)?.Money ?? 0.0) + (moneyDateValues2.FindLast(xx => xx.Date <= x)?.Money ?? 0.0)
                })
                .ToList();

            return MoneyStatisticsHelper.GetMoneyStatisticsAsync("ETF", moneyDateValues, equityPeriod);
        }

        private async Task<MoneyStatistics> GetAlgoBalanceMoneyStatisticsAsync(int equityPeriod)
        {
            var moneyDateValues1 = await moneyRepository.GetAsync(KnownLifePortfolioNames.Momentum);
            var moneyDateValues2 = await moneyRepository.GetAsync(KnownLifePortfolioNames.ShareWeekUltimateSmoother);
            var moneyDateValues3 = await moneyRepository.GetAsync(KnownLifePortfolioNames.EtfWeekUltimateSmoother);

            List<DateOnly> dates = [.. moneyDateValues1.Select(x => x.Date), .. moneyDateValues2.Select(x => x.Date), .. moneyDateValues3.Select(x => x.Date)];
            List<DateOnly> orderedDates = [.. dates.Distinct().OrderBy(x => x)];

            var moneyDateValues = orderedDates
                .Select(x => new MoneyDateValue
                {
                    Date = x,
                    Money = (moneyDateValues1.FindLast(xx => xx.Date <= x)?.Money ?? 0.0) + (moneyDateValues2.FindLast(xx => xx.Date <= x)?.Money ?? 0.0) + (moneyDateValues3.FindLast(xx => xx.Date <= x)?.Money ?? 0.0)
                })
                .ToList();

            return MoneyStatisticsHelper.GetMoneyStatisticsAsync("Алго", moneyDateValues, equityPeriod);
        }
    }
}
