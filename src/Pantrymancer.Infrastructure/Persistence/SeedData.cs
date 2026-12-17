using Microsoft.EntityFrameworkCore;
using Pantrymancer.Domain.Entities;

namespace Pantrymancer.Infrastructure.Persistence;

/// <summary>
/// Starter catalog data, inserted by the migration (EF Core "HasData").
/// IDs are hard-coded because HasData needs stable keys to work out
/// inserts/updates/deletes between migrations.
/// </summary>
/// <remarks>
/// To change seed data: edit this file, then add a new migration
/// (<c>dotnet ef migrations add &lt;Name&gt; ...</c>). EF generates the INSERT/UPDATE/DELETE statements.
/// </remarks>
internal static class SeedData
{
    // Cuisine ids
    private const int American = 1, Southern = 2, Creole = 3, Cajun = 4,
        Mexican = 5, EastAsian = 6, Korean = 7, Japanese = 8;

    // Ingredient ids
    private const int Avocado = 1, Lime = 2, Onion = 3, Tomato = 4, Cilantro = 5,
        CornTortillas = 6, GroundBeef = 7, HamburgerBuns = 8, Lettuce = 9, Rice = 10,
        Andouille = 11, Shrimp = 12, Okra = 13, BellPepper = 14, Celery = 15,
        Flour = 16, CannedTomatoes = 17, Kimchi = 18, Gochujang = 19, Egg = 20, Salt = 21;

    // Dish ids
    private const int Guacamole = 1, BeefTacos = 2, Hamburger = 3, Gumbo = 4,
        CreoleGumbo = 5, CajunGumbo = 6, KimchiFriedRice = 7;

    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cuisine>().HasData(
            new Cuisine { Id = American, Name = "American" },
            new Cuisine { Id = Southern, Name = "Southern", ParentCuisineId = American },
            new Cuisine { Id = Creole, Name = "Creole", ParentCuisineId = Southern },
            new Cuisine { Id = Cajun, Name = "Cajun", ParentCuisineId = Southern },
            new Cuisine { Id = Mexican, Name = "Mexican" },
            new Cuisine { Id = EastAsian, Name = "East Asian" },
            new Cuisine { Id = Korean, Name = "Korean", ParentCuisineId = EastAsian },
            new Cuisine { Id = Japanese, Name = "Japanese", ParentCuisineId = EastAsian });

        modelBuilder.Entity<Ingredient>().HasData(
            Ing(Avocado, "Avocado", IngredientCategory.Produce, 4),
            Ing(Lime, "Lime", IngredientCategory.Produce, 21),
            Ing(Onion, "Onion", IngredientCategory.Produce, 30),
            Ing(Tomato, "Tomato", IngredientCategory.Produce, 7),
            Ing(Cilantro, "Cilantro", IngredientCategory.Produce, 7),
            Ing(CornTortillas, "Corn Tortillas", IngredientCategory.Grain, 14),
            Ing(GroundBeef, "Ground Beef", IngredientCategory.Meat, 2),
            Ing(HamburgerBuns, "Hamburger Buns", IngredientCategory.Grain, 7),
            Ing(Lettuce, "Lettuce", IngredientCategory.Produce, 7),
            Ing(Rice, "Rice", IngredientCategory.Grain, null),
            Ing(Andouille, "Andouille Sausage", IngredientCategory.Meat, 14),
            Ing(Shrimp, "Shrimp", IngredientCategory.Seafood, 2),
            Ing(Okra, "Okra", IngredientCategory.Produce, 5),
            Ing(BellPepper, "Bell Pepper", IngredientCategory.Produce, 7),
            Ing(Celery, "Celery", IngredientCategory.Produce, 14),
            Ing(Flour, "All-Purpose Flour", IngredientCategory.Baking, null),
            Ing(CannedTomatoes, "Canned Tomatoes", IngredientCategory.Canned, null),
            Ing(Kimchi, "Kimchi", IngredientCategory.Condiment, 60),
            Ing(Gochujang, "Gochujang", IngredientCategory.Condiment, null),
            Ing(Egg, "Egg", IngredientCategory.Dairy, 28),
            Ing(Salt, "Salt", IngredientCategory.Spice, null));

        modelBuilder.Entity<Dish>().HasData(
            new Dish { Id = Guacamole, Name = "Guacamole", CuisineId = Mexican,
                Description = "Mashed avocado dip. Also used as a component of tacos." },
            new Dish { Id = BeefTacos, Name = "Beef Tacos", CuisineId = Mexican,
                Description = "Shows a dish that uses another dish (guacamole) as an ingredient." },
            new Dish { Id = Hamburger, Name = "Hamburger", CuisineId = American,
                Description = "Shows optional ingredients (lettuce, tomato)." },
            new Dish { Id = Gumbo, Name = "Gumbo", CuisineId = Southern,
                Description = "Parent dish for regional variants." },
            new Dish { Id = CreoleGumbo, Name = "Creole Gumbo", CuisineId = Creole, ParentDishId = Gumbo,
                Description = "New Orleans style, with tomatoes and seafood." },
            new Dish { Id = CajunGumbo, Name = "Cajun Gumbo", CuisineId = Cajun, ParentDishId = Gumbo,
                Description = "Country style, dark roux, no tomatoes." },
            new Dish { Id = KimchiFriedRice, Name = "Kimchi Fried Rice", CuisineId = Korean });

        var id = 0;
        DishComponent I(int dishId, int ingredientId, bool optional = false) =>
            new() { Id = ++id, DishId = dishId, IngredientId = ingredientId, IsOptional = optional };
        DishComponent D(int dishId, int componentDishId, bool optional = false) =>
            new() { Id = ++id, DishId = dishId, ComponentDishId = componentDishId, IsOptional = optional };

        modelBuilder.Entity<DishComponent>().HasData(
            // Guacamole
            I(Guacamole, Avocado), I(Guacamole, Lime), I(Guacamole, Onion), I(Guacamole, Salt),
            I(Guacamole, Cilantro, optional: true), I(Guacamole, Tomato, optional: true),
            // Beef Tacos (note the sub-dish)
            I(BeefTacos, CornTortillas), I(BeefTacos, GroundBeef), I(BeefTacos, Onion),
            D(BeefTacos, Guacamole), I(BeefTacos, Lettuce, optional: true),
            // Hamburger
            I(Hamburger, HamburgerBuns), I(Hamburger, GroundBeef),
            I(Hamburger, Lettuce, optional: true), I(Hamburger, Tomato, optional: true),
            // Creole Gumbo
            I(CreoleGumbo, Flour), I(CreoleGumbo, Okra), I(CreoleGumbo, Onion), I(CreoleGumbo, BellPepper),
            I(CreoleGumbo, Celery), I(CreoleGumbo, Andouille), I(CreoleGumbo, Shrimp),
            I(CreoleGumbo, CannedTomatoes), I(CreoleGumbo, Rice),
            // Cajun Gumbo
            I(CajunGumbo, Flour), I(CajunGumbo, Onion), I(CajunGumbo, BellPepper), I(CajunGumbo, Celery),
            I(CajunGumbo, Andouille), I(CajunGumbo, Rice), I(CajunGumbo, Okra, optional: true),
            // Kimchi Fried Rice
            I(KimchiFriedRice, Rice), I(KimchiFriedRice, Kimchi), I(KimchiFriedRice, Egg),
            I(KimchiFriedRice, Gochujang, optional: true));
    }

    private static Ingredient Ing(int id, string name, IngredientCategory category, int? shelfLifeDays) =>
        new() { Id = id, Name = name, Category = category, DefaultShelfLifeDays = shelfLifeDays };
}
