using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>
/// Column lengths and restricted deletes for
/// <see cref="GalleryItem"/> (ARCHITECTURE Section 28.4).
/// </summary>
public class GalleryItemConfiguration : IEntityTypeConfiguration<GalleryItem>
{
    public void Configure(EntityTypeBuilder<GalleryItem> builder)
    {
        builder.Property(g => g.Title).IsRequired().HasMaxLength(150);
        builder.Property(g => g.ShortDescription).IsRequired().HasMaxLength(200);
        builder.Property(g => g.DetailedDescription).IsRequired().HasMaxLength(4000);
        builder.Property(g => g.Location).IsRequired().HasMaxLength(200);
        builder.Property(g => g.ImagePath).IsRequired().HasMaxLength(260);
        builder.Property(g => g.CreatedAtUtc).IsRequired();

        builder.HasOne(g => g.Ngo)
            .WithMany(n => n.GalleryItems)
            .HasForeignKey(g => g.NgoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(g => g.Program)
            .WithMany(p => p.GalleryItems)
            .HasForeignKey(g => g.ProgramId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
