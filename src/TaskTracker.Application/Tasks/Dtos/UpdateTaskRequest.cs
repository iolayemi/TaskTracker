using TaskTracker.Domain.Tasks;

namespace TaskTracker.Application.Tasks.Dtos;

public sealed record UpdateTaskRequest(
    string Title,
    string? Description,
    TaskItemStatus Status,
    DateTimeOffset? DueDate);
