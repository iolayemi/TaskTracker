using TaskTracker.Application.Abstractions;
using TaskTracker.Application.Tasks.Dtos;
using TaskTracker.Domain.Common;
using TaskTracker.Domain.Tasks;

namespace TaskTracker.Application.Tasks.Commands;

public sealed class CreateTaskHandler(ITaskRepository repository, IUnitOfWork uow)
{
    public async Task<Result<TaskItemDto>> HandleAsync(CreateTaskRequest request, CancellationToken ct)
    {
        var creation = TaskItem.Create(request.Title, request.Description, request.DueDate);
        if (creation.IsFailure)
            return Result<TaskItemDto>.Failure(creation.Error!.Value);

        repository.Add(creation.Value);
        await uow.SaveChangesAsync(ct);

        return TaskItemDto.FromEntity(creation.Value);
    }
}
