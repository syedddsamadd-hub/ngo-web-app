using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>Column lengths for <see cref="Testimonial"/> (ARCHITECTURE Section 28.4).</summary>
public class TestimonialConfiguration : IEntityTypeConfiguration<Testimonial>
{
    public void Configure(EntityTypeBuilder<Testimonial> builder)
    {
        builder.Property(t => t.AuthorName).IsRequired().HasMaxLength(100);
        builder.Property(t => t.RoleOrOrganization).IsRequired().HasMaxLength(120);
        builder.Property(t => t.Quote).IsRequired().HasMaxLength(240);
        builder.Property(t => t.AvatarPath).HasMaxLength(260);
        builder.Property(t => t.CreatedAtUtc).IsRequired();
    }
}
