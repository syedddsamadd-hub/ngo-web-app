using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>
/// Unique user/programme index and restricted deletes for
/// <see cref="ProgramInterest"/> (ARCHITECTURE Sections 28.3 and 28.5).
/// </summary>
public class ProgramInterestConfiguration : IEntityTypeConfiguration<ProgramInterest>
{
    public void Configure(EntityTypeBuilder<ProgramInterest> builder)
    {
        builder.Property(i => i.UserId).IsRequired();
        builder.Property(i => i.CreatedAtUtc).IsRequired();

        builder.HasIndex(i => new { i.UserId, i.ProgramId }).IsUnique();

        builder.HasOne(i => i.User)
            .WithMany(u => u.ProgramInterests)
            .HasForeignKey(i => i.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.Program)
            .WithMany(p => p.Interests)
            .HasForeignKey(i => i.ProgramId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
