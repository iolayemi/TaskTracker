using FluentValidation.TestHelper;
using TaskTracker.Application.Tasks.Dtos;
using TaskTracker.Application.Tasks.Validators;
using TaskTracker.Domain.Tasks;
using Xunit;

namespace TaskTracker.UnitTests.Validators;

public class CreateTaskRequestValidatorTests
{
    private readonly CreateTaskRequestValidator _sut = new();

    [Fact]
    public void Valid_request_passes()
    {
        var req = new CreateTaskRequest("Ship release", "details", DateTimeOffset.UtcNow.AddDays(1));
        _sut.TestValidate(req).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Title_blank_fails(string? title)
    {
        var req = new CreateTaskRequest(title!, null, null);
        _sut.TestValidate(req).ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Title_over_max_length_fails()
    {
        var req = new CreateTaskRequest(new string('x', TaskItem.TitleMaxLength + 1), null, null);
        _sut.TestValidate(req).ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Description_optional()
    {
        var req = new CreateTaskRequest("title", null, null);
        _sut.TestValidate(req).ShouldNotHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void DueDate_optional()
    {
        var req = new CreateTaskRequest("title", null, null);
        _sut.TestValidate(req).ShouldNotHaveValidationErrorFor(x => x.DueDate);
    }
}
