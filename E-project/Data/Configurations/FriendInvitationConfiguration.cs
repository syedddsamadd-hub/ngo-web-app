using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>
/// Column lengths and restricted delete for
/// <see cref="FriendInvitation"/> (ARCHITECTURE Section 28.3).
/// </summary>
public class FriendInvitationConfiguration : IEntityTypeConfiguration<FriendInvitation>
{
    public void Configure(EntityTypeBuilder<FriendInvitation> builder)
    {
        builder.Property(f => f.SenderUserId).IsRequired();
        builder.Property(f => f.RecipientEmail).IsRequired().HasMaxLength(254);
        builder.Property(f => f.Message).HasMaxLength(300);
        builder.Property(f => f.CreatedAtUtc).IsRequired();

        builder.HasOne(f => f.SenderUser)
            .WithMany(u => u.FriendInvitations)
            .HasForeignKey(f => f.SenderUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
