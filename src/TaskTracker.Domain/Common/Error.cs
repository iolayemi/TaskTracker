namespace TaskTracker.Domain.Common;

public enum ErrorType
{
    Validation,
    NotFound,
    Conflict,
    DomainRule
}

/// <summary>
/// Strongly-typed failure descriptor used by <see cref="Result{T}"/>.
/// </summary>
public readonly record struct Error(string Code, string Message, ErrorType Type)
{
    public static Error NotFound(string code, string message) =>
        new(code, message, ErrorType.NotFound);

    public static Error Validation(string code, string message) =>
        new(code, message, ErrorType.Validation);

    public static Error Conflict(string code, string message) =>
        new(code, message, ErrorType.Conflict);

    public static Error DomainRule(string code, string message) =>
        new(code, message, ErrorType.DomainRule);
}
