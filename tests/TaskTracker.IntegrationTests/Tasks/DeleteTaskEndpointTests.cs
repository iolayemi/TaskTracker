using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using TaskTracker.Application.Tasks.Dtos;

namespace TaskTracker.IntegrationTests.Tasks;

public class DeleteTaskEndpointTests(TaskTrackerApiFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task DELETE_existing_returns_204_and_subsequent_GET_404()
    {
        await ResetDatabaseAsync();
        var created = await (await Client.PostAsJsonAsync("/tasks", new { title = "doomed" }))
            .Content.ReadFromJsonAsync<TaskItemDto>();

        var preCheck = await Client.GetAsync($"/tasks/{created!.Id}");
        preCheck.StatusCode.Should().Be(HttpStatusCode.OK);

        var del = await Client.DeleteAsync($"/tasks/{created.Id}");
        del.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var get = await Client.GetAsync($"/tasks/{created.Id}");
        get.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DELETE_unknown_id_returns_404()
    {
        var del = await Client.DeleteAsync($"/tasks/{Guid.NewGuid()}");
        del.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
