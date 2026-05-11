using TaskTracker.Domain.Tasks;

namespace TaskTracker.Application.Tasks.Dtos;

/// <summary>Read model returned by all task endpoints.</summary>
public sealed record TaskItemDto(
    Guid Id,
    string Title,
    string? Description,
    TaskItemStatus Status,
    DateTimeOffset? DueDate,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    public static TaskItemDto FromEntity(TaskItem t) =>
        new(t.Id, t.Title, t.Description, t.Status, t.DueDate, t.CreatedAt, t.UpdatedAt);
}
