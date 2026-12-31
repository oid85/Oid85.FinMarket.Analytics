using Newtonsoft.Json.Linq;
using Oid85.FinMarket.Analytics.Core.Models;

namespace Oid85.FinMarket.Analytics.Application.Helpers
{
    public static class FundamentalCommonHelper
    {
        public static (string? LastPeriod, double? LastValue, bool IsActual, Dictionary<string, double?> HistoryParameters) GetFields(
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

        /// <summary>
        /// Отношение parameterType1 / parameterType2
        /// </summary>
        public static (string? LastPeriod, double? LastValue, bool IsActual, Dictionary<string, double?> HistoryParameters) GetFields(
            HashSet<FundamentalParameter> fundamentalParameterSet, List<string> periods, string parameterType1, string parameterType2)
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

        public static (string ComparePeriod, double? CompareValue) GetCompareHistoryParameter(Dictionary<string, double?> historyParameters, string calculateRatioPeriod)
        {
            var compareParameter = historyParameters.Where(x => x.Value.HasValue).LastOrDefault(x => int.Parse(x.Key) >= int.Parse(calculateRatioPeriod));
            return (ComparePeriod: compareParameter.Key, CompareValue: compareParameter.Value);
        }

        /// <summary>
        /// Отрицательное значение
        /// </summary>
        public static bool IsNegative(Dictionary<string, double?> historyParameters, string сomparePeriod) =>
            IsLess(historyParameters, сomparePeriod, 0.0);

        /// <summary>
        /// Положительное значение
        /// </summary>
        public static bool IsPositive(Dictionary<string, double?> historyParameters, string сomparePeriod) =>
            IsMore(historyParameters, сomparePeriod, 0.0);

        /// <summary>
        /// Больше
        /// </summary>
        public static bool IsMore(Dictionary<string, double?> historyParameters, string сomparePeriod, double limitValue)
        {
            if (!historyParameters.TryGetValue(сomparePeriod, out double? value) || !value.HasValue) return false;
            
            if (value > limitValue) return true;

            return false;
        }

        /// <summary>
        /// Меньше
        /// </summary>
        public static bool IsLess(Dictionary<string, double?> historyParameters, string сomparePeriod, double limitValue)
        {
            if (!historyParameters.TryGetValue(сomparePeriod, out double? value) || !value.HasValue) return false;
            
            if (value < limitValue) return true;

            return false;
        }

        /// <summary>
        /// Рост значения по сравнению с пред. периодом
        /// </summary>
        public static bool IsOneYearUp(Dictionary<string, double?> historyParameters, string сomparePeriod)
        {
            if (historyParameters.Count < 2) return false;

            int сomparePeriodInt = int.Parse(сomparePeriod);
            
            if (!historyParameters.TryGetValue((сomparePeriodInt - 1).ToString(), out double? value0) || !value0.HasValue) return false;
            if (!historyParameters.TryGetValue(сomparePeriod, out double? value1) || !value1.HasValue) return false;

            if (value0 < value1) return true;
            
            return false;
        }

        /// <summary>
        /// Падение значения по сравнению с пред. периодом
        /// </summary>
        public static bool IsOneYearDown(Dictionary<string, double?> historyParameters, string сomparePeriod)
        {
            if (historyParameters.Count < 2) return false;

            int сomparePeriodInt = int.Parse(сomparePeriod);

            if (!historyParameters.TryGetValue((сomparePeriodInt - 1).ToString(), out double? value0) || !value0.HasValue) return false;
            if (!historyParameters.TryGetValue(сomparePeriod, out double? value1) || !value1.HasValue) return false;

            if (value0 > value1) return true;

            return false;
        }

        /// <summary>
        /// Рост значения 2 года подряд
        /// </summary>
        public static bool IsTwoYearUp(Dictionary<string, double?> historyParameters, string сomparePeriod)
        {
            if (historyParameters.Count < 3) return false;

            int сomparePeriodInt = int.Parse(сomparePeriod);

            if (!historyParameters.TryGetValue((сomparePeriodInt - 2).ToString(), out double? value0) || !value0.HasValue) return false;
            if (!historyParameters.TryGetValue((сomparePeriodInt - 1).ToString(), out double? value1) || !value1.HasValue) return false;
            if (!historyParameters.TryGetValue(сomparePeriod, out double? value2) || !value2.HasValue) return false;

            if (value0 < value1 && value1 < value2) return true;

            return false;
        }

        /// <summary>
        /// Падение значения 2 года подряд
        /// </summary>
        public static bool IsTwoYearDown(Dictionary<string, double?> historyParameters, string сomparePeriod)
        {
            if (historyParameters.Count < 3) return false;

            int сomparePeriodInt = int.Parse(сomparePeriod);

            if (!historyParameters.TryGetValue((сomparePeriodInt - 2).ToString(), out double? value0) || !value0.HasValue) return false;
            if (!historyParameters.TryGetValue((сomparePeriodInt - 1).ToString(), out double? value1) || !value1.HasValue) return false;
            if (!historyParameters.TryGetValue(сomparePeriod, out double? value2) || !value2.HasValue) return false;

            if (value0 > value1 && value1 > value2) return true;

            return false;
        }
    }
}

