using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pantrymancer.Domain.Entities;

namespace Pantrymancer.Infrastructure.Persistence.Configurations;

public class CuisineConfiguration : IEntityTypeConfiguration<Cuisine>
{
    public void Configure(EntityTypeBuilder<Cuisine> builder)
    {
        builder.Property(c => c.Name).HasMaxLength(100).IsRequired();
        builder.HasIndex(c => c.Name).IsUnique();

        // Self-referencing tree. Restrict = you can't delete a parent cuisine
        // while it still has sub-cuisines (avoids silently orphaning/deleting them).
        builder.HasOne(c => c.ParentCuisine)
            .WithMany(c => c.SubCuisines)
            .HasForeignKey(c => c.ParentCuisineId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
