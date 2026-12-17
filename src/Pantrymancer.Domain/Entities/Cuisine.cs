namespace Pantrymancer.Domain.Entities;

/// <summary>
/// A style of cooking. Cuisines form a tree so we can say things like
/// "East Asian &gt; Korean" or "American &gt; Southern &gt; Creole".
/// </summary>
/// <remarks>
/// This is a self-referencing (adjacency list) relationship: each cuisine
/// optionally points at its parent. A null <see cref="ParentCuisineId"/> means
/// it is a top-level cuisine.
/// </remarks>
public class Cuisine
{
    public int Id { get; set; }

    public required string Name { get; set; }

    /// <summary>The broader cuisine this one belongs to, if any.</summary>
    public int? ParentCuisineId { get; set; }
    public Cuisine? ParentCuisine { get; set; }

    /// <summary>More specific cuisines underneath this one.</summary>
    public List<Cuisine> SubCuisines { get; set; } = [];

    public List<Dish> Dishes { get; set; } = [];
}
