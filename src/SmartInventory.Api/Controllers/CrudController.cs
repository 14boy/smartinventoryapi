using Microsoft.AspNetCore.Mvc;
using SmartInventory.Application.Interfaces;
using SmartInventory.Domain.Models;

namespace SmartInventory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class CrudController<TEntity, TView>(IRepository<TEntity> repository) : ControllerBase
    where TEntity : BaseEntity
{
    protected readonly IRepository<TEntity> Repository = repository;

    [HttpGet]
    public virtual async Task<ActionResult<IReadOnlyList<TEntity>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await Repository.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public virtual async Task<ActionResult<TEntity>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var entity = await Repository.GetByIdAsync(id, cancellationToken);
        return entity is null ? NotFound() : Ok(entity);
    }

    [HttpPost]
    public virtual async Task<ActionResult<TEntity>> Create(TView view, CancellationToken cancellationToken)
    {
        var entity = MapToEntity(view);
        var created = await Repository.AddAsync(entity, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public virtual async Task<ActionResult<TEntity>> Update(Guid id, TView view, CancellationToken cancellationToken)
    {
        var updated = await Repository.UpdateAsync(id, MapToEntity(view), cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public virtual async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        return await Repository.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
    }

    protected abstract TEntity MapToEntity(TView view);
}
