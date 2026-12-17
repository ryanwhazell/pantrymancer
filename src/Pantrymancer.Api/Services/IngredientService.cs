using Microsoft.EntityFrameworkCore;
using Pantrymancer.Api.Contracts;
using Pantrymancer.Domain.Entities;
using Pantrymancer.Infrastructure.Persistence;

namespace Pantrymancer.Api.Services;

public class IngredientService(PantrymancerDbContext db) : IIngredientService
{
    public async Task<IReadOnlyList<IngredientResponse>> GetAllAsync(
        string? search, IngredientCategory? category, CancellationToken cancellationToken)
    {
        // Nothing runs against the database until ToListAsync. Each Where only
        // adds to the query, so the filtering happens in SQL, not in memory.
        IQueryable<Ingredient> query = db.Ingredients;

        if (!string.IsNullOrWhiteSpace(search))
        {
            // SQLite compares text case-sensitively here, so lower-case both sides.
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(i => i.Name.ToLower().Contains(term));
        }

        if (category is not null)
        {
            query = query.Where(i => i.Category == category);
        }

        return await query
            .OrderBy(i => i.Name.ToLower())
            .Select(i => new IngredientResponse(i.Id, i.Name, i.Category, i.DefaultShelfLifeDays))
            .ToListAsync(cancellationToken);
    }

    public async Task<IngredientResponse?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        await db.Ingredients
            .Where(i => i.Id == id)
            .Select(i => new IngredientResponse(i.Id, i.Name, i.Category, i.DefaultShelfLifeDays))
            .SingleOrDefaultAsync(cancellationToken);
}
