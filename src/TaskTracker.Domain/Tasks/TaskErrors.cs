using TaskTracker.Domain.Common;

namespace TaskTracker.Domain.Tasks;

/// <summary>Centralised <see cref="Error"/> definitions for the Task aggregate.</summary>
public static class TaskErrors
{
    public static Error NotFound(Guid id) =>
        Error.NotFound("Task.NotFound", $"Task '{id}' was not found.");

    public static readonly Error TitleRequired =
        Error.Validation("Task.TitleRequired", "Title is required and cannot be empty or whitespace.");

    public static readonly Error TitleTooLong =
        Error.Validation("Task.TitleTooLong", "Title cannot exceed 100 characters.");

    public static readonly Error CannotCompleteWithBlankTitle =
        Error.DomainRule(
            "Task.CannotCompleteWithBlankTitle",
            "A task cannot be marked Done when its title is empty or whitespace.");

    public static Error UnknownStatus(int value) =>
        Error.Validation("Task.UnknownStatus", $"'{value}' is not a valid task status.");
}
