using Moq;
using TaskTracker.Application.Abstractions;
using TaskTracker.Application.Pagination;
using TaskTracker.Domain.Tasks;

namespace TaskTracker.UnitTests.TestFixtures;

/// <summary>Fluent builder around <see cref="Mock{ITaskRepository}"/> to keep handler tests readable.</summary>
public sealed class RepositoryMockBuilder
{
    private readonly Mock<ITaskRepository> _mock = new(MockBehavior.Strict);
    private readonly List<TaskItem> _seed = [];

    public RepositoryMockBuilder WithTask(TaskItem task)
    {
        _seed.Add(task);
        _mock.Setup(r => r.GetByIdAsync(task.Id, It.IsAny<CancellationToken>()))
             .ReturnsAsync(task);
        return this;
    }

    public RepositoryMockBuilder WithMissing(Guid id)
    {
        _mock.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
             .ReturnsAsync((TaskItem?)null);
        return this;
    }

    public RepositoryMockBuilder WithListReturning(PagedResult<TaskItem> result)
    {
        _mock.Setup(r => r.ListAsync(
                It.IsAny<TaskItemStatus?>(),
                It.IsAny<PageRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);
        return this;
    }

    public RepositoryMockBuilder ExpectAdd()
    {
        _mock.Setup(r => r.Add(It.IsAny<TaskItem>()));
        return this;
    }

    public RepositoryMockBuilder ExpectRemove()
    {
        _mock.Setup(r => r.Remove(It.IsAny<TaskItem>()));
        return this;
    }

    public Mock<ITaskRepository> Mock => _mock;
    public ITaskRepository Object => _mock.Object;
}

public static class UnitOfWorkMock
{
    public static Mock<IUnitOfWork> Saving()
    {
        var m = new Mock<IUnitOfWork>(MockBehavior.Strict);
        m.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        return m;
    }
}
