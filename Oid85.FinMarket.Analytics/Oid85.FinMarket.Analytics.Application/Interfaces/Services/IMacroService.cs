using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Interfaces.Services
{
    /// <summary>
    /// Сервис макроэкономических параметров
    /// </summary>
    public interface IMacroService
    {
        /// <summary>
        /// Создание/изменение макроэкономического параметра
        /// </summary>
        Task<CreateOrUpdateAnalyticMacroParameterResponse> CreateOrUpdateAnalyticMacroParameterAsync(CreateOrUpdateAnalyticMacroParameterRequest request);        

        /// <summary>
        /// Получить список макроэкономических параметров
        /// </summary>
        Task<AnalyticMacroParameterListResponse> GetAnalyticMacroParameterListAsync(AnalyticMacroParameterListRequest request);

        /// <summary>
        /// Получить диаграммы макроэкономических параметров
        /// </summary>
        Task<AnalyticMacroParameterDiagramResponse> GetAnalyticMacroParameterDiagramAsync(AnalyticMacroParameterDiagramRequest request);
    }
}
