using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using Pantrymancer.Api.Contracts;
using Pantrymancer.Infrastructure.Persistence;

namespace Pantrymancer.Api.Services;

/// <summary>
/// Checks the API is alive and the database is reachable and migrated.
/// Its dependencies arrive through the constructor (primary constructor syntax);
/// the DI container supplies them when it creates this service.
/// </summary>
public class HealthService(
    PantrymancerDbContext db,
    IHostEnvironment environment,
    TimeProvider timeProvider,
    ILogger<HealthService> logger) : IHealthService
{
    public async Task<HealthResponse> GetHealthAsync(CancellationToken cancellationToken)
    {
        var database = await CheckDatabaseAsync(cancellationToken);

        return new HealthResponse(
            Status: database.CanConnect ? "Healthy" : "Degraded",
            ServerTimeUtc: timeProvider.GetUtcNow(),
            DotnetVersion: RuntimeInformation.FrameworkDescription, // e.g. ".NET 10.0.x"
            Environment: environment.EnvironmentName,
            Database: database);
    }

    private async Task<DatabaseHealth> CheckDatabaseAsync(CancellationToken ct)
    {
        var provider = db.Database.ProviderName ?? "unknown";
        try
        {
            if (!await db.Database.CanConnectAsync(ct))
            {
                return new DatabaseHealth(false, provider, [], null, "Cannot connect to database.");
            }

            var migrations = (await db.Database.GetAppliedMigrationsAsync(ct)).ToList();

            // Each CountAsync is a simple SELECT COUNT(*) against a table,
            // proving EF Core can actually query the schema and seed data.
            var counts = new TableCounts(
                Cuisines: await db.Cuisines.CountAsync(ct),
                Ingredients: await db.Ingredients.CountAsync(ct),
                Dishes: await db.Dishes.CountAsync(ct),
                DishComponents: await db.DishComponents.CountAsync(ct),
                PantryItems: await db.PantryItems.CountAsync(ct));

            return new DatabaseHealth(true, provider, migrations, counts, null);
        }
        catch (Exception ex)
        {
            // Most likely cause: migrations haven't been applied yet.
            logger.LogWarning(ex, "Database health check failed");
            return new DatabaseHealth(false, provider, [], null, ex.Message);
        }
    }
}
