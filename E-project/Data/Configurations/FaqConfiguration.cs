using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>Column lengths and restricted delete for <see cref="Faq"/> (ARCHITECTURE Section 28.4).</summary>
public class FaqConfiguration : IEntityTypeConfiguration<Faq>
{
    public void Configure(EntityTypeBuilder<Faq> builder)
    {
        builder.Property(f => f.Question).IsRequired().HasMaxLength(200);
        builder.Property(f => f.Answer).IsRequired().HasMaxLength(2000);

        builder.HasOne(f => f.FaqCategory)
            .WithMany(c => c.Faqs)
            .HasForeignKey(f => f.FaqCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
