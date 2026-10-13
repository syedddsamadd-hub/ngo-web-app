using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>
/// Column lengths, money precision, unique reference, restricted deletes, and history index
/// for <see cref="Donation"/> (ARCHITECTURE Sections 28.2 and 28.5).
/// </summary>
public class DonationConfiguration : IEntityTypeConfiguration<Donation>
{
    public void Configure(EntityTypeBuilder<Donation> builder)
    {
        builder.Property(d => d.UserId).IsRequired();
        builder.Property(d => d.Amount).HasPrecision(18, 2);
        builder.Property(d => d.TransactionReference).IsRequired().HasMaxLength(40);
        builder.Property(d => d.CreatedAtUtc).IsRequired();

        builder.HasIndex(d => d.TransactionReference).IsUnique();
        builder.HasIndex(d => new { d.UserId, d.CreatedAtUtc });

        builder.HasOne(d => d.User)
            .WithMany(u => u.Donations)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.Cause)
            .WithMany(c => c.Donations)
            .HasForeignKey(d => d.CauseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
