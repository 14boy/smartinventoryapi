using System.Collections.Concurrent;
using SmartInventory.Application.Interfaces;
using SmartInventory.Domain.Models;

namespace SmartInventory.Infrastructure.Repositories;

public sealed class InMemoryRepository<T> : IRepository<T> where T : BaseEntity
{
    private readonly ConcurrentDictionary<Guid, T> _items = [];

    public Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<T> result = [.. _items.Values.Where(item => !item.IsDeleted).OrderByDescending(item => item.CreatedAt)];
        return Task.FromResult(result);
    }

    public Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _items.TryGetValue(id, out var item);
        return Task.FromResult(item is { IsDeleted: false } ? item : null);
    }

    public Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        entity.CreatedAt = DateTimeOffset.UtcNow;
        _items[entity.Id] = entity;
        return Task.FromResult(entity);
    }

    public Task<T?> UpdateAsync(Guid id, T entity, CancellationToken cancellationToken = default)
    {
        if (!_items.TryGetValue(id, out var existing) || existing.IsDeleted)
        {
            return Task.FromResult<T?>(null);
        }

        entity.Id = id;
        entity.CreatedAt = existing.CreatedAt;
        entity.UpdatedAt = DateTimeOffset.UtcNow;
        _items[id] = entity;
        return Task.FromResult<T?>(entity);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (!_items.TryGetValue(id, out var existing) || existing.IsDeleted)
        {
            return Task.FromResult(false);
        }

        existing.IsDeleted = true;
        existing.UpdatedAt = DateTimeOffset.UtcNow;
        return Task.FromResult(true);
    }
}
