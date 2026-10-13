using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>
/// Column lengths, restricted deletes, and filter index for
/// <see cref="NgoProgram"/> (ARCHITECTURE Sections 28.3 and 28.5).
/// </summary>
public class NgoProgramConfiguration : IEntityTypeConfiguration<NgoProgram>
{
    public void Configure(EntityTypeBuilder<NgoProgram> builder)
    {
        builder.Property(p => p.Name).IsRequired().HasMaxLength(150);
        builder.Property(p => p.Overview).IsRequired().HasMaxLength(4000);
        builder.Property(p => p.Goals).IsRequired().HasMaxLength(2000);
        builder.Property(p => p.WhoItHelps).IsRequired().HasMaxLength(1000);
        builder.Property(p => p.Activities).IsRequired().HasMaxLength(2000);
        builder.Property(p => p.Location).IsRequired().HasMaxLength(200);
        builder.Property(p => p.ImagePath).HasMaxLength(260);
        builder.Property(p => p.CreatedAtUtc).IsRequired();

        builder.HasOne(p => p.Ngo)
            .WithMany(n => n.Programs)
            .HasForeignKey(p => p.NgoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.ProgramCategory)
            .WithMany(c => c.Programs)
            .HasForeignKey(p => p.ProgramCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => new { p.IsActive, p.StartDate });
    }
}
