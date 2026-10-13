using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>Column lengths for <see cref="Milestone"/> (ARCHITECTURE Section 28.4).</summary>
public class MilestoneConfiguration : IEntityTypeConfiguration<Milestone>
{
    public void Configure(EntityTypeBuilder<Milestone> builder)
    {
        builder.Property(m => m.Title).IsRequired().HasMaxLength(120);
        builder.Property(m => m.Description).IsRequired().HasMaxLength(300);
    }
}
