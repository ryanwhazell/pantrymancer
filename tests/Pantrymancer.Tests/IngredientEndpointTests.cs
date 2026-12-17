using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Pantrymancer.Api.Contracts;
using Pantrymancer.Domain.Entities;

namespace Pantrymancer.Tests;

/// <summary>Reads the catalog through the real API, using the seeded ingredients.</summary>
public class IngredientEndpointTests(PantrymancerApiFactory factory) : IClassFixture<PantrymancerApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly HttpClient _client = factory.CreateClient();

    private async Task<string[]> GetNamesAsync(string url)
    {
        var ingredients = await _client.GetFromJsonAsync<IngredientResponse[]>(url, Json);
        return ingredients!.Select(i => i.Name).ToArray();
    }

    [Fact]
    public async Task List_returns_every_ingredient_sorted_by_name()
    {
        var names = await GetNamesAsync("/api/ingredients");

        Assert.Equal(21, names.Length);
        Assert.Equal(names.Order(StringComparer.OrdinalIgnoreCase), names);
    }

    [Theory]
    [InlineData("tomato")]
    [InlineData("TOMATO")]
    [InlineData("%20tomato%20")] // spaces around the word
    public async Task Search_matches_part_of_the_name_ignoring_case(string search)
    {
        var names = await GetNamesAsync($"/api/ingredients?search={search}");

        Assert.Equal(["Canned Tomatoes", "Tomato"], names);
    }

    [Fact]
    public async Task Search_without_matches_returns_an_empty_list()
    {
        Assert.Empty(await GetNamesAsync("/api/ingredients?search=unobtainium"));
    }

    [Fact]
    public async Task Category_filter_returns_only_that_category()
    {
        var names = await GetNamesAsync("/api/ingredients?category=Meat");

        Assert.Equal(["Andouille Sausage", "Ground Beef"], names);
    }

    [Fact]
    public async Task Search_and_category_are_combined()
    {
        var names = await GetNamesAsync("/api/ingredients?search=tomato&category=Produce");

        Assert.Equal(["Tomato"], names);
    }

    [Fact]
    public async Task Unknown_category_returns_400()
    {
        var response = await _client.GetAsync("/api/ingredients?category=Plutonium");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("category", problem!.Errors.Keys);
    }

    [Fact]
    public async Task Get_by_id_returns_the_ingredient()
    {
        var avocado = await _client.GetFromJsonAsync<IngredientResponse>("/api/ingredients/1", Json);

        Assert.Equal(new IngredientResponse(1, "Avocado", IngredientCategory.Produce, 4), avocado);
    }

    [Fact]
    public async Task Category_is_sent_as_text()
    {
        var json = await _client.GetStringAsync("/api/ingredients/1");

        Assert.Contains("\"category\":\"Produce\"", json);
    }

    [Fact]
    public async Task Get_by_unknown_id_returns_404_problem_details()
    {
        var response = await _client.GetAsync("/api/ingredients/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }
}
