using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Pantrymancer.Domain.Entities;
using Pantrymancer.Infrastructure.Persistence;

namespace Pantrymancer.Tests;

/// <summary>
/// Checks the database rules described in the data model actually hold.
/// </summary>
public class DataModelTests(PantrymancerApiFactory factory) : IClassFixture<PantrymancerApiFactory>
{
    private PantrymancerDbContext CreateDb()
    {
        // Ensure the host (and its startup migration) has run.
        _ = factory.Server;
        return factory.Services.CreateScope().ServiceProvider.GetRequiredService<PantrymancerDbContext>();
    }

    [Fact]
    public async Task Tacos_use_guacamole_as_a_sub_dish()
    {
        await using var db = CreateDb();

        var tacos = await db.Dishes
            .Include(d => d.Components).ThenInclude(c => c.ComponentDish)
            .SingleAsync(d => d.Name == "Beef Tacos");

        Assert.Contains(tacos.Components, c => c.ComponentDish?.Name == "Guacamole");
    }

    [Fact]
    public async Task Gumbo_has_regional_variants()
    {
        await using var db = CreateDb();

        var gumbo = await db.Dishes.Include(d => d.Variants).SingleAsync(d => d.Name == "Gumbo");

        Assert.Equal(["Cajun Gumbo", "Creole Gumbo"], gumbo.Variants.Select(v => v.Name).Order());
    }

    [Fact]
    public async Task Component_must_reference_exactly_one_of_ingredient_or_dish()
    {
        await using var db = CreateDb();

        // Neither IngredientId nor ComponentDishId set -> CHECK constraint rejects it.
        db.DishComponents.Add(new DishComponent { DishId = 1 });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }
}
