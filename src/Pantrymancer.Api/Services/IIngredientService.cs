using Pantrymancer.Api.Contracts;
using Pantrymancer.Domain.Entities;

namespace Pantrymancer.Api.Services;

/// <summary>Reads the shared ingredient catalog.</summary>
public interface IIngredientService
{
    /// <summary>Ingredients sorted by name. A null or blank filter is ignored.</summary>
    Task<IReadOnlyList<IngredientResponse>> GetAllAsync(
        string? search, IngredientCategory? category, CancellationToken cancellationToken);

    /// <summary>The ingredient, or null if there isn't one with this id.</summary>
    Task<IngredientResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);
}
