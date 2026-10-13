using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>Column lengths and unique slug for <see cref="ContentPage"/> (ARCHITECTURE Section 28.4).</summary>
public class ContentPageConfiguration : IEntityTypeConfiguration<ContentPage>
{
    public void Configure(EntityTypeBuilder<ContentPage> builder)
    {
        builder.Property(c => c.Slug).IsRequired().HasMaxLength(60);
        builder.Property(c => c.Title).IsRequired().HasMaxLength(150);
        builder.Property(c => c.Summary).IsRequired().HasMaxLength(300);
        builder.Property(c => c.Body).IsRequired().HasMaxLength(8000);
        builder.Property(c => c.UpdatedAtUtc).IsRequired();

        builder.HasIndex(c => c.Slug).IsUnique();
    }
}
