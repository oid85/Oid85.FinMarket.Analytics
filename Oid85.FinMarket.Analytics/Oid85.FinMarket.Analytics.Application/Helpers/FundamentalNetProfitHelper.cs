using Oid85.FinMarket.Analytics.Common.KnownConstants;
using Oid85.FinMarket.Analytics.Core.Models;

namespace Oid85.FinMarket.Analytics.Application.Helpers
{
    public static class FundamentalNetProfitHelper
    {
        public static FundamentalCompanyParameter CreateNetProfit(HashSet<FundamentalParameter> fundamentalParameterSet, List<string> periods, string calculateRatioPeriod)
        {
            var (lastPeriod, lastValue, isActual, historyParameters) = FundamentalCommonHelper.GetFields(fundamentalParameterSet, periods, KnownFundamentalParameterTypes.NetProfit);
            var (ratio, ratioText, ratioShortText, colorFill) = GetRatio(historyParameters, calculateRatioPeriod);

            return new FundamentalCompanyParameter
            {
                Name = KnownFundamentalParameterTypes.NetProfit,
                Description = "Чистая прибыль",
                MeasureUnit = "млрд. руб.",
                LastPeriod = lastPeriod,
                LastValue = lastValue,
                IsActual = isActual,
                History = historyParameters,
                Score = ratio,
                ScoreText = ratioText,
                ScoreShortText = ratioShortText,
                ColorFill = colorFill
            };
        }

        public static (double Ratio, string RatioText, string RatioShortText, string ColorFill) GetRatio(Dictionary<string, double?> historyParameters, string calculateRatioPeriod)
        {
            return (0.0, string.Empty, string.Empty, string.Empty);
        }

        public static (string ComparePeriod, double? CompareValue) GetCompareHistoryParameter(Dictionary<string, double?> historyParameters, string calculateRatioPeriod)
        {
            var compareParameter = historyParameters.Where(x => x.Value.HasValue).LastOrDefault(x => int.Parse(x.Key) >= int.Parse(calculateRatioPeriod));
            return (compareParameter.Key, compareParameter.Value);
        }
    }
}

