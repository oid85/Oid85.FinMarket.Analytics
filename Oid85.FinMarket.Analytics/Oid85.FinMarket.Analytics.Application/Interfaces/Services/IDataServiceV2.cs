using Oid85.FinMarket.Analytics.Core.Models;

namespace Oid85.FinMarket.Analytics.Application.Interfaces.Services
{
    public interface IDataServiceV2
    {
        Task<Dictionary<string, Instrument>> GetInstrumentDataAsync();
        Task<Dictionary<string, List<Candle>>> GetCandleDataAsync(List<string> tickers);
        Task<Dictionary<string, List<Candle>>> GetWeekCandleDataAsync(List<string> tickers);
        Task<Dictionary<string, List<DateValue<double>>>> GetUltimateSmootherDataAsync(List<string> tickers, int period);        
        Task<Dictionary<string, List<DateValue<double>>>> GetWeekUltimateSmootherDataAsync(List<string> tickers, int period);
        Task<Dictionary<string, double>> GetWeekUltimateSmootherDeltaDataAsync(List<string> tickers, int period);
        Task<Dictionary<string, List<DateValue<double>>>> GetSmaDataAsync(List<string> tickers, int period);		
        Task<Dictionary<string, double>> GetMomentumDataAsync(List<string> tickers, int period);
        Task<Dictionary<string, FundamentalCompanyData>> GetFundamentalDataAsync(List<string> tickers);
    }
}
