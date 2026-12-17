namespace Pantrymancer.Api.Contracts;

/// <summary>
/// What GET /api/health returns. A record is a compact, immutable DTO;
/// ASP.NET serializes it to camelCase JSON automatically.
/// </summary>
public record HealthResponse(
    string Status,
    DateTimeOffset ServerTimeUtc,
    string DotnetVersion,
    string Environment,
    DatabaseHealth Database);

public record DatabaseHealth(
    bool CanConnect,
    string Provider,
    IReadOnlyList<string> AppliedMigrations,
    TableCounts? Counts,
    string? Error);

public record TableCounts(int Cuisines, int Ingredients, int Dishes, int DishComponents, int PantryItems);
