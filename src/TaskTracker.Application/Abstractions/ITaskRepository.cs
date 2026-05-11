using TaskTracker.Application.Pagination;
using TaskTracker.Domain.Tasks;

namespace TaskTracker.Application.Abstractions;

/// <summary>
/// Persistence seam for the Task aggregate..
/// </summary>
public interface ITaskRepository
{
    Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken ct);

    Task<PagedResult<TaskItem>> ListAsync(
        TaskItemStatus? status,
        PageRequest page,
        CancellationToken ct);

    void Add(TaskItem task);
    void Remove(TaskItem task);
}
