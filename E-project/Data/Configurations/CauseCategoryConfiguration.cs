using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>Column lengths and unique name for <see cref="CauseCategory"/> (ARCHITECTURE Section 28.2).</summary>
public class CauseCategoryConfiguration : IEntityTypeConfiguration<CauseCategory>
{
    public void Configure(EntityTypeBuilder<CauseCategory> builder)
    {
        builder.Property(c => c.Name).IsRequired().HasMaxLength(80);
        builder.Property(c => c.IconKey).IsRequired().HasMaxLength(40);
        builder.HasIndex(c => c.Name).IsUnique();
    }
}
