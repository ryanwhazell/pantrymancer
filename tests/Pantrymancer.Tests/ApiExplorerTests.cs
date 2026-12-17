using System.Net;
using Microsoft.AspNetCore.Hosting;

namespace Pantrymancer.Tests;

/// <summary>The API explorer is a developer tool, so it must not exist in production.</summary>
public class ApiExplorerTests(PantrymancerApiFactory factory) : IClassFixture<PantrymancerApiFactory>
{
    [Theory]
    [InlineData("Development", "/scalar", HttpStatusCode.OK)]
    [InlineData("Development", "/openapi/v1.json", HttpStatusCode.OK)]
    [InlineData("Production", "/scalar", HttpStatusCode.NotFound)]
    [InlineData("Production", "/openapi/v1.json", HttpStatusCode.NotFound)]
    public async Task Explorer_is_only_available_in_development(
        string environment, string url, HttpStatusCode expected)
    {
        var client = factory.WithWebHostBuilder(b => b.UseEnvironment(environment)).CreateClient();

        var response = await client.GetAsync(url);

        Assert.Equal(expected, response.StatusCode);
    }
}
