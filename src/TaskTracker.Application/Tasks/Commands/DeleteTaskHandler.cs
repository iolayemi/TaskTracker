using TaskTracker.Application.Abstractions;
using TaskTracker.Domain.Common;
using TaskTracker.Domain.Tasks;

namespace TaskTracker.Application.Tasks.Commands;

public sealed class DeleteTaskHandler(ITaskRepository repository, IUnitOfWork uow)
{
    public async Task<Result> HandleAsync(Guid id, CancellationToken ct)
    {
        var task = await repository.GetByIdAsync(id, ct);
        if (task is null)
            return Result.Failure(TaskErrors.NotFound(id));

        repository.Remove(task);
        await uow.SaveChangesAsync(ct);
        return Result.Success();
    }
}
