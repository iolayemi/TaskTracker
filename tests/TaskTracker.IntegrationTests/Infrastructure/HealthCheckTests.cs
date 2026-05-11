using System.Net;
using FluentAssertions;

namespace TaskTracker.IntegrationTests.Infrastructure;

public class HealthCheckTests(TaskTrackerApiFactory factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task GET_health_returns_200_Healthy()
    {
        var response = await Client.GetAsync("/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Be("Healthy");
    }
}
