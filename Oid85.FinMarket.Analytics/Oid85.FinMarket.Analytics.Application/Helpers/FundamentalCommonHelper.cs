using Oid85.FinMarket.Analytics.Core.Models;

namespace Oid85.FinMarket.Analytics.Application.Helpers
{
    public static class FundamentalCommonHelper
    {
        public static (string? LastPeriod, double? LastValue, bool IsActual, Dictionary<string, double?> History) GetFields(
            HashSet<FundamentalParameter> fundamentalParameterSet, List<string> periods, string parameterType)
        {
            var filteredParameters = fundamentalParameterSet.Where(x => x.Type == parameterType).ToList();
            var historyParameters = periods.ToDictionary(k => k, v => filteredParameters.Find(x => x.Period == v)?.Value);
            var notNullHistoryParameters = historyParameters.Where(x => x.Value.HasValue).ToDictionary();
            
            string? lastPeriod = notNullHistoryParameters.Count == 0 ? null : notNullHistoryParameters.Last().Key;
            double? lastValue = notNullHistoryParameters.Count == 0 ? null : notNullHistoryParameters.Last().Value;
            bool isActual = lastPeriod == periods[^1];

            return (lastPeriod, lastValue, isActual, historyParameters);
        }

        public static (string? LastPeriod, double? LastValue, bool IsActual, Dictionary<string, double?> History) GetFields(
            HashSet<FundamentalParameter> fundamentalParameterSet, List<string> periods,
            string parameterType1, string parameterType2)
        {
            var filteredParameters1 = fundamentalParameterSet.Where(x => x.Type == parameterType1).ToList();
            var filteredParameters2 = fundamentalParameterSet.Where(x => x.Type == parameterType2).ToList();

            var historyParameters = periods.ToDictionary(
                k => k,
                v =>
                {
                    var num1 = filteredParameters1.Find(x => x.Period == v)?.Value; if (!num1.HasValue) return null;
                    var num2 = filteredParameters2.Find(x => x.Period == v)?.Value; if (!num2.HasValue) return null;

                    return num1 / num2; 
                });
            
            var notNullHistoryParameters = historyParameters.Where(x => x.Value.HasValue).ToDictionary();

            string? lastPeriod = notNullHistoryParameters.Count == 0 ? null : notNullHistoryParameters.Last().Key;
            double? lastValue = notNullHistoryParameters.Count == 0 ? null : notNullHistoryParameters.Last().Value;
            bool isActual = lastPeriod == periods[^1];

            return (lastPeriod, lastValue, isActual, historyParameters);
        }
    }
}

