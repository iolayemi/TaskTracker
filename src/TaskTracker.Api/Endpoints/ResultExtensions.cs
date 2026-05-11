using FluentValidation.Results;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Domain.Common;

namespace TaskTracker.Api.Endpoints;

/// <summary>
/// Maps <see cref="Result{T}"/> / <see cref="Result"/> outcomes to RFC 7807
/// <c>ProblemDetails</c> responses. Centralised so endpoints stay one-liners.
/// </summary>
public static class ResultExtensions
{
    private const string Rfc7231NotFound = "https://tools.ietf.org/html/rfc7231#section-6.5.4";
    private const string Rfc4918UnprocessableEntity = "https://tools.ietf.org/html/rfc4918#section-11.2";

    public static IResult ToHttpResult<T>(this Result<T> result, Func<T, IResult>? onSuccess = null)
    {
        if (result.IsSuccess)
            return onSuccess?.Invoke(result.Value) ?? Results.Ok(result.Value);

        return ToProblem(result.Error!.Value);
    }

    public static IResult ToHttpResult(this Result result, IResult? onSuccess = null)
    {
        if (result.IsSuccess)
            return onSuccess ?? Results.NoContent();

        return ToProblem(result.Error!.Value);
    }

    public static IResult ToProblem(Error error) => error.Type switch
    {
        ErrorType.NotFound => Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Resource not found",
            detail: error.Message,
            type: Rfc7231NotFound,
            extensions: CodeExtension(error)),

        ErrorType.Validation => Results.ValidationProblem(
            new Dictionary<string, string[]> { [error.Code] = [error.Message] },
            title: "Validation failed",
            statusCode: StatusCodes.Status400BadRequest),

        ErrorType.Conflict => Results.Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: "Conflict",
            detail: error.Message,
            extensions: CodeExtension(error)),

        ErrorType.DomainRule => Results.Problem(
            statusCode: StatusCodes.Status422UnprocessableEntity,
            title: "Business rule violation",
            detail: error.Message,
            type: Rfc4918UnprocessableEntity,
            extensions: CodeExtension(error)),

        _ => Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "Internal error",
            detail: error.Message)
    };

    private static Dictionary<string, object?> CodeExtension(Error error) => new() { ["code"] = error.Code };

    public static IResult FluentValidationProblem(this ValidationResult result) =>
        Results.ValidationProblem(
            result.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()),
            title: "Validation failed",
            statusCode: StatusCodes.Status400BadRequest);
}
