using System.Xml.Linq;
using Google.Protobuf.WellKnownTypes;
using Microsoft.EntityFrameworkCore;
using Oid85.FinMarket.Analytics.Application.Interfaces.Repositories;
using Oid85.FinMarket.Analytics.Core.Models;
using Oid85.FinMarket.Analytics.Infrastructure.Database.Entities;

namespace Oid85.FinMarket.Analytics.Infrastructure.Database.Repositories
{
    public class ShareLifePositionRepository(
        IDbContextFactory<FinMarketContext> contextFactory)
        : IShareLifePositionRepository
    {
        public async Task<List<LifePosition>> GetAsync()
        {
            await using var context = await contextFactory.CreateDbContextAsync();

            var entities = await context.ShareLifePositionEntities.ToListAsync();

            if (entities is null)
                return [];

            var models = entities
                .Select(x =>
                    new LifePosition
                    {
                        Id = x.Id,
                        Ticker = x.Ticker,
                        Name = x.Name,
                        Size = x.Size
                    })
                .OrderBy(x => x.Ticker)
                .ToList();

            return models;
        }

        public async Task AddAsync(List<LifePosition> models)
        {
            await using var context = await contextFactory.CreateDbContextAsync();

            var entities = models
                .Select(x =>
                new ShareLifePositionEntity
                {
                    Id = Guid.NewGuid(),
                    Ticker = x.Ticker,
                    Name = x.Name,
                    Size = x.Size
                })
                .ToList();

            await context.AddRangeAsync(entities);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync()
        {
            await using var context = await contextFactory.CreateDbContextAsync();

            await context.ShareLifePositionEntities.ExecuteDeleteAsync();
            await context.SaveChangesAsync();
        }

        public async Task UpdateSizeAsync(string ticker, int size)
        {
            await using var context = await contextFactory.CreateDbContextAsync();

            await context.ShareLifePositionEntities
                .Where(x => x.Ticker == ticker)
                .ExecuteUpdateAsync(x => x
                        .SetProperty(entity => entity.Size, size));

            await context.SaveChangesAsync();
        }
    }
}
