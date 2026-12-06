using Stackd.Domain.Entity;

namespace Stackd.Application.Common;

public interface IGuidResolver
{
    Task<int> GetIdAsync<TEntity>(Guid guid, CancellationToken ct = default) where TEntity : BaseEntity;
    Task<Guid> GetGuidAsync<TEntity>(int id, CancellationToken ct = default) where TEntity : BaseEntity;
}
