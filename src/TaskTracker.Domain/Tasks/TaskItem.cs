using TaskTracker.Domain.Common;

namespace TaskTracker.Domain.Tasks;

/// <summary>
/// Aggregate root for a tracked task.
/// </summary>
public sealed class TaskItem : IAuditable
{
    public const int TitleMaxLength = 100;

    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public TaskItemStatus Status { get; private set; }
    public DateTimeOffset? DueDate { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private TaskItem() { } // EF Core

    private TaskItem(Guid id, string title, string? description, DateTimeOffset? dueDate)
    {
        Id = id;
        Title = title.Trim();
        Description = description;
        DueDate = dueDate;
        Status = TaskItemStatus.Todo;
    }

    /// <summary>Factory; rejects invalid title shape so consumers never see a partly-built entity.</summary>
    public static Result<TaskItem> Create(string title, string? description, DateTimeOffset? dueDate)
    {
        var titleCheck = ValidateTitle(title);
        if (titleCheck is { } error)
            return Result<TaskItem>.Failure(error);

        return Result<TaskItem>.Success(new TaskItem(Guid.NewGuid(), title, description, dueDate));
    }

    /// <summary>Update mutable fields; preserves <see cref="Status"/>.</summary>
    public Result Update(string title, string? description, DateTimeOffset? dueDate)
    {
        var titleCheck = ValidateTitle(title);
        if (titleCheck is { } error)
            return Result.Failure(error);

        Title = title.Trim();
        Description = description;
        DueDate = dueDate;
        return Result.Success();
    }

    /// <summary>
    /// State transition with the headline business rule:
    /// transitioning to <see cref="TaskItemStatus.Done"/> requires a non-blank title.
    /// </summary>
    public Result TransitionTo(TaskItemStatus next)
    {
        if (!Enum.IsDefined(next))
            return Result.Failure(TaskErrors.UnknownStatus((int)next));

        if (next == Status)
            return Result.Success(); // idempotent no-op

        if (next == TaskItemStatus.Done && string.IsNullOrWhiteSpace(Title))
            return Result.Failure(TaskErrors.CannotCompleteWithBlankTitle);

        Status = next;
        return Result.Success();
    }

    /// <summary>Returns an <see cref="Error"/> when <paramref name="title"/> is blank or exceeds <see cref="TitleMaxLength"/>; otherwise <see langword="null"/>.</summary>
    private static Error? ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return TaskErrors.TitleRequired;
        if (title.Trim().Length > TitleMaxLength)
            return TaskErrors.TitleTooLong;
        return null;
    }

    /// <inheritdoc />
    void IAuditable.SetCreatedAt(DateTimeOffset timestamp) => CreatedAt = timestamp;

    /// <inheritdoc />
    void IAuditable.SetUpdatedAt(DateTimeOffset timestamp) => UpdatedAt = timestamp;
}
