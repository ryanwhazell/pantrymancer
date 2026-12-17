using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Pantrymancer.Tests;

/// <summary>
/// Endpoints that fail on purpose, so ErrorResponseTests can check the error format.
/// They live in the test project, so they are never part of the real API.
/// </summary>
[ApiController]
[Route("api/error-test")]
public class ErrorTestController : ControllerBase
{
    public const string SecretMessage = "secret internal detail";

    public record CreateThing([Required] string? Name, [Range(1, 365)] int ShelfLifeDays);

    [HttpPost("validate")]
    public IActionResult Validate(CreateThing request) => Ok(request);

    [HttpGet("crash")]
    public IActionResult Crash() => throw new InvalidOperationException(SecretMessage);
}
