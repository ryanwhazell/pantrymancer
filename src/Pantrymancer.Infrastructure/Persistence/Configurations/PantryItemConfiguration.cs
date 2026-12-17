using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pantrymancer.Domain.Entities;

namespace Pantrymancer.Infrastructure.Persistence.Configurations;

public class PantryItemConfiguration : IEntityTypeConfiguration<PantryItem>
{
    public void Configure(EntityTypeBuilder<PantryItem> builder)
    {
        // Sized for an ASP.NET Identity user id (a GUID string).
        builder.Property(p => p.OwnerId).HasMaxLength(450);
        builder.HasIndex(p => p.OwnerId);

        builder.Property(p => p.Notes).HasMaxLength(500);

        builder.HasOne(p => p.Ingredient)
            .WithMany(i => i.PantryItems)
            .HasForeignKey(p => p.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);

        // Handy for "what's expiring soon?" queries.
        builder.HasIndex(p => p.ExpiresOn);
    }
}
