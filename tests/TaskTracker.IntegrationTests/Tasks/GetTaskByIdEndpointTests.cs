using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using TaskTracker.Application.Tasks.Dtos;

namespace TaskTracker.IntegrationTests.Tasks;

public class GetTaskByIdEndpointTests(TaskTrackerApiFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task GET_existing_returns_200_with_dto()
    {
        await ResetDatabaseAsync();
        var created = await (await Client.PostAsJsonAsync("/tasks", new { title = "x" }))
            .Content.ReadFromJsonAsync<TaskItemDto>();

        var response = await Client.GetAsync($"/tasks/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<TaskItemDto>();
        body!.Id.Should().Be(created.Id);
    }

    [Fact]
    public async Task GET_unknown_id_returns_404_problem()
    {
        var response = await Client.GetAsync($"/tasks/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
