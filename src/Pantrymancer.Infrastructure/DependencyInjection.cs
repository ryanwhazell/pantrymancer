using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pantrymancer.Infrastructure.Persistence;

namespace Pantrymancer.Infrastructure;

/// <summary>
/// One place that registers everything the Infrastructure layer provides.
/// The API calls <c>builder.Services.AddInfrastructure(...)</c> and doesn't need
/// to know which database provider or classes are behind it.
/// </summary>
public static class DependencyInjection
{
    public const string ConnectionStringName = "Pantrymancer";

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string contentRootPath)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' is missing from configuration.");

        // A relative SQLite path ("pantrymancer.db") would otherwise be resolved
        // against whatever folder you ran `dotnet run` from. Anchor it to the
        // API project folder so the database always lands in the same place.
        var sqlite = new SqliteConnectionStringBuilder(connectionString);
        if (!Path.IsPathRooted(sqlite.DataSource) && sqlite.DataSource != ":memory:")
        {
            sqlite.DataSource = Path.Combine(contentRootPath, sqlite.DataSource);
        }

        // AddDbContext registers PantrymancerDbContext with a *scoped* lifetime:
        // a new instance per HTTP request, disposed automatically at the end.
        services.AddDbContext<PantrymancerDbContext>(options =>
            options.UseSqlite(sqlite.ToString()));

        return services;
    }
}
