namespace Pantrymancer.Domain.Entities;

/// <summary>
/// Rough grouping for ingredients, mainly for filtering/sorting in the UI.
/// Stored as a string in the database (see IngredientConfiguration) so the
/// data stays readable and adding values never re-numbers existing rows.
/// </summary>
public enum IngredientCategory
{
    Other = 0,
    Produce,
    Meat,
    Seafood,
    Dairy,
    Grain,
    Canned,
    Spice,
    Condiment,
    Baking,
}
