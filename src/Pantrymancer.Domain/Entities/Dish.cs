namespace Pantrymancer.Domain.Entities;

/// <summary>
/// Something you can cook. A dish is made of <see cref="DishComponent"/>s, and
/// each component is either a raw <see cref="Ingredient"/> or another dish
/// (e.g. Guacamole is a component of Tacos).
/// </summary>
public class Dish
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public string? Description { get; set; }

    /// <summary>The cuisine this dish belongs to (optional).</summary>
    public int? CuisineId { get; set; }
    public Cuisine? Cuisine { get; set; }

    /// <summary>
    /// If this dish is a regional take on another dish, the "parent" dish.
    /// Example: "Creole Gumbo" and "Cajun Gumbo" both have Gumbo as parent.
    /// </summary>
    public int? ParentDishId { get; set; }
    public Dish? ParentDish { get; set; }

    /// <summary>Regional variants of this dish.</summary>
    public List<Dish> Variants { get; set; } = [];

    /// <summary>What goes into this dish.</summary>
    public List<DishComponent> Components { get; set; } = [];

    /// <summary>
    /// Components (in other dishes) that point at this dish, i.e. "dishes that
    /// use this dish as an ingredient". Guacamole.UsedIn contains the Tacos row.
    /// </summary>
    public List<DishComponent> UsedIn { get; set; } = [];
}
