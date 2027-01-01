using Oid85.FinMarket.Analytics.Common.KnownConstants;
using Oid85.FinMarket.Analytics.Core.Models;
using static Oid85.FinMarket.Analytics.Application.Helpers.FundamentalCommonHelper;

namespace Oid85.FinMarket.Analytics.Application.Helpers
{
    public static class FundamentalNetProfitHelper
    {
        public static FundamentalCompanyParameter CreateNetProfit(HashSet<FundamentalParameter> fundamentalParameterSet, List<string> periods, string calculateRatioPeriod)
        {
            var (lastPeriod, lastValue, isActual, historyParameters) = GetFields(fundamentalParameterSet, periods, KnownFundamentalParameterTypes.NetProfit);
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
            var (comparePeriod, compareValue) = GetCompareHistoryParameter(historyParameters, calculateRatioPeriod);

            if (compareValue is null) return (Score: 0.0, ScoreText: string.Empty, ColorFill: string.Empty);
            if (IsTwoYearUp(historyParameters, comparePeriod)) return (Score: 1.0, ScoreText: "✅ Рост чистой прибыли 2 года подряд", ColorFill: KnownColors.Green);
            if (IsOneYearUp(historyParameters, comparePeriod)) return (Score: 0.9, ScoreText: "✅ Рост чистой прибыли", ColorFill: KnownColors.Green);
            if (IsOneYearDown(historyParameters, comparePeriod)) return (Score: 0.75, ScoreText: "⚠️ Падение чистой прибыли", ColorFill: KnownColors.Yellow);
            if (IsTwoYearDown(historyParameters, comparePeriod)) return (Score: 0.5, ScoreText: "❗ Падение чистой прибыли 2 года подряд", ColorFill: KnownColors.Red);
            if (IsNegative(historyParameters, comparePeriod)) return (Score: 0.0, ScoreText: "❗ Отриц. чистая прибыль", ColorFill: KnownColors.Red);

            return (Score: 0.0, ScoreText: string.Empty, ColorFill: string.Empty);
        }
    }
}

