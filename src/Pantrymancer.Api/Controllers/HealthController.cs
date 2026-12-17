using Microsoft.AspNetCore.Mvc;
using Pantrymancer.Api.Contracts;
using Pantrymancer.Api.Services;

namespace Pantrymancer.Api.Controllers;

/// <summary>
/// GET /api/health - used by the Angular test page (and later by CI/deploy
/// smoke tests) to confirm the API and database are working.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HealthController(IHealthService healthService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<HealthResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<HealthResponse>> Get(CancellationToken cancellationToken)
    {
        var report = await healthService.GetHealthAsync(cancellationToken);
        return Ok(report);
    }
}
