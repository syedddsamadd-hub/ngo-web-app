using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>Column length and unique name for <see cref="ProgramCategory"/> (ARCHITECTURE Section 28.3).</summary>
public class ProgramCategoryConfiguration : IEntityTypeConfiguration<ProgramCategory>
{
    public void Configure(EntityTypeBuilder<ProgramCategory> builder)
    {
        builder.Property(c => c.Name).IsRequired().HasMaxLength(80);
        builder.HasIndex(c => c.Name).IsUnique();
    }
}
