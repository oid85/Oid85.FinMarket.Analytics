using Oid85.FinMarket.Analytics.Common.KnownConstants;
using Oid85.FinMarket.Analytics.Core.Models;

namespace Oid85.FinMarket.Analytics.Application.Helpers
{
    public static class FundamentalNetProfitHelper
    {
        public static FundamentalCompanyParameter CreateNetProfit(HashSet<FundamentalParameter> fundamentalParameterSet, List<string> periods, string calculateRatioPeriod)
        {
            var (lastPeriod, lastValue, isActual, historyParameters) = FundamentalCommonHelper.GetFields(fundamentalParameterSet, periods, KnownFundamentalParameterTypes.NetProfit);
            var (score, scoreText, colorFill) = GetScore(historyParameters, calculateRatioPeriod);

            return new FundamentalCompanyParameter
            {
                Name = KnownFundamentalParameterTypes.NetProfit,
                Description = "Чистая прибыль",
                MeasureUnit = "млрд. руб.",
                LastPeriod = lastPeriod,
                LastValue = lastValue,
                IsActual = isActual,
                History = historyParameters,
                Score = score,
                ScoreText = scoreText,
                ColorFill = colorFill
            };
        }

        public static (double Score, string ScoreText, string ColorFill) GetScore(Dictionary<string, double?> historyParameters, string calculateRatioPeriod)
        {
            var (comparePeriod, compareValue) = FundamentalCommonHelper.GetCompareHistoryParameter(historyParameters, calculateRatioPeriod);

            if (compareValue is null) return (Score: 0.0, ScoreText: string.Empty, ColorFill: string.Empty);
            if (FundamentalCommonHelper.IsTwoYearUp(historyParameters, comparePeriod)) return (Score: 1.0, ScoreText: "✅ Рост чистой прибыли 2 года подряд", ColorFill: KnownColors.Green);
            if (FundamentalCommonHelper.IsOneYearUp(historyParameters, comparePeriod)) return (Score: 0.9, ScoreText: "✅ Рост чистой прибыли", ColorFill: KnownColors.Green);
            if (FundamentalCommonHelper.IsOneYearDown(historyParameters, comparePeriod)) return (Score: 0.75, ScoreText: "⚠️ Падение чистой прибыли", ColorFill: KnownColors.Yellow);
            if (FundamentalCommonHelper.IsTwoYearDown(historyParameters, comparePeriod)) return (Score: 0.5, ScoreText: "❗ Падение чистой прибыли 2 года подряд", ColorFill: KnownColors.Red);
            if (FundamentalCommonHelper.IsNegative(historyParameters, comparePeriod)) return (Score: 0.0, ScoreText: "❗ Отриц. чистая прибыль", ColorFill: KnownColors.Red);

            return (Score: 0.0, ScoreText: string.Empty, ColorFill: string.Empty);
        }
    }
}

