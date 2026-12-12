using Oid85.FinMarket.Analytics.Application.Interfaces.ApiClients;
using Oid85.FinMarket.Analytics.Application.Interfaces.Repositories;
using Oid85.FinMarket.Analytics.Application.Interfaces.Services;
using Oid85.FinMarket.Analytics.Common.KnownConstants;
using Oid85.FinMarket.Analytics.Core.Models;
using Oid85.FinMarket.Analytics.Core.Requests;
using Oid85.FinMarket.Analytics.Core.Responses;

namespace Oid85.FinMarket.Analytics.Application.Services
{
    /// <inheritdoc />
    public class InstrumentService(
        IInstrumentRepository instrumentRepository,
        IStorageApiClient storageApiClient)
        : IInstrumentService
    {
        /// <inheritdoc />
        public async Task<List<Instrument>> GetInstrumentListAsync()
        {
            var instruments = (await instrumentRepository.GetInstrumentsAsync()) ?? [];
            var storageInstruments = await GetStorageInstrumentAsync();
            var storageEmitents = await GetStorageEmitentsAsync();

            foreach (var instrument in instruments)
            {
                var storageInstrument = storageInstruments.Find(x => x.Ticker == instrument.Ticker);

                if (storageInstrument is not null)
                {
                    instrument.Currency = storageInstrument.Currency;
                    instrument.LastPrice = storageInstrument.LastPrice;
                    instrument.Lot = storageInstrument.Lot;
                    instrument.MaturityDate = storageInstrument.MaturityDate;
                    instrument.Nkd = storageInstrument.Nkd;
                    instrument.Nominal = storageInstrument.Nominal;                    
                    instrument.FloatingCouponFlag = storageInstrument.FloatingCouponFlag;

                    foreach (var emitent in storageEmitents)
                    {
                        var keyWords = emitent.KeyWord!.Split(';').ToList();

                        foreach (var keyWord in keyWords)
                            if (storageInstrument.Name.Contains(keyWord))
                            {
                                instrument.Rating = emitent.Rating;
                                instrument.EmitentName = emitent.Name;
                            }
                    }
                }
            }

            return instruments;
        }

        /// <inheritdoc />
        public async Task<GetAnalyticInstrumentListResponse> GetAnalyticInstrumentListAsync(GetAnalyticInstrumentListRequest request)
        {
            var instruments = (await instrumentRepository.GetInstrumentsAsync()) ?? [];

            var items = new List<GetAnalyticInstrumentListItemResponse>();

            foreach (var instrument in instruments)
                items.Add(new GetAnalyticInstrumentListItemResponse
                {
                    Id = instrument.Id,
                    Ticker = instrument.Ticker,
                    Name = instrument.Name,
                    IsSelected = instrument.IsSelected,
                    Type = instrument.Type
                });

            var response = new GetAnalyticInstrumentListResponse()
            {
                Instruments = [.. items.OrderBy(x => x.Ticker)]
            };

            return response;
        }

        /// <inheritdoc />
        public async Task<List<Instrument>> GetStorageInstrumentAsync() => 
            (await storageApiClient.GetInstrumentListAsync(new())).Result.Instruments
                .Select(x =>
                new Instrument
                {
                    Ticker = x.Ticker,
                    Name = x.Name,
                    Type = x.Type,
                    Nkd = x.Nkd,
                    LastPrice = x.LastPrice,
                    MaturityDate = x.MaturityDate,
                    Nominal = x.Nominal,
                    Currency = x.Currency,
                    Lot = x.Lot,
                    Rating = x.Rating,
                    FloatingCouponFlag = x.FloatingCouponFlag
                })
                .ToList();

        /// <inheritdoc />
        public async Task<List<Emitent>> GetStorageEmitentsAsync() =>
            (await storageApiClient.GetEmitentListAsync(new())).Result.Emitents
                .Select(x =>
                new Emitent
                {                    
                    Name = x.Name,
                    Alias = x.Alias,
                    Rating = x.Rating,
                    KeyWord = x.KeyWord
                })
                .ToList();

        /// <inheritdoc />
        public async Task SyncInstrumentListAsync()
        {
            var analyticInstruments = (await instrumentRepository.GetInstrumentsAsync()) ?? [];
            var storageInstruments = (await GetStorageInstrumentAsync()) ?? [];

            // Добавляем новые
            foreach (var storageInstrument in storageInstruments)
                if (!analyticInstruments.Select(x => x.Ticker).Contains(storageInstrument.Ticker))
                    await instrumentRepository.AddAsync(
                        new Instrument
                        {
                            Ticker = storageInstrument.Ticker,
                            Name = storageInstrument.Name,
                            Type = storageInstrument.Type
                        });

            // Удаляем неактуальные
            foreach (var analyticInstrument in analyticInstruments)
                if (!storageInstruments.Select(x => x.Ticker).Contains(analyticInstrument.Ticker))
                    await instrumentRepository.DeleteByTickerAsync(analyticInstrument.Ticker);
        }

        /// <inheritdoc />
        public async Task<GetSectorListResponse> GetSectorListAsync(GetSectorListRequest request)
        {
            var analyticInstruments = (await instrumentRepository.GetInstrumentsAsync()) ?? [];

            var sectors = analyticInstruments
                .Where(x => x.Type == KnownInstrumentTypes.Share)
                .Where(x => x.Sector != "-")
                .Where(x => !string.IsNullOrEmpty(x.Sector))
                .Select(x => x.Sector)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            return new GetSectorListResponse { Sectors = sectors };
        }

        /// <inheritdoc />
        public async Task<Dictionary<string, double>> GetInstrumentPricesAsync(List<string> tickers) =>
            (await storageApiClient.GetInstrumentPriceAsync(new() { Tickers = tickers }))
            .Result
            .Items
            .ToDictionary(k => k.Ticker, v => v.Price);
    }
}
