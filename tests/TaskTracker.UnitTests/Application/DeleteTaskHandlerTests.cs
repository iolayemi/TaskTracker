using FluentAssertions;
using Moq;
using TaskTracker.Application.Tasks.Commands;
using TaskTracker.Domain.Common;
using TaskTracker.Domain.Tasks;
using TaskTracker.UnitTests.TestFixtures;
using Xunit;

namespace TaskTracker.UnitTests.Application;

public class DeleteTaskHandlerTests
{
    [Fact]
    public async Task Existing_task_is_removed_and_saved()
    {
        var task = TaskItemFaker.ValidTask();
        var repo = new RepositoryMockBuilder().WithTask(task).ExpectRemove();
        var uow = UnitOfWorkMock.Saving();
        var sut = new DeleteTaskHandler(repo.Object, uow.Object);

        var result = await sut.HandleAsync(task.Id, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        repo.Mock.Verify(r => r.Remove(task), Times.Once);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Missing_task_returns_NotFound()
    {
        var id = Guid.NewGuid();
        var repo = new RepositoryMockBuilder().WithMissing(id);
        var uow = UnitOfWorkMock.Saving();
        var sut = new DeleteTaskHandler(repo.Object, uow.Object);

        var result = await sut.HandleAsync(id, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error!.Value.Type.Should().Be(ErrorType.NotFound);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
