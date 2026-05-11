using Microsoft.EntityFrameworkCore;
using TaskTracker.Application.Abstractions;
using TaskTracker.Application.Pagination;
using TaskTracker.Domain.Tasks;
using TaskTracker.Infrastructure.Persistence;

namespace TaskTracker.Infrastructure.Repositories;

internal sealed class TaskRepository(AppDbContext db) : ITaskRepository
{
    public Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<PagedResult<TaskItem>> ListAsync(
        TaskItemStatus? status,
        PageRequest page,
        CancellationToken ct)
    {
        IQueryable<TaskItem> query = db.Tasks.AsNoTracking();

        if (status is { } s)
            query = query.Where(t => t.Status == s);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip(page.Skip)
            .Take(page.SafePageSize)
            .ToListAsync(ct);

        return new PagedResult<TaskItem>(items, page.SafePage, page.SafePageSize, total);
    }

    public void Add(TaskItem task) => db.Tasks.Add(task);
    public void Remove(TaskItem task) => db.Tasks.Remove(task);
}
