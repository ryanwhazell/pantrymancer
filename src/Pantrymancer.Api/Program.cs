using Microsoft.EntityFrameworkCore;
using Pantrymancer.Api.Services;
using Pantrymancer.Infrastructure;
using Pantrymancer.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// 1. Register services with the dependency injection (DI) container.
//    Anything registered here can be requested via a constructor parameter.
// ---------------------------------------------------------------------------
builder.Services.AddControllers();
builder.Services.AddOpenApi(); // OpenAPI document at /openapi/v1.json (Development only, see below)

// Database (EF Core + SQLite). Lives in the Infrastructure project.
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment.ContentRootPath);

// Lifetimes:
//  - Singleton: one instance for the whole app (TimeProvider is stateless).
//  - Scoped:    one instance per HTTP request. HealthService is scoped because
//               it uses the DbContext, which is itself scoped.
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IHealthService, HealthService>();

var app = builder.Build();

// ---------------------------------------------------------------------------
// 2. Apply pending EF Core migrations on startup (local dev convenience).
//    Controlled by "Database:MigrateOnStartup" in appsettings.Development.json.
//    In production you'd normally run migrations as a deploy step instead.
// ---------------------------------------------------------------------------
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PantrymancerDbContext>();
    db.Database.Migrate();
}

// ---------------------------------------------------------------------------
// 3. Configure the HTTP request pipeline (middleware runs in this order).
// ---------------------------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization(); // no auth yet; placeholder for ASP.NET Identity + JWT later
app.MapControllers();

app.Run();

// Lets the integration tests reference this class via WebApplicationFactory<Program>.
public partial class Program;
