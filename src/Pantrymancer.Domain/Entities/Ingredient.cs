namespace Pantrymancer.Domain.Entities;

/// <summary>
/// A catalog entry for a raw ingredient (avocado, canned black beans, rice...).
/// The catalog is shared by every user; what a specific user actually owns is a
/// <see cref="PantryItem"/>.
/// </summary>
public class Ingredient
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public IngredientCategory Category { get; set; }

    /// <summary>
    /// Typical number of days this keeps once bought. Used to suggest an expiry
    /// date when a user adds it to their pantry. Null means "doesn't meaningfully
    /// expire" (salt, most canned goods).
    /// </summary>
    public int? DefaultShelfLifeDays { get; set; }

    public List<PantryItem> PantryItems { get; set; } = [];
}
