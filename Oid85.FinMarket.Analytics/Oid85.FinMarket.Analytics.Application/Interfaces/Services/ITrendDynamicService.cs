using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Interfaces.Services
{
    /// <summary>
    /// Сервис TrendDynamic
    /// </summary>
    public interface ITrendDynamicService
    {
        /// <summary>
        /// Динамика трендов
        /// </summary>
        Task<TrendDynamicResponse> GetTrendDynamicAsync(TrendDynamicRequest request);
    }
}
