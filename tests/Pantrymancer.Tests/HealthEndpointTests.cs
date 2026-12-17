using System.Net;
using System.Net.Http.Json;
using Pantrymancer.Api.Contracts;

namespace Pantrymancer.Tests;

public class HealthEndpointTests(PantrymancerApiFactory factory) : IClassFixture<PantrymancerApiFactory>
{
    [Fact]
    public async Task Get_health_reports_healthy_database_with_seed_data()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<HealthResponse>();
        Assert.NotNull(body);
        Assert.Equal("Healthy", body.Status);
        Assert.True(body.Database.CanConnect);
        Assert.NotEmpty(body.Database.AppliedMigrations);
        Assert.NotNull(body.Database.Counts);
        Assert.True(body.Database.Counts.Dishes > 0, "Seed dishes should be present");
    }
}
