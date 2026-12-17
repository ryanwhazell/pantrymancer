namespace Pantrymancer.Domain.Entities;

/// <summary>
/// An ingredient a user currently has at home.
/// </summary>
public class PantryItem
{
    public int Id { get; set; }

    /// <summary>
    /// Who owns this item. Null for now because accounts don't exist yet.
    /// When ASP.NET Identity is added this becomes a required foreign key to the
    /// user table; the column and index already exist, so that change is a small
    /// migration rather than a redesign.
    /// </summary>
    public string? OwnerId { get; set; }

    public int IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = null!;

    public DateOnly AddedOn { get; set; }

    /// <summary>
    /// When it goes off. Pre-filled from <see cref="Entities.Ingredient.DefaultShelfLifeDays"/>
    /// but the user can override it. Null means "doesn't expire / not tracked".
    /// </summary>
    public DateOnly? ExpiresOn { get; set; }

    public string? Notes { get; set; }
}
