using Microsoft.AspNetCore.Mvc;
using Pantrymancer.Api.Contracts;
using Pantrymancer.Api.Services;
using Pantrymancer.Domain.Entities;

namespace Pantrymancer.Api.Controllers;

/// <summary>
/// The shared ingredient catalog. The controller only deals with HTTP (routes,
/// parameters, status codes); the queries live in IngredientService.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class IngredientsController(IIngredientService ingredientService) : ControllerBase
{
    /// <summary>GET /api/ingredients?search=av&amp;category=Produce (both filters optional)</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<IngredientResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<IngredientResponse>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] IngredientCategory? category,
        CancellationToken cancellationToken)
    {
        return Ok(await ingredientService.GetAllAsync(search, category, cancellationToken));
    }

    /// <summary>GET /api/ingredients/5</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<IngredientResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IngredientResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var ingredient = await ingredientService.GetByIdAsync(id, cancellationToken);
        return ingredient is null ? NotFound() : Ok(ingredient);
    }
}
