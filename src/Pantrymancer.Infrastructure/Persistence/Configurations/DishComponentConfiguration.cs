using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pantrymancer.Domain.Entities;

namespace Pantrymancer.Infrastructure.Persistence.Configurations;

public class DishComponentConfiguration : IEntityTypeConfiguration<DishComponent>
{
    public void Configure(EntityTypeBuilder<DishComponent> builder)
    {
        // Dish -> its components. Deleting a dish deletes its ingredient list.
        builder.HasOne(dc => dc.Dish)
            .WithMany(d => d.Components)
            .HasForeignKey(dc => dc.DishId)
            .OnDelete(DeleteBehavior.Cascade);

        // Component that is a raw ingredient. Restrict: can't delete an
        // ingredient that a dish still uses.
        builder.HasOne(dc => dc.Ingredient)
            .WithMany()
            .HasForeignKey(dc => dc.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);

        // Component that is another dish (Guacamole inside Tacos). Restrict:
        // can't delete Guacamole while Tacos still needs it.
        builder.HasOne(dc => dc.ComponentDish)
            .WithMany(d => d.UsedIn)
            .HasForeignKey(dc => dc.ComponentDishId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable(t =>
        {
            // Exactly one of IngredientId / ComponentDishId must be set.
            t.HasCheckConstraint(
                "CK_DishComponents_ExactlyOneTarget",
                "(IngredientId IS NULL) <> (ComponentDishId IS NULL)");

            // A dish can't list itself as one of its own components.
            t.HasCheckConstraint(
                "CK_DishComponents_NotSelf",
                "ComponentDishId IS NULL OR ComponentDishId <> DishId");
        });

        // The same ingredient / sub-dish shouldn't appear twice in one dish.
        // (SQLite treats NULLs as distinct, so these only bite when the column is set.)
        builder.HasIndex(dc => new { dc.DishId, dc.IngredientId }).IsUnique();
        builder.HasIndex(dc => new { dc.DishId, dc.ComponentDishId }).IsUnique();
    }
}
