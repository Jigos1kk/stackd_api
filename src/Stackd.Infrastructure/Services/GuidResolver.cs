using Microsoft.EntityFrameworkCore;
using Stackd.Application.Common;
using Stackd.Domain.Entity;
using Stackd.Infrastructure.Persistence;

namespace Stackd.Infrastructure.Services;

public sealed class GuidResolver(AppDbContext context) : IGuidResolver
{
    public async Task<int> GetIdAsync<TEntity>(Guid guid, CancellationToken ct = default) where TEntity : BaseEntity
    {
        var id = await context.Set<TEntity>()
            .AsNoTracking()
            .Where(e => e.Guid == guid)
            .Select(e => (int?)e.Id)
            .FirstOrDefaultAsync(ct);

        return id ?? throw new NotFoundException(typeof(TEntity).Name, guid);
    }

    public async Task<Guid> GetGuidAsync<TEntity>(int id, CancellationToken ct = default) where TEntity : BaseEntity
    {
        var guid = await context.Set<TEntity>()
            .AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => (Guid?)e.Guid)
            .FirstOrDefaultAsync(ct);

        return guid ?? throw new NotFoundException(typeof(TEntity).Name, id);
    }
}
