using System.Net.Http.Json;
using FluentAssertions;
using TaskTracker.Application.Pagination;
using TaskTracker.Application.Tasks.Dtos;
using TaskTracker.Domain.Tasks;

namespace TaskTracker.IntegrationTests.Tasks;

public class GetTasksEndpointTests(TaskTrackerApiFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task GET_returns_paged_result_and_supports_status_filter()
    {
        await ResetDatabaseAsync();
        for (int i = 0; i < 5; i++)
            await Client.PostAsJsonAsync("/tasks", new { title = $"task-{i}" });

        var listResp = await Client.GetAsync("/tasks?pageSize=10");
        if (!listResp.IsSuccessStatusCode)
            throw new Xunit.Sdk.XunitException(
                $"GET /tasks failed: {(int)listResp.StatusCode} {await listResp.Content.ReadAsStringAsync()}");
        var firstList = await listResp.Content.ReadFromJsonAsync<PagedResult<TaskItemDto>>();
        var first = firstList!.Items.First();
        await Client.PutAsJsonAsync($"/tasks/{first.Id}", new
        {
            title = first.Title,
            description = (string?)null,
            status = TaskItemStatus.Done,
            dueDate = (DateTimeOffset?)null
        });

        var done = await Client.GetFromJsonAsync<PagedResult<TaskItemDto>>("/tasks?status=Done&page=1&pageSize=10");

        done!.TotalCount.Should().Be(1);
        done.Items.Should().HaveCount(1);
        done.Items[0].Status.Should().Be(TaskItemStatus.Done);
    }
}
