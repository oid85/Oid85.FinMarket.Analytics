using Oid85.FinMarket.Analytics.Core.Models;

namespace Oid85.FinMarket.Analytics.Application.Interfaces.Services
{
    /// <summary>
    /// Сервис данных
    /// </summary>
    public interface IDataService
    {
        /// <summary>
        /// Получить данные по свечам
        /// </summary>
        Task<Dictionary<string, List<Candle>>> GetCandleDataAsync(List<string> tickers);

        /// <summary>
        /// Получить данные по индикатору Ultimate Smoother
        /// </summary>
        Task<Dictionary<string, List<DateValue<double>>>> GetUltimateSmootherDataAsync(List<string> tickers);

        /// <summary>
        /// Получить данные для диаграммы временного ряда
        /// </summary>
        Task<Dictionary<string, List<DateValue<double>>>> GetClosePriceDataAsync(List<string> tickers);

        /// <summary>
        /// Получить данные по изменению относительно индекса полной доходности MCFTR
        /// </summary>
        Task<Dictionary<string, double>> GetBenchmarkChangeDataAsync(List<string> tickers);

        /// <summary>
        /// Получить долю в индексе IMOEX
        /// </summary>
        Task<Dictionary<string, double?>> GetMoexIndexShareDataAsync(List<string> tickers);

        /// <summary>
        /// Получить метрики по фундаментальным данным
        /// </summary>
        Task<Dictionary<string, List<FundamentalMetric>>> GetFundamentalMetricDataAsync(List<string> tickers);

        /// <summary>
        /// Получить данные по див. политике, драйверам роста, рискам
        /// </summary>
        Task<Dictionary<string, (string? DividendPolyticInfo, string? GrowthDriverInfo, string? RiskInfo, string? Concept)>> GetExtDataAsync(List<string> tickers);

        /// <summary>
        /// Получить флаг заполненности данных по фундаменталу
        /// </summary>
        Task<Dictionary<string, bool>> GetFillFundamentalDataAsync(List<string> tickers);

        /// <summary>
        /// Получить актуальный отчет
        /// </summary>
        Task<Dictionary<string, string>> GetReportDataAsync(List<string> tickers);

        /// <summary>
        /// Получить контекст
        /// </summary>
        Task<AnalyseDataContext> GetAnalyseDataContextAsync();
    }
}
