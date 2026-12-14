using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Interfaces.Services
{
    /// <summary>
    /// Сервис фундаментальных параметров
    /// </summary>
    public interface IFundamentalService
    {
        /// <summary>
        /// Создание/изменение фундаментального параметра
        /// </summary>
        Task<CreateOrUpdateAnalyticFundamentalParameterResponse> CreateOrUpdateFundamentalParameterAsync(CreateOrUpdateAnalyticFundamentalParameterRequest request);

        /// <summary>
        /// Удаление фундаментального параметра
        /// </summary>
        Task<DeleteAnalyticFundamentalParameterResponse> DeleteFundamentalParameterAsync(DeleteAnalyticFundamentalParameterRequest request);

        /// <summary>
        /// Получить список фундаментальных параметров
        /// </summary>
        Task<AnalyticFundamentalParameterListResponse> GetFundamentalParameterListAsync(AnalyticFundamentalParameterListRequest request);

        /// <summary>
        /// Получить фундаментальные параметры по сектору
        /// </summary>
        Task<FundamentalBySectorResponse> GetFundamentalBySectorAsync(FundamentalBySectorRequest request);

        /// <summary>
        /// Получить фундаментальные параметры по компании
        /// </summary>
        Task<FundamentalByCompanyResponse> GetFundamentalByCompanyAsync(FundamentalByCompanyRequest request);

        /// <summary>
        /// Получить рейтинг по фундаментальным данным
        /// </summary>
        Task<FundamentalRatingListResponse> GetFundamentalRatingListAsync(FundamentalRatingListRequest request);

        /// <summary>
        /// Получить рейтинг по фундаментальным данным
        /// </summary>
        Task<FundamentalRatingShortListResponse> GetFundamentalRatingShortListAsync(FundamentalRatingShortListRequest request);

        /// <summary>
        /// Получить данные по дивидендам
        /// </summary>
        Task<DividendListResponse> GetDividendListAsync(DividendListRequest request);
    }
}
