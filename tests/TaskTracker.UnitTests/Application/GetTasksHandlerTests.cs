using FluentAssertions;
using Moq;
using TaskTracker.Application.Pagination;
using TaskTracker.Application.Tasks.Queries;
using TaskTracker.Domain.Tasks;
using TaskTracker.UnitTests.TestFixtures;
using Xunit;

namespace TaskTracker.UnitTests.Application;

public class GetTasksHandlerTests
{
    [Fact]
    public async Task Returns_paged_result_mapped_from_repository()
    {
        var items = Enumerable.Range(0, 5).Select(_ => TaskItemFaker.ValidTask()).ToList();
        var paged = new PagedResult<TaskItem>(items, Page: 2, PageSize: 5, TotalCount: 12);
        var repo = new RepositoryMockBuilder().WithListReturning(paged);
        var sut = new GetTasksHandler(repo.Object);

        var result = await sut.HandleAsync(
            status: null,
            page: new PageRequest(2, 5),
            ct: CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(5);
        result.Value.Page.Should().Be(2);
        result.Value.PageSize.Should().Be(5);
        result.Value.TotalCount.Should().Be(12);
        result.Value.TotalPages.Should().Be(3);
    }

    [Fact]
    public async Task Status_filter_is_passed_through_to_repository()
    {
        var paged = new PagedResult<TaskItem>([], 1, 20, 0);
        var repo = new RepositoryMockBuilder().WithListReturning(paged);
        var sut = new GetTasksHandler(repo.Object);

        await sut.HandleAsync(TaskItemStatus.Done, new PageRequest(1, 20), CancellationToken.None);

        repo.Mock.Verify(r => r.ListAsync(
                TaskItemStatus.Done,
                It.IsAny<PageRequest>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
