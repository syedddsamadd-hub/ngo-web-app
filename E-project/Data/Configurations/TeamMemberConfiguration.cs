using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>Column lengths for <see cref="TeamMember"/> (ARCHITECTURE Section 28.4).</summary>
public class TeamMemberConfiguration : IEntityTypeConfiguration<TeamMember>
{
    public void Configure(EntityTypeBuilder<TeamMember> builder)
    {
        builder.Property(t => t.Name).IsRequired().HasMaxLength(100);
        builder.Property(t => t.Role).IsRequired().HasMaxLength(100);
        builder.Property(t => t.Bio).IsRequired().HasMaxLength(300);
        builder.Property(t => t.PhotoPath).HasMaxLength(260);
        builder.Property(t => t.GroupName).IsRequired().HasMaxLength(60);
    }
}
