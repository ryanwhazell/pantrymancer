using Pantrymancer.Domain.Entities;

namespace Pantrymancer.Api.Contracts;

/// <summary>
/// One catalog ingredient, as the API returns it. Separate from the Ingredient
/// entity so a change to the database doesn't silently change the API.
/// </summary>
/// <param name="DefaultShelfLifeDays">Null means it doesn't meaningfully expire.</param>
public record IngredientResponse(
    int Id,
    string Name,
    IngredientCategory Category,
    int? DefaultShelfLifeDays);
