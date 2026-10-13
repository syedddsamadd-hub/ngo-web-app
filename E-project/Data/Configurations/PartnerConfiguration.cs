using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>Column lengths for <see cref="Partner"/> (ARCHITECTURE Section 28.4).</summary>
public class PartnerConfiguration : IEntityTypeConfiguration<Partner>
{
    public void Configure(EntityTypeBuilder<Partner> builder)
    {
        builder.Property(p => p.Name).IsRequired().HasMaxLength(150);
        builder.Property(p => p.LogoPath).IsRequired().HasMaxLength(260);
        builder.Property(p => p.WebsiteUrl).HasMaxLength(260);
        builder.Property(p => p.Description).IsRequired().HasMaxLength(500);
        builder.Property(p => p.PartnershipType).IsRequired().HasMaxLength(60);
        builder.Property(p => p.CreatedAtUtc).IsRequired();
    }
}
