using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pantrymancer.Domain.Entities;

namespace Pantrymancer.Infrastructure.Persistence.Configurations;

public class DishConfiguration : IEntityTypeConfiguration<Dish>
{
    public void Configure(EntityTypeBuilder<Dish> builder)
    {
        builder.Property(d => d.Name).HasMaxLength(150).IsRequired();
        builder.HasIndex(d => d.Name).IsUnique();
        builder.Property(d => d.Description).HasMaxLength(1000);

        // Deleting a cuisine leaves its dishes in place, just uncategorised.
        builder.HasOne(d => d.Cuisine)
            .WithMany(c => c.Dishes)
            .HasForeignKey(d => d.CuisineId)
            .OnDelete(DeleteBehavior.SetNull);

        // Regional variants (Gumbo -> Creole Gumbo). Restrict so a parent dish
        // can't be deleted out from under its variants.
        builder.HasOne(d => d.ParentDish)
            .WithMany(d => d.Variants)
            .HasForeignKey(d => d.ParentDishId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
