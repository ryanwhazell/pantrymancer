using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Pantrymancer.Tests;

/// <summary>Every error from the API should be ProblemDetails JSON (RFC 9457).</summary>
public class ErrorResponseTests(PantrymancerApiFactory factory) : IClassFixture<PantrymancerApiFactory>
{
    /// <summary>The real API plus ErrorTestController, running in the given environment.</summary>
    private HttpClient CreateClient(string environment = "Testing") =>
        factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment(environment);
            builder.ConfigureTestServices(services =>
                services.AddControllers().AddApplicationPart(typeof(ErrorTestController).Assembly));
        }).CreateClient();

    [Fact]
    public async Task Bad_request_returns_problem_details_with_an_error_per_field()
    {
        var response = await CreateClient().PostAsJsonAsync(
            "/api/error-test/validate", new { name = "", shelfLifeDays = 0 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(400, problem.Status);
        Assert.Equal(["Name", "ShelfLifeDays"], problem.Errors.Keys.Order());
    }

    // Development is included because ASP.NET Core shows stack traces there by default.
    [Theory]
    [InlineData("Development")]
    [InlineData("Production")]
    public async Task Crash_returns_problem_details_without_internal_details(string environment)
    {
        var response = await CreateClient(environment).GetAsync("/api/error-test/crash");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain(ErrorTestController.SecretMessage, body);
        Assert.DoesNotContain(nameof(InvalidOperationException), body);
    }

    [Fact]
    public async Task Unknown_url_returns_problem_details()
    {
        var response = await CreateClient().GetAsync("/api/no-such-endpoint");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }
}
