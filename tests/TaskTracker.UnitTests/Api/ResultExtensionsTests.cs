using FluentAssertions;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Api.Endpoints;
using TaskTracker.Domain.Common;

namespace TaskTracker.UnitTests.Api;

public class ResultExtensionsTests
{
    [Fact]
    public void ToHttpResult_Generic_Success_returns_Ok_with_value_when_no_onSuccess()
    {
        var result = Result<int>.Success(42);

        var http = result.ToHttpResult();

        var ok = http.Should().BeOfType<Ok<int>>().Subject;
        ok.Value.Should().Be(42);
    }

    [Fact]
    public void ToHttpResult_Generic_Success_calls_onSuccess_when_provided()
    {
        var result = Result<string>.Success("hello");

        var http = result.ToHttpResult(v => Results.Created($"/things/{v}", v));

        http.Should().BeOfType<Created<string>>();
    }

    [Fact]
    public void ToHttpResult_NonGeneric_Success_returns_NoContent_when_no_onSuccess()
    {
        var result = Result.Success();

        var http = result.ToHttpResult();

        http.Should().BeOfType<NoContent>();
    }

    [Fact]
    public void ToHttpResult_NonGeneric_Success_uses_provided_onSuccess()
    {
        var result = Result.Success();
        var custom = Results.Ok("done");

        var http = result.ToHttpResult(custom);

        http.Should().BeSameAs(custom);
    }

    [Fact]
    public void ToProblem_NotFound_maps_to_404_with_code_extension()
    {
        var error = Error.NotFound("Task.NotFound", "missing");

        var http = ResultExtensions.ToProblem(error);

        var problem = http.Should().BeOfType<ProblemHttpResult>().Subject;
        problem.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        problem.ProblemDetails.Extensions["code"].Should().Be("Task.NotFound");
    }

    [Fact]
    public void ToProblem_Validation_maps_to_400_validation_problem()
    {
        var error = Error.Validation("Field.Bad", "invalid");

        var http = ResultExtensions.ToProblem(error);

        var problem = http.Should().BeOfType<ProblemHttpResult>().Subject;
        problem.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        var validation = problem.ProblemDetails.Should().BeOfType<HttpValidationProblemDetails>().Subject;
        validation.Errors.Should().ContainKey("Field.Bad");
    }

    [Fact]
    public void ToProblem_Conflict_maps_to_409()
    {
        var error = Error.Conflict("Task.Conflict", "race");

        var http = ResultExtensions.ToProblem(error);

        var problem = http.Should().BeOfType<ProblemHttpResult>().Subject;
        problem.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        problem.ProblemDetails.Extensions["code"].Should().Be("Task.Conflict");
    }

    [Fact]
    public void ToProblem_DomainRule_maps_to_422()
    {
        var error = Error.DomainRule("Task.Rule", "broken");

        var http = ResultExtensions.ToProblem(error);

        var problem = http.Should().BeOfType<ProblemHttpResult>().Subject;
        problem.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
        problem.ProblemDetails.Extensions["code"].Should().Be("Task.Rule");
    }

    [Fact]
    public void ToProblem_unknown_ErrorType_falls_through_to_500()
    {
        var error = new Error("X", "y", (ErrorType)999);

        var http = ResultExtensions.ToProblem(error);

        var problem = http.Should().BeOfType<ProblemHttpResult>().Subject;
        problem.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
    }

    [Fact]
    public void ToHttpResult_Failure_routes_through_ToProblem()
    {
        var result = Result<int>.Failure(Error.NotFound("X", "y"));

        var http = result.ToHttpResult();

        var problem = http.Should().BeOfType<ProblemHttpResult>().Subject;
        problem.StatusCode.Should().Be(StatusCodes.Status404NotFound);
    }

    [Fact]
    public void ToHttpResult_NonGeneric_Failure_routes_through_ToProblem()
    {
        var result = Result.Failure(Error.DomainRule("X", "y"));

        var http = result.ToHttpResult();

        var problem = http.Should().BeOfType<ProblemHttpResult>().Subject;
        problem.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
    }

    [Fact]
    public void FluentValidationProblem_groups_errors_by_property_name()
    {
        var validationResult = new ValidationResult(new[]
        {
            new ValidationFailure("Title", "is required"),
            new ValidationFailure("Title", "too short"),
            new ValidationFailure("Description", "too long")
        });

        var http = validationResult.FluentValidationProblem();

        var problem = http.Should().BeOfType<ProblemHttpResult>().Subject;
        problem.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        var validation = problem.ProblemDetails.Should().BeOfType<HttpValidationProblemDetails>().Subject;
        validation.Errors["Title"].Should().BeEquivalentTo(new[] { "is required", "too short" });
        validation.Errors["Description"].Should().BeEquivalentTo(new[] { "too long" });
    }
}
