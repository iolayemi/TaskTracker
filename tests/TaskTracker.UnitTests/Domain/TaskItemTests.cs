using FluentAssertions;
using TaskTracker.Domain.Common;
using TaskTracker.Domain.Tasks;
using TaskTracker.UnitTests.TestFixtures;
using Xunit;

namespace TaskTracker.UnitTests.Domain;

public class TaskItemTests
{
    [Fact]
    public void Create_WithValidInputs_ReturnsTaskItemInTodoStatus()
    {
        var data = TaskItemFaker.CreationData().Generate();

        var result = TaskItem.Create(data.Title, data.Description, data.DueDate);

        result.IsSuccess.Should().BeTrue();
        result.Value.Id.Should().NotBeEmpty();
        result.Value.Title.Should().Be(data.Title.Trim());
        result.Value.Status.Should().Be(TaskItemStatus.Todo);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithBlankTitle_ReturnsTitleRequiredError(string? title)
    {
        var result = TaskItem.Create(title!, null, null);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(TaskErrors.TitleRequired);
    }

    [Fact]
    public void Create_WithTitleOver100Chars_ReturnsTitleTooLongError()
    {
        var title = new string('x', TaskItem.TitleMaxLength + 1);

        var result = TaskItem.Create(title, null, null);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(TaskErrors.TitleTooLong);
    }

    [Fact]
    public void TransitionTo_Done_WithBlankTitle_ReturnsDomainRuleError()
    {
        var task = TaskItemFaker.ValidTask();
        var backing = typeof(TaskItem).GetField(
            "<Title>k__BackingField",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
        backing.SetValue(task, "   ");

        var result = task.TransitionTo(TaskItemStatus.Done);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(TaskErrors.CannotCompleteWithBlankTitle);
        result.Error!.Value.Type.Should().Be(ErrorType.DomainRule);
    }

    [Fact]
    public void TransitionTo_Done_WithValidTitle_Succeeds()
    {
        var task = TaskItemFaker.ValidTask("Ship release");

        var result = task.TransitionTo(TaskItemStatus.Done);

        result.IsSuccess.Should().BeTrue();
        task.Status.Should().Be(TaskItemStatus.Done);
    }

    [Fact]
    public void TransitionTo_SameStatus_IsIdempotentNoOp()
    {
        var task = TaskItemFaker.ValidTask();
        var original = task.Status;

        var result = task.TransitionTo(original);

        result.IsSuccess.Should().BeTrue();
        task.Status.Should().Be(original);
    }

    [Fact]
    public void TransitionTo_UndefinedEnumValue_ReturnsValidationError()
    {
        var task = TaskItemFaker.ValidTask();

        var result = task.TransitionTo((TaskItemStatus)999);

        result.IsFailure.Should().BeTrue();
        result.Error!.Value.Code.Should().Be("Task.UnknownStatus");
    }

    [Fact]
    public void Update_WithValidInputs_MutatesFields()
    {
        var task = TaskItemFaker.ValidTask();
        var newDue = DateTimeOffset.UtcNow.AddDays(7);

        var result = task.Update("Refactor billing", "Now with rate limits", newDue);

        result.IsSuccess.Should().BeTrue();
        task.Title.Should().Be("Refactor billing");
        task.Description.Should().Be("Now with rate limits");
        task.DueDate.Should().Be(newDue);
    }

    [Fact]
    public void Update_WithBlankTitle_ReturnsValidationError_AndDoesNotMutate()
    {
        var task = TaskItemFaker.ValidTask("Original");
        var originalTitle = task.Title;

        var result = task.Update("   ", "x", null);

        result.IsFailure.Should().BeTrue();
        task.Title.Should().Be(originalTitle);
    }
}
