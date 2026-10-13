using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>Column lengths for the single <see cref="SiteContact"/> record (ARCHITECTURE Section 28.4).</summary>
public class SiteContactConfiguration : IEntityTypeConfiguration<SiteContact>
{
    public void Configure(EntityTypeBuilder<SiteContact> builder)
    {
        builder.Property(c => c.Address).IsRequired().HasMaxLength(250);
        builder.Property(c => c.Email).IsRequired().HasMaxLength(254);
        builder.Property(c => c.Phone).IsRequired().HasMaxLength(30);
        builder.Property(c => c.OfficeHours).IsRequired().HasMaxLength(120);
        builder.Property(c => c.UpdatedAtUtc).IsRequired();
    }
}
