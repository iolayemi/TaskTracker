using TaskTracker.Application.Abstractions;
using TaskTracker.Application.Pagination;
using TaskTracker.Application.Tasks.Dtos;
using TaskTracker.Domain.Common;
using TaskTracker.Domain.Tasks;

namespace TaskTracker.Application.Tasks.Queries;

public sealed class GetTasksHandler(ITaskRepository repository)
{
    public async Task<Result<PagedResult<TaskItemDto>>> HandleAsync(
        TaskItemStatus? status,
        PageRequest page,
        CancellationToken ct)
    {
        var pageResult = await repository.ListAsync(status, page, ct);

        var dto = new PagedResult<TaskItemDto>(
            pageResult.Items.Select(TaskItemDto.FromEntity).ToList(),
            pageResult.Page,
            pageResult.PageSize,
            pageResult.TotalCount);

        return dto;
    }
}
