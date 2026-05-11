namespace TaskTracker.Application.Abstractions;

/// <summary>
/// Transactional boundary. Handlers call <see cref="SaveChangesAsync"/> after
/// mutating aggregates via <see cref="ITaskRepository"/>.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct);
}
