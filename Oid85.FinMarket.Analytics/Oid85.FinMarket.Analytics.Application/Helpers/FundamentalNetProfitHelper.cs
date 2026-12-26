using System.Net.WebSockets;
using Oid85.FinMarket.Analytics.Common.KnownConstants;
using Oid85.FinMarket.Analytics.Core.Models;

namespace Oid85.FinMarket.Analytics.Application.Helpers
{
    public static class FundamentalNetProfitHelper
    {
        public static FundamentalCompanyParameter CreateNetProfit(HashSet<FundamentalParameter> fundamentalParameterSet, List<string> periods)
        {
            var (lastPeriod, lastValue, isActual, historyParameters) = FundamentalCommonHelper.GetFields(fundamentalParameterSet, periods, KnownFundamentalParameterTypes.NetProfit);
            var (ratio, ratioText, ratioShortText, colorFill) = GetRatio(historyParameters);

            return new FundamentalCompanyParameter
            {
                Name = KnownFundamentalParameterTypes.NetProfit,
                Description = "Чистая прибыль",
                EUnit = "млрд. руб.",
                LastPeriod = lastPeriod,
                LastValue = lastValue,
                IsActual = isActual,
                History = historyParameters,
                Ratio = ratio,
                RatioText = ratioText,
                RatioShortText = ratioShortText,
                ColorFill = colorFill
            };
        }

        public static (double Ratio, string RatioText, string RatioShortText, string ColorFill) GetRatio(Dictionary<string, double?> historyParameters)
        {
            return (0.0, string.Empty, string.Empty, string.Empty);
        }
    }
}

