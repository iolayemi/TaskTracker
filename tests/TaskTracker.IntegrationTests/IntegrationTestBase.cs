using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using TaskTracker.Infrastructure.Persistence;

namespace TaskTracker.IntegrationTests;

public abstract class IntegrationTestBase(TaskTrackerApiFactory factory)
    : IClassFixture<TaskTrackerApiFactory>
{
    protected HttpClient Client { get; } = factory.CreateClient();
    protected IServiceProvider Services => factory.Services;

    protected async Task ResetDatabaseAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Tasks.RemoveRange(db.Tasks);
        await db.SaveChangesAsync();
    }

    protected static StringContent JsonBody(object payload) =>
        new(System.Text.Json.JsonSerializer.Serialize(payload),
            System.Text.Encoding.UTF8,
            "application/json");
}
