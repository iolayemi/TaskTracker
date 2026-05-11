using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using TaskTracker.Application.Tasks.Dtos;
using TaskTracker.Domain.Tasks;

namespace TaskTracker.IntegrationTests.Tasks;

public class UpdateTaskEndpointTests(TaskTrackerApiFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task PUT_with_valid_body_returns_200_with_updated_dto()
    {
        await ResetDatabaseAsync();
        var created = await (await Client.PostAsJsonAsync("/tasks", new { title = "orig" }))
            .Content.ReadFromJsonAsync<TaskItemDto>();

        var put = await Client.PutAsJsonAsync($"/tasks/{created!.Id}", new
        {
            title = "updated",
            description = "now with details",
            status = TaskItemStatus.InProgress,
            dueDate = (DateTimeOffset?)null
        });

        put.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await put.Content.ReadFromJsonAsync<TaskItemDto>();
        body!.Title.Should().Be("updated");
        body.Status.Should().Be(TaskItemStatus.InProgress);
    }

    [Fact]
    public async Task PUT_unknown_id_returns_404()
    {
        var put = await Client.PutAsJsonAsync($"/tasks/{Guid.NewGuid()}", new
        {
            title = "x", description = (string?)null, status = TaskItemStatus.Todo, dueDate = (DateTimeOffset?)null
        });

        put.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task PUT_with_blank_title_returns_400_validation()
    {
        await ResetDatabaseAsync();
        var created = await (await Client.PostAsJsonAsync("/tasks", new { title = "ok" }))
            .Content.ReadFromJsonAsync<TaskItemDto>();

        var put = await Client.PutAsJsonAsync($"/tasks/{created!.Id}", new
        {
            title = "   ", description = (string?)null, status = TaskItemStatus.Todo, dueDate = (DateTimeOffset?)null
        });

        put.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
