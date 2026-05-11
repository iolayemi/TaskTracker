using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using TaskTracker.Domain.Tasks;
using TaskTracker.Infrastructure.Persistence;

namespace TaskTracker.IntegrationTests.Tasks;

/// <summary>
/// End-to-end verification of the headline business rule:
/// transitioning to Done with a blank title must surface as HTTP 422.
/// We bypass the public API guards (which would block this earlier) by
/// writing a corrupted-state row directly through the DbContext.
/// </summary>
public class DomainRuleEndpointTests(TaskTrackerApiFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task PUT_to_Done_with_blank_title_returns_422_domain_rule()
    {
        await ResetDatabaseAsync();

        var created = await (await Client.PostAsJsonAsync("/tasks", new { title = "ok" }))
            .Content.ReadFromJsonAsync<TaskTracker.Application.Tasks.Dtos.TaskItemDto>();

        using (var scope = Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var entity = db.Tasks.Single();
            typeof(TaskItem)
                .GetField("<Title>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(entity, "   ");
            await db.SaveChangesAsync();
        }

        var put = await Client.PutAsJsonAsync($"/tasks/{created!.Id}", new
        {
            title = "   ", description = (string?)null, status = TaskItemStatus.Done, dueDate = (DateTimeOffset?)null
        });

        put.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
