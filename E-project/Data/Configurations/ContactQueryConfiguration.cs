using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>
/// Column lengths, restricted deletes for both user links, and the status filter index for
/// <see cref="ContactQuery"/> (ARCHITECTURE Sections 28.4 and 28.5).
/// </summary>
public class ContactQueryConfiguration : IEntityTypeConfiguration<ContactQuery>
{
    public void Configure(EntityTypeBuilder<ContactQuery> builder)
    {
        builder.Property(q => q.Name).IsRequired().HasMaxLength(100);
        builder.Property(q => q.Email).IsRequired().HasMaxLength(254);
        builder.Property(q => q.Phone).HasMaxLength(20);
        builder.Property(q => q.Subject).IsRequired().HasMaxLength(150);
        builder.Property(q => q.Message).IsRequired().HasMaxLength(2000);
        builder.Property(q => q.ReplyText).HasMaxLength(4000);
        builder.Property(q => q.CreatedAtUtc).IsRequired();

        builder.HasIndex(q => new { q.Status, q.CreatedAtUtc });

        builder.HasOne(q => q.User)
            .WithMany(u => u.ContactQueries)
            .HasForeignKey(q => q.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(q => q.RepliedByUser)
            .WithMany()
            .HasForeignKey(q => q.RepliedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
