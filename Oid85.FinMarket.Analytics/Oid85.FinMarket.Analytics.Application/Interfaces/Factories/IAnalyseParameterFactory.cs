using Oid85.FinMarket.Analytics.Core.Models;

namespace Oid85.FinMarket.Analytics.Application.Interfaces.Factories
{
    public interface IAnalyseParameterFactory
    {
        Task<DisplayScoreParameter<double?>?> CreateMarketCapAsync(string ticker, string period);
        Task<DisplayScoreParameter<double?>?> CreatePeAsync(string ticker, string period);
        Task<DisplayScoreParameter<double?>?> CreatePbvAsync(string ticker, string period);
        Task<DisplayScoreParameter<double?>?> CreateRevenueAsync(string ticker, string period);
        Task<DisplayScoreParameter<double?>?> CreateNetProfitAsync(string ticker, string period);
        Task<DisplayScoreParameter<double?>?> CreateFcfAsync(string ticker, string period);
        Task<DisplayScoreParameter<double?>?> CreateEpsAsync(string ticker, string period);
        Task<DisplayScoreParameter<double?>?> CreateNetDebtAsync(string ticker, string period);
        Task<DisplayScoreParameter<double?>?> CreateRoaAsync(string ticker, string period);
        Task<DisplayScoreParameter<double?>?> CreateRoeAsync(string ticker, string period);
        Task<DisplayScoreParameter<double?>?> CreateEvEbitdaAsync(string ticker, string period);
        Task<DisplayScoreParameter<double?>?> CreateNetDebtEbitdaAsync(string ticker, string period);
        Task<DisplayScoreParameter<double?>?> CreateDebtRatioAsync(string ticker, string period);
        Task<DisplayScoreParameter<double?>?> CreateDebtEquityAsync(string ticker, string period);
        Task<DisplayScoreParameter<double?>?> CreateEbitdaRevenueAsync(string ticker, string period);
        Task<DisplayScoreParameter<double?>?> CreateOwnCapitalNumberSharesAsync(string ticker, string period);
        Task<DisplayScoreParameter<double?>?> CreateDividendYieldAsync(string ticker, string period);
        Task<DisplayScoreParameter<double?>?> CreateDeltaMinMaxAsync(string ticker, string period);
        Task<DisplayScoreParameter<bool?>?> CreateDividendAristocratAsync(string ticker);
    }
}
