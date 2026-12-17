using Pantrymancer.Api.Contracts;

namespace Pantrymancer.Api.Services;

/// <summary>
/// Builds the health report. The controller depends on this interface, not on
/// the concrete class, so it can be swapped or mocked in tests without
/// touching the controller (that's the point of dependency injection).
/// </summary>
public interface IHealthService
{
    Task<HealthResponse> GetHealthAsync(CancellationToken cancellationToken);
}
