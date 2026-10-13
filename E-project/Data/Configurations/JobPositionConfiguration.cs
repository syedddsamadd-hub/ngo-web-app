using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>Column lengths for <see cref="JobPosition"/> (ARCHITECTURE Section 28.4).</summary>
public class JobPositionConfiguration : IEntityTypeConfiguration<JobPosition>
{
    public void Configure(EntityTypeBuilder<JobPosition> builder)
    {
        builder.Property(j => j.Title).IsRequired().HasMaxLength(120);
        builder.Property(j => j.EmploymentType).IsRequired().HasMaxLength(40);
        builder.Property(j => j.Location).IsRequired().HasMaxLength(100);
        builder.Property(j => j.Summary).IsRequired().HasMaxLength(500);
    }
}
