using Microsoft.EntityFrameworkCore;
using Pantrymancer.Domain.Entities;

namespace Pantrymancer.Infrastructure.Persistence;

/// <summary>
/// The EF Core "unit of work" for the app. Each DbSet maps to a table.
/// It is registered in the DI container as a scoped service (one instance per
/// HTTP request), see <see cref="DependencyInjection.AddInfrastructure"/>.
/// </summary>
public class PantrymancerDbContext(DbContextOptions<PantrymancerDbContext> options) : DbContext(options)
{
    public DbSet<Cuisine> Cuisines => Set<Cuisine>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Dish> Dishes => Set<Dish>();
    public DbSet<DishComponent> DishComponents => Set<DishComponent>();
    public DbSet<PantryItem> PantryItems => Set<PantryItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Picks up every IEntityTypeConfiguration<T> class in this assembly
        // (the files in Persistence/Configurations), so each entity's mapping
        // lives in its own small file instead of one giant method.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PantrymancerDbContext).Assembly);

        // Starter catalog data so the app isn't empty on first run.
        SeedData.Apply(modelBuilder);
    }
}
