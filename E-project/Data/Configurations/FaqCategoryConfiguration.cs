using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>Column length for <see cref="FaqCategory"/> (ARCHITECTURE Section 28.4).</summary>
public class FaqCategoryConfiguration : IEntityTypeConfiguration<FaqCategory>
{
    public void Configure(EntityTypeBuilder<FaqCategory> builder)
    {
        builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
    }
}
