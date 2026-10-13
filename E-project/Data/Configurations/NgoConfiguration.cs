using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>Column lengths for <see cref="NGO"/> (ARCHITECTURE Section 28.2).</summary>
public class NgoConfiguration : IEntityTypeConfiguration<NGO>
{
    public void Configure(EntityTypeBuilder<NGO> builder)
    {
        builder.Property(n => n.Name).IsRequired().HasMaxLength(150);
        builder.Property(n => n.Description).IsRequired().HasMaxLength(4000);
        builder.Property(n => n.LogoPath).HasMaxLength(260);
        builder.Property(n => n.CoverImagePath).HasMaxLength(260);
        builder.Property(n => n.ContactEmail).IsRequired().HasMaxLength(254);
        builder.Property(n => n.ContactPhone).IsRequired().HasMaxLength(20);
        builder.Property(n => n.Address).IsRequired().HasMaxLength(250);
        builder.Property(n => n.City).IsRequired().HasMaxLength(100);
        builder.Property(n => n.Province).IsRequired().HasMaxLength(100);
        builder.Property(n => n.RegistrationNumber).HasMaxLength(60);
        builder.Property(n => n.WebsiteUrl).HasMaxLength(260);
        builder.Property(n => n.CreatedAtUtc).IsRequired();
    }
}
