using TaskTracker.Application.Abstractions;
using TaskTracker.Application.Tasks.Dtos;
using TaskTracker.Domain.Common;
using TaskTracker.Domain.Tasks;

namespace TaskTracker.Application.Tasks.Commands;

public sealed class UpdateTaskHandler(ITaskRepository repository, IUnitOfWork uow)
{
    public async Task<Result<TaskItemDto>> HandleAsync(
        Guid id,
        UpdateTaskRequest request,
        CancellationToken ct)
    {
        var task = await repository.GetByIdAsync(id, ct);
        if (task is null)
            return Result<TaskItemDto>.Failure(TaskErrors.NotFound(id));

        var update = task.Update(request.Title, request.Description, request.DueDate);
        if (update.IsFailure)
            return Result<TaskItemDto>.Failure(update.Error!.Value);

        var transition = task.TransitionTo(request.Status);
        if (transition.IsFailure)
            return Result<TaskItemDto>.Failure(transition.Error!.Value);

        await uow.SaveChangesAsync(ct);
        return TaskItemDto.FromEntity(task);
    }
}
