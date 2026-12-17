namespace Pantrymancer.Domain.Entities;

/// <summary>
/// One line of a dish's "ingredient list". Exactly one of
/// <see cref="IngredientId"/> or <see cref="ComponentDishId"/> is set:
/// <list type="bullet">
///   <item>IngredientId set: a raw ingredient (Tacos needs Tortillas).</item>
///   <item>ComponentDishId set: another dish (Tacos needs Guacamole).</item>
/// </list>
/// The "exactly one" rule is enforced by a database CHECK constraint
/// (see DishComponentConfiguration), not just by convention.
/// </summary>
/// <remarks>
/// Quantities/units are intentionally left out for the MVP; the app only tracks
/// "have it / don't have it". They can be added here later as new columns.
/// </remarks>
public class DishComponent
{
    public int Id { get; set; }

    /// <summary>The dish this line belongs to.</summary>
    public int DishId { get; set; }
    public Dish Dish { get; set; } = null!;

    public int? IngredientId { get; set; }
    public Ingredient? Ingredient { get; set; }

    public int? ComponentDishId { get; set; }
    public Dish? ComponentDish { get; set; }

    /// <summary>
    /// Optional components don't block a dish from being "makeable"
    /// (tomato on a burger is nice, not required).
    /// </summary>
    public bool IsOptional { get; set; }
}
