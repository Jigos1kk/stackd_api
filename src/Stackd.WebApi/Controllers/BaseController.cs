using Microsoft.AspNetCore.Mvc;
using Stackd.Application.Common;
using Stackd.Domain.Entity;

namespace Stackd.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class BaseController<TEntity, TResponse, TCreateRequest, TUpdateRequest> : ControllerBase
    where TEntity : BaseEntity
{
    protected readonly IBaseService<TEntity> Service;

    protected BaseController(IBaseService<TEntity> service) => Service = service;

    protected abstract TResponse MapToResponse(TEntity entity);
    protected abstract TEntity MapToEntity(TCreateRequest request);
    protected abstract void ApplyUpdate(TEntity entity, TUpdateRequest request);

    [HttpGet]
    public virtual async Task<ActionResult<IReadOnlyList<TResponse>>> GetAll(CancellationToken ct)
        => Ok((await Service.GetAllAsync(ct)).Select(MapToResponse).ToList());

    [HttpGet("paged")]
    public virtual async Task<ActionResult<PagedResult<TResponse>>> GetPaged(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var paged = await Service.GetPagedAsync(page, pageSize, ct);
        return Ok(new PagedResult<TResponse>(paged.Items.Select(MapToResponse).ToList(), paged.TotalCount, paged.Page, paged.PageSize));
    }

    [HttpGet("guid/{guid:guid}")]
    public virtual async Task<ActionResult<TResponse>> GetByGuid(Guid guid, CancellationToken ct)
    {
        var entity = await Service.GetByGuidAsync(guid, ct)
            ?? throw new NotFoundException(typeof(TEntity).Name, guid);
        return Ok(MapToResponse(entity));
    }

    [HttpPost]
    public virtual async Task<ActionResult<TResponse>> Create([FromBody] TCreateRequest request, CancellationToken ct)
    {
        var created = await Service.CreateAsync(MapToEntity(request), ct);
        return CreatedAtAction(nameof(GetByGuid), new { guid = created.Guid }, MapToResponse(created));
    }

    [HttpPut("guid/{guid:guid}")]
    public virtual async Task<ActionResult<TResponse>> Update(Guid guid, [FromBody] TUpdateRequest request, CancellationToken ct)
    {
        var entity = await Service.GetByGuidAsync(guid, ct)
            ?? throw new NotFoundException(typeof(TEntity).Name, guid);
        ApplyUpdate(entity, request);
        return Ok(MapToResponse(await Service.UpdateAsync(entity, ct)));
    }

    [HttpDelete("guid/{guid:guid}")]
    public virtual async Task<IActionResult> Delete(Guid guid, CancellationToken ct)
    {
        if (!await Service.DeleteByGuidAsync(guid, ct))
            throw new NotFoundException(typeof(TEntity).Name, guid);
        return NoContent();
    }
}
