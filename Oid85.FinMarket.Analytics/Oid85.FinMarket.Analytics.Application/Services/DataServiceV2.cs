using Newtonsoft.Json.Linq;
using Oid85.FinMarket.Analytics.Application.Helpers;
using Oid85.FinMarket.Analytics.Application.Interfaces.ApiClients;
using Oid85.FinMarket.Analytics.Application.Interfaces.Repositories;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Common.KnownConstants;
using Oid85.FinMarket.Analytics.Common.Utils;
using Oid85.FinMarket.Analytics.Core.Models;

namespace Oid85.FinMarket.Analytics.Application.Services
{
    public class DataServiceV2(
        IStorageApiClient storageApiClient,
        IInstrumentService instrumentService,
        IParameterRepository parameterRepository) 
        : IDataServiceV2
    {
        private Dictionary<string, Instrument>? _instrumentData = null;
        private Dictionary<string, List<Candle>>? _candleData = null;
        private Dictionary<string, List<Candle>>? _weekCandleData = null;
        private Dictionary<string, List<DateValue<double>>>? _ultimateSmootherData = null;
        private Dictionary<string, List<DateValue<double>>>? _weekUltimateSmootherData = null;
        private Dictionary<string, double>? _weekUltimateSmootherDeltaData = null;
        private Dictionary<string, List<DateValue<double>>>? _smaData = null;
        private Dictionary<string, double>? _momentumData = null;

        public async Task<Dictionary<string, Instrument>> GetInstrumentDataAsync()
        {
            if (_instrumentData is not null)
                return _instrumentData;

            _instrumentData = (await instrumentService.GetInstrumentListAsync() ?? [])
                .ToDictionary(k => k.Ticker, v => v);

            return _instrumentData;
        }

        public async Task<Dictionary<string, List<Candle>>> GetCandleDataAsync(List<string> tickers)
        {
            if (_candleData is not null)
                return _candleData;

            _candleData = [];

            foreach (var ticker in tickers.Distinct()) 
                _candleData.Add(ticker, await GetCandlesByTickerAsync(ticker));

            return _candleData;
        }

        public async Task<Dictionary<string, List<Candle>>> GetWeekCandleDataAsync(List<string> tickers)
        {
            if (_weekCandleData is not null)
                return _weekCandleData;

            _weekCandleData = [];

            var candleData = await GetCandleDataAsync(tickers);

            foreach (var ticker in tickers.Distinct())
                _weekCandleData.Add(ticker, GetWeekCandles(candleData[ticker]));

            return _weekCandleData;
        }

        public async Task<Dictionary<string, List<DateValue<double>>>> GetUltimateSmootherDataAsync(List<string> tickers, int period)
        {
            if (_ultimateSmootherData is not null)
                return _ultimateSmootherData;

            _ultimateSmootherData = [];

            var candleData = await GetCandleDataAsync(tickers);

            foreach (var ticker in tickers.Distinct())
                _ultimateSmootherData.Add(ticker, GetUltimateSmootherValues(candleData[ticker], period));

            return _ultimateSmootherData;
        }

        public async Task<Dictionary<string, List<DateValue<double>>>> GetWeekUltimateSmootherDataAsync(List<string> tickers, int period)
        {
            if (_weekUltimateSmootherData is not null)
                return _weekUltimateSmootherData;

            _weekUltimateSmootherData = [];

            var candleData = await GetWeekCandleDataAsync(tickers);

            foreach (var ticker in tickers.Distinct())
                _weekUltimateSmootherData.Add(ticker, GetUltimateSmootherValues(candleData[ticker], period));

            return _weekUltimateSmootherData;
        }

        public async Task<Dictionary<string, double>> GetWeekUltimateSmootherDeltaDataAsync(List<string> tickers, int period)
        {
            if (_weekUltimateSmootherDeltaData is not null)
                return _weekUltimateSmootherDeltaData;

            _weekUltimateSmootherDeltaData = [];

            var weekUltimateSmootherData = await GetWeekUltimateSmootherDataAsync(tickers, period);

            foreach (var ticker in tickers.Distinct())
            {
                if (!weekUltimateSmootherData.ContainsKey(ticker))
                {
                    _weekUltimateSmootherDeltaData.Add(ticker, 0.0);
                    continue;
                }

                var values = weekUltimateSmootherData[ticker].Select(x => x.Value).ToList();

                if (values.Count < 2)
                {
                    _weekUltimateSmootherDeltaData.Add(ticker, 0.0);
                    continue;
                }

                var deltaPercent = (values[^1] - values[^2]) / values[^2] * 100.0;

                _weekUltimateSmootherDeltaData.Add(ticker, deltaPercent);
            }

            return _weekUltimateSmootherDeltaData;
        }

        public async Task<Dictionary<string, List<DateValue<double>>>> GetSmaDataAsync(List<string> tickers, int period)
        {
            if (_smaData is not null)
                return _smaData;

            _smaData = [];

            var candleData = await GetCandleDataAsync(tickers);

            foreach (var ticker in tickers.Distinct())
                _smaData.Add(ticker, GetSmaValues(candleData[ticker], period));

            return _smaData;
        }

        public async Task<Dictionary<string, double>> GetMomentumDataAsync(List<string> tickers, int period)
        {
            if (_momentumData is not null)
                return _momentumData;

            _momentumData = [];

            var candleData = await GetCandleDataAsync(tickers);

            var from = DateOnly.FromDateTime(DateTime.Today.AddDays(-1 * period));
            var to = DateOnly.FromDateTime(DateTime.Today);

            foreach (var ticker in tickers.Distinct())
            {
                if (!candleData.ContainsKey(ticker))
                {
                    _momentumData.Add(ticker, 0.0);
                    continue;
                }

                var candles = candleData[ticker].Where(x => x.Date >= from && x.Date <= to).ToList();

                if (candles.Count < 2)
                {
                    _momentumData.Add(ticker, 0.0);
                    continue;
                }

                var deltaPercent = (candles[^1].Close - candles[0].Close) / candles[0].Close * 100.0;

                _momentumData.Add(ticker, deltaPercent);
            }

            return _momentumData;
        }

        public async Task<Dictionary<string, FundamentalCompanyData>> GetFundamentalDataAsync(List<string> tickers)
        {
            string calculateRatioPeriod = await parameterRepository.GetParameterValueAsync(KnownParameters.CalculateRatioPeriod) ?? DateTime.Today.Year.ToString();
            List<string> periods = [.. (await parameterRepository.GetParameterValueAsync(KnownParameters.Periods))!.Split(';').OrderBy(x => x)];

            var fundamentalParameterSet =
                (await storageApiClient.GetFundamentalParameterListAsync(new() { Periods = [.. periods, string.Empty] })).Result.FundamentalParameters
                .Select(x => new FundamentalParameter { Period = x.Period, Ticker = x.Ticker, Type = x.Type, Value = x.Value })
                .ToHashSet();

            var fundamentalData = tickers.ToDictionary(k => k, v => new FundamentalCompanyData { Ticker = v });
            var instrumentData = await GetInstrumentDataAsync();
            var candleData = await GetCandleDataAsync(tickers);

            foreach (var ticker in tickers)
            {
                instrumentData.TryGetValue(ticker, out var instrument);
                candleData.TryGetValue(ticker, out var candles);

                var fundamentalParameterTickerSet = fundamentalParameterSet.Where(x => x.Ticker == ticker).ToHashSet();

                var fundamentalCompanyData = new FundamentalCompanyData
                {
                    Ticker = ticker,
                    CompanyName = instrument?.Name ?? string.Empty,
                    Sector = instrument?.Sector ?? string.Empty,
                    Price = candles is null || candles.Count == 0 ? null : candles[^1].Close
                };

                fundamentalCompanyData.Parameters.TryAdd(KnownFundamentalParameterTypes.NetProfit, FundamentalNetProfitHelper.Create(fundamentalParameterTickerSet, periods, calculateRatioPeriod));

                double maxScore = 0.0;

                fundamentalCompanyData.Score += fundamentalCompanyData.Parameters[KnownFundamentalParameterTypes.NetProfit]!.Score; maxScore += 1.0;

                fundamentalCompanyData.Score = fundamentalCompanyData.Score / maxScore * 10.0;

                fundamentalCompanyData.ColorFill = fundamentalCompanyData.Score switch
                {
                    > 10.0 / 3.0 * 2.0 => KnownColors.LightGreen,
                    > 10.0 / 3.0 * 1.0 => KnownColors.LightYellow,
                    _ => KnownColors.LightRed
                };

                fundamentalData[ticker] = fundamentalCompanyData;
            }

            return fundamentalData;
        }

        private async Task<List<Candle>> GetCandlesByTickerAsync(string ticker)
        {
            var from = DateOnly.FromDateTime(DateTime.Today.AddYears(-10));
            var to = DateOnly.FromDateTime(DateTime.Today);

            var response = await storageApiClient.GetCandleListAsync(
                new()
                {
                    From = from,
                    To = to,
                    Ticker = ticker
                });

            var candles =  response.Result.Candles
                .Select(x =>
                new Candle
                {
                    Open = x.Open,
                    Close = x.Close,
                    Low = x.Low,
                    High = x.High,
                    Volume = x.Volume,
                    Date = x.Date
                })
                .OrderBy(x => x.Date)
                .ToList();

            return candles;
        }

        private static List<Candle> GetWeekCandles(List<Candle> candles)
        {
            if (candles is []) return [];
            if (candles.Count < 7) return [];

            var from = candles.First().Date;
            var to = candles.Last().Date;

            var weeks = DateUtils.GetWeeks(from, to).Where(x => x.WeekEndDate <= DateOnly.FromDateTime(DateTime.Today));

            var weekCandles = new List<Candle>();

            foreach (var week in weeks)
            {
                var dailyCandles = candles
                    .Where(x => x.Date >= week.WeekStartDate && x.Date <= week.WeekEndDate)
                    .OrderBy(x => x.Date)
                    .ToList();

                if (dailyCandles is []) continue;

                weekCandles.Add(
                    new Candle
                    {
                        Open = dailyCandles.First().Open,
                        Close = dailyCandles.Last().Close,
                        High = dailyCandles.MaxBy(x => x.High)!.High,
                        Low = dailyCandles.MinBy(x => x.Low)!.Low,
                        Volume = dailyCandles.Sum(x => x.Volume),
                        Date = week.WeekStartDate
                    });
            }

            return weekCandles;
        }

        private static List<DateValue<double>> GetUltimateSmootherValues(List<Candle> candles, int period)
        {
            // Ultimate Smoother function based on John Ehlers' formula
            double coeff = Math.Sqrt(2.0);
            double step = 2.0 * Math.PI / period;
            double a1 = Math.Exp(-1.0 * coeff * Math.PI / period);
            double b1 = 2.0 * a1 * Math.Cos(coeff * step / period);
            double c2 = b1;
            double c3 = -1.0 * a1 * a1;
            double c1 = (1 + c2 - c3) / 4.0;

            var result = new List<DateValue<double>>();

            for (int i = 0; i < candles.Count; i++)
                if (i < 3)
                    result.Add(
                        new DateValue<double>
                        {
                            Date = candles[i].Date,
                            Value = candles[i].Close
                        });

                else
                    result.Add(
                        new DateValue<double>
                        {
                            Date = candles[i].Date,
                            Value = (1 - c1) * candles[i].Close +
                                    (2 * c1 - c2) * candles[i - 1].Close -
                                    (c1 + c3) * candles[i - 2].Close +
                                    c2 * result[i - 1].Value +
                                    c3 * result[i - 2].Value
                        });

            return result;
        }

        public static List<DateValue<double>> GetSmaValues(List<Candle> candles, int period) =>
            [.. candles.Select((_, i) => i - period < 0
                ? new DateValue<double>() { Date = candles[i].Date, Value = 0.0 }
                : new DateValue<double>() { Date = candles[i].Date, Value = candles.Skip(i - period + 1).Take(period).Average(x => x.Close) }
            )];
    }
}
