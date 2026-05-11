using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using TaskTracker.Application.Tasks.Dtos;

namespace TaskTracker.IntegrationTests.Tasks;

public class CreateTaskEndpointTests(TaskTrackerApiFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task POST_with_valid_body_returns_201_with_Location()
    {
        await ResetDatabaseAsync();

        var response = await Client.PostAsJsonAsync("/tasks", new
        {
            title = "Ship release",
            description = "first cut",
            dueDate = DateTimeOffset.UtcNow.AddDays(3)
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();

        var body = await response.Content.ReadFromJsonAsync<TaskItemDto>();
        body!.Id.Should().NotBeEmpty();
        body.Title.Should().Be("Ship release");
        body.CreatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task POST_with_blank_title_returns_400_validation_problem()
    {
        var response = await Client.PostAsJsonAsync("/tasks", new { title = "  ", description = "x" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("Title");
    }

    [Fact]
    public async Task POST_then_GET_round_trip_persists()
    {
        await ResetDatabaseAsync();

        var post = await Client.PostAsJsonAsync("/tasks", new { title = "Persist me" });
        var created = await post.Content.ReadFromJsonAsync<TaskItemDto>();

        var get = await Client.GetFromJsonAsync<TaskItemDto>($"/tasks/{created!.Id}");
        get!.Title.Should().Be("Persist me");
    }
}
