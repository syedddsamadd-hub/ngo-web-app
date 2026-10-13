using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>
/// Column lengths, money precision, restricted deletes, and filter index for
/// <see cref="Cause"/> (ARCHITECTURE Sections 28.2 and 28.5).
/// </summary>
public class CauseConfiguration : IEntityTypeConfiguration<Cause>
{
    public void Configure(EntityTypeBuilder<Cause> builder)
    {
        builder.Property(c => c.Name).IsRequired().HasMaxLength(150);
        builder.Property(c => c.Description).IsRequired().HasMaxLength(4000);
        builder.Property(c => c.HowItHelps).HasMaxLength(2000);
        builder.Property(c => c.TargetAmount).HasPrecision(18, 2);
        builder.Property(c => c.ImagePath).HasMaxLength(260);
        builder.Property(c => c.CreatedAtUtc).IsRequired();

        builder.HasOne(c => c.Ngo)
            .WithMany(n => n.Causes)
            .HasForeignKey(c => c.NgoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.CauseCategory)
            .WithMany(cc => cc.Causes)
            .HasForeignKey(c => c.CauseCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(c => new { c.IsActive, c.CauseCategoryId });
    }
}
