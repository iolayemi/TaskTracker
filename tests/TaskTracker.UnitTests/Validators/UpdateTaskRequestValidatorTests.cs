using FluentValidation.TestHelper;
using TaskTracker.Application.Tasks.Dtos;
using TaskTracker.Application.Tasks.Validators;
using TaskTracker.Domain.Tasks;
using Xunit;

namespace TaskTracker.UnitTests.Validators;

public class UpdateTaskRequestValidatorTests
{
    private readonly UpdateTaskRequestValidator _sut = new();

    [Fact]
    public void Valid_request_passes()
    {
        var req = new UpdateTaskRequest("Refactor", "x", TaskItemStatus.InProgress, null);
        _sut.TestValidate(req).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public void Title_blank_or_null_fails(string? title)
    {
        var req = new UpdateTaskRequest(title!, null, TaskItemStatus.Todo, null);
        _sut.TestValidate(req).ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Title_over_max_length_fails()
    {
        var req = new UpdateTaskRequest(
            new string('x', TaskItem.TitleMaxLength + 1),
            null, TaskItemStatus.Todo, null);
        _sut.TestValidate(req).ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Theory]
    [InlineData(TaskItemStatus.Todo)]
    [InlineData(TaskItemStatus.InProgress)]
    [InlineData(TaskItemStatus.Done)]
    public void All_defined_status_values_pass(TaskItemStatus status)
    {
        var req = new UpdateTaskRequest("ok", null, status, null);
        _sut.TestValidate(req).ShouldNotHaveValidationErrorFor(x => x.Status);
    }

    [Fact]
    public void Status_undefined_value_fails()
    {
        var req = new UpdateTaskRequest("ok", null, (TaskItemStatus)999, null);
        _sut.TestValidate(req).ShouldHaveValidationErrorFor(x => x.Status);
    }
}
