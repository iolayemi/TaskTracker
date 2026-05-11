using FluentAssertions;
using Moq;
using TaskTracker.Application.Tasks.Commands;
using TaskTracker.Application.Tasks.Dtos;
using TaskTracker.Domain.Tasks;
using TaskTracker.UnitTests.TestFixtures;
using Xunit;

namespace TaskTracker.UnitTests.Application;

public class CreateTaskHandlerTests
{
    [Fact]
    public async Task Successful_create_persists_via_repo_and_uow_and_returns_dto()
    {
        var repo = new RepositoryMockBuilder().ExpectAdd();
        var uow = UnitOfWorkMock.Saving();
        var sut = new CreateTaskHandler(repo.Object, uow.Object);

        var result = await sut.HandleAsync(
            new CreateTaskRequest("Ship release", "details", null),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Title.Should().Be("Ship release");
        result.Value.Status.Should().Be(TaskItemStatus.Todo);
        result.Value.Id.Should().NotBeEmpty();

        repo.Mock.Verify(r => r.Add(It.IsAny<TaskItem>()), Times.Once);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Blank_title_does_not_call_repo_or_uow()
    {
        var repo = new RepositoryMockBuilder();
        var uow = UnitOfWorkMock.Saving();
        var sut = new CreateTaskHandler(repo.Object, uow.Object);

        var result = await sut.HandleAsync(
            new CreateTaskRequest("   ", null, null),
            CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error!.Value.Code.Should().Be("Task.TitleRequired");
        repo.Mock.Verify(r => r.Add(It.IsAny<TaskItem>()), Times.Never);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
