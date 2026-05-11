using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using TaskTracker.Domain.Tasks;
using TaskTracker.Infrastructure.Persistence;
using TaskTracker.UnitTests.TestFixtures;

namespace TaskTracker.UnitTests.Infrastructure;

public class AuditableEntitySaveChangesInterceptorTests : IAsyncLifetime
{
    private SqliteConnection _connection = null!;
    private FakeTimeProvider _time = null!;

    public async Task InitializeAsync()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        await _connection.OpenAsync();
        _time = new FakeTimeProvider(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

        await using var ctx = CreateContext();
        await ctx.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync()
    {
        await _connection.DisposeAsync();
    }

    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .AddInterceptors(new AuditableEntitySaveChangesInterceptor(_time))
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task Stamps_CreatedAt_and_UpdatedAt_on_Added_entity_async()
    {
        await using var ctx = CreateContext();
        var task = TaskItemFaker.ValidTask();

        ctx.Tasks.Add(task);
        await ctx.SaveChangesAsync();

        task.CreatedAt.Should().Be(_time.GetUtcNow());
        task.UpdatedAt.Should().Be(_time.GetUtcNow());
    }

    [Fact]
    public async Task Stamps_only_UpdatedAt_on_Modified_entity_async()
    {
        Guid id;
        DateTimeOffset originalCreated;
        await using (var seed = CreateContext())
        {
            var task = TaskItemFaker.ValidTask();
            seed.Tasks.Add(task);
            await seed.SaveChangesAsync();
            id = task.Id;
            originalCreated = task.CreatedAt;
        }

        _time.Advance(TimeSpan.FromMinutes(5));

        await using var ctx = CreateContext();
        var loaded = await ctx.Tasks.SingleAsync(t => t.Id == id);
        loaded.Update("New title", "desc", null);
        await ctx.SaveChangesAsync();

        loaded.CreatedAt.Should().Be(originalCreated);
        loaded.UpdatedAt.Should().Be(_time.GetUtcNow());
    }

    [Fact]
    public void Stamps_on_synchronous_SaveChanges_path()
    {
        using var ctx = CreateContext();
        var task = TaskItemFaker.ValidTask();

        ctx.Tasks.Add(task);
        ctx.SaveChanges();

        task.CreatedAt.Should().Be(_time.GetUtcNow());
        task.UpdatedAt.Should().Be(_time.GetUtcNow());
    }
}
