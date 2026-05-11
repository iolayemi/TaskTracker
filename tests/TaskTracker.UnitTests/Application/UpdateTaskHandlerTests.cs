using FluentAssertions;
using Moq;
using TaskTracker.Application.Tasks.Commands;
using TaskTracker.Application.Tasks.Dtos;
using TaskTracker.Domain.Common;
using TaskTracker.Domain.Tasks;
using TaskTracker.UnitTests.TestFixtures;
using Xunit;

namespace TaskTracker.UnitTests.Application;

public class UpdateTaskHandlerTests
{
    [Fact]
    public async Task Successful_update_mutates_entity_and_saves()
    {
        var task = TaskItemFaker.ValidTask("Original");
        var repo = new RepositoryMockBuilder().WithTask(task);
        var uow = UnitOfWorkMock.Saving();
        var sut = new UpdateTaskHandler(repo.Object, uow.Object);

        var result = await sut.HandleAsync(
            task.Id,
            new UpdateTaskRequest("Refactor billing", "x", TaskItemStatus.InProgress, null),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Title.Should().Be("Refactor billing");
        result.Value.Status.Should().Be(TaskItemStatus.InProgress);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Missing_task_returns_NotFound()
    {
        var id = Guid.NewGuid();
        var repo = new RepositoryMockBuilder().WithMissing(id);
        var uow = UnitOfWorkMock.Saving();
        var sut = new UpdateTaskHandler(repo.Object, uow.Object);

        var result = await sut.HandleAsync(
            id, new UpdateTaskRequest("ok", null, TaskItemStatus.Todo, null), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error!.Value.Type.Should().Be(ErrorType.NotFound);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Blank_title_in_update_returns_validation_error()
    {
        var task = TaskItemFaker.ValidTask("Original");
        var repo = new RepositoryMockBuilder().WithTask(task);
        var uow = UnitOfWorkMock.Saving();
        var sut = new UpdateTaskHandler(repo.Object, uow.Object);

        var result = await sut.HandleAsync(
            task.Id, new UpdateTaskRequest("  ", null, TaskItemStatus.Todo, null), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error!.Value.Type.Should().Be(ErrorType.Validation);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
