using Microsoft.EntityFrameworkCore;
using Stackd.Application.Common;
using Stackd.Domain.Entity;
using Stackd.Infrastructure.Persistence;

namespace Stackd.Infrastructure.Services;

// Универсальная CRUD-реализация поверх AppDbContext для сущностей, наследующих BaseEntity.
// Регистрация open-generic в DI позволяет новым сущностям получать сервис без правки конфигурации.
public class BaseService<TEntity> : IBaseService<TEntity> where TEntity : BaseEntity
{
    protected readonly AppDbContext Context;
    protected readonly DbSet<TEntity> DbSet;

    public BaseService(AppDbContext context)
    {
        Context = context;
        DbSet = context.Set<TEntity>();
    }

    protected virtual IQueryable<TEntity> ReadQuery
    {
        get
        {
            IQueryable<TEntity> query = DbSet.AsNoTrackingWithIdentityResolution();
            if (typeof(TEntity) == typeof(WorkflowStatus) || typeof(TEntity) == typeof(WorkflowTransition))
                query = query.Include(nameof(WorkflowStatus.Workspace)).Include(nameof(WorkflowStatus.Scheme));
            if (typeof(TEntity) == typeof(WorkflowTransition))
                query = query.Include(nameof(WorkflowTransition.FromStatus)).Include(nameof(WorkflowTransition.ToStatus));
            return query;
        }
    }

    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
        => await ReadQuery.OrderBy(e => e.Id).ToListAsync(ct);

    public virtual async Task<PagedResult<TEntity>> GetPagedAsync(int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var totalCount = await DbSet.CountAsync(ct);
        var items = await ReadQuery
            .OrderBy(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<TEntity>(items, totalCount, page, pageSize);
    }

    public virtual async Task<TEntity?> GetByGuidAsync(Guid guid, CancellationToken ct = default)
        => await ReadQuery.FirstOrDefaultAsync(e => e.Guid == guid, ct);

    public virtual async Task<TEntity> CreateAsync(TEntity entity, CancellationToken ct = default)
    {
        await DbSet.AddAsync(entity, ct);
        await Context.SaveChangesAsync(ct);
        return (await GetByGuidAsync(entity.Guid, ct))!;
    }

    public virtual async Task<TEntity> UpdateAsync(TEntity entity, CancellationToken ct = default)
    {
        entity.Touch();
        // Обновляется только сама запись, а не загруженные для ответа справочники.
        Context.Entry(entity).State = EntityState.Modified;
        await Context.SaveChangesAsync(ct);
        return (await GetByGuidAsync(entity.Guid, ct))!;
    }

    public virtual async Task<bool> DeleteByGuidAsync(Guid guid, CancellationToken ct = default)
    {
        var entity = await DbSet.FirstOrDefaultAsync(e => e.Guid == guid, ct);
        if (entity is null)
            return false;

        DbSet.Remove(entity);
        await Context.SaveChangesAsync(ct);
        return true;
    }

    public virtual async Task<bool> ExistsByGuidAsync(Guid guid, CancellationToken ct = default)
        => await DbSet.AnyAsync(e => e.Guid == guid, ct);
}
