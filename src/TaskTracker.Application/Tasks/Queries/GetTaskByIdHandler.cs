using TaskTracker.Application.Abstractions;
using TaskTracker.Application.Tasks.Dtos;
using TaskTracker.Domain.Common;
using TaskTracker.Domain.Tasks;

namespace TaskTracker.Application.Tasks.Queries;

public sealed class GetTaskByIdHandler(ITaskRepository repository)
{
    public async Task<Result<TaskItemDto>> HandleAsync(Guid id, CancellationToken ct)
    {
        var task = await repository.GetByIdAsync(id, ct);
        return task is null
            ? Result<TaskItemDto>.Failure(TaskErrors.NotFound(id))
            : TaskItemDto.FromEntity(task);
    }
}
