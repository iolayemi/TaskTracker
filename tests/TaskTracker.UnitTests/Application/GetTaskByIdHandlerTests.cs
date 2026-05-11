using FluentAssertions;
using TaskTracker.Application.Tasks.Queries;
using TaskTracker.Domain.Common;
using TaskTracker.UnitTests.TestFixtures;
using Xunit;

namespace TaskTracker.UnitTests.Application;

public class GetTaskByIdHandlerTests
{
    [Fact]
    public async Task Existing_task_returns_dto()
    {
        var task = TaskItemFaker.ValidTask();
        var repo = new RepositoryMockBuilder().WithTask(task);
        var sut = new GetTaskByIdHandler(repo.Object);

        var result = await sut.HandleAsync(task.Id, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Id.Should().Be(task.Id);
    }

    [Fact]
    public async Task Missing_task_returns_NotFound()
    {
        var id = Guid.NewGuid();
        var repo = new RepositoryMockBuilder().WithMissing(id);
        var sut = new GetTaskByIdHandler(repo.Object);

        var result = await sut.HandleAsync(id, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error!.Value.Type.Should().Be(ErrorType.NotFound);
    }
}
