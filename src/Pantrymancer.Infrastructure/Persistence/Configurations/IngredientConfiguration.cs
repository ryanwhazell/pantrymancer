using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pantrymancer.Domain.Entities;

namespace Pantrymancer.Infrastructure.Persistence.Configurations;

public class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.Property(i => i.Name).HasMaxLength(100).IsRequired();
        builder.HasIndex(i => i.Name).IsUnique();

        // Store the enum as text ("Produce") rather than a number (1).
        builder.Property(i => i.Category).HasConversion<string>().HasMaxLength(30);

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Ingredients_DefaultShelfLifeDays_Positive",
            "DefaultShelfLifeDays IS NULL OR DefaultShelfLifeDays > 0"));
    }
}
