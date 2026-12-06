using Stackd.Domain.Entity;

namespace Stackd.Application.Common;

// Универсальный CRUD-контракт поверх сущностей, наследующих BaseEntity.
// Реализуется в слое Infrastructure (BaseService<T>) поверх AppDbContext.
public interface IBaseService<TEntity> where TEntity : BaseEntity
{
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default);
    Task<PagedResult<TEntity>> GetPagedAsync(int page, int pageSize, CancellationToken ct = default);
    Task<TEntity?> GetByGuidAsync(Guid guid, CancellationToken ct = default);
    Task<TEntity> CreateAsync(TEntity entity, CancellationToken ct = default);
    Task<TEntity> UpdateAsync(TEntity entity, CancellationToken ct = default);
    Task<bool> DeleteByGuidAsync(Guid guid, CancellationToken ct = default);
    Task<bool> ExistsByGuidAsync(Guid guid, CancellationToken ct = default);
}
