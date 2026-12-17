using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Pantrymancer.Api.Services;
using Pantrymancer.Infrastructure;
using Pantrymancer.Infrastructure.Persistence;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// 1. Register services with the dependency injection (DI) container.
//    Anything registered here can be requested via a constructor parameter.
// ---------------------------------------------------------------------------
// Send enums as text ("Produce") instead of numbers (1). Controllers and the OpenAPI
// document read separate JSON settings, so both need the converter.
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi(); // OpenAPI document at /openapi/v1.json (Development only, see below)
builder.Services.AddProblemDetails(); // one JSON format for every error (RFC 9457)

// Database (EF Core + SQLite). Lives in the Infrastructure project.
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment.ContentRootPath);

// Lifetimes:
//  - Singleton: one instance for the whole app (TimeProvider is stateless).
//  - Scoped:    one instance per HTTP request. These services are scoped because
//               they use the DbContext, which is itself scoped.
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IHealthService, HealthService>();
builder.Services.AddScoped<IIngredientService, IngredientService>();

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

// Errors. These come first so they cover everything after them.
app.UseExceptionHandler(); // crash: log the details, send the client a plain 500
app.UseStatusCodePages();  // error with an empty body (e.g. unknown URL): add ProblemDetails

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // API explorer at /scalar, built from the OpenAPI document
}

app.UseAuthorization(); // no auth yet; placeholder for ASP.NET Identity + JWT later
app.MapControllers();

app.Run();

// Lets the integration tests reference this class via WebApplicationFactory<Program>.
public partial class Program;
