using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>
/// Unique lowercase email, unique token, and timestamps for
/// <see cref="NewsletterSubscriber"/> (ARCHITECTURE Sections 28.4 and 28.5).
/// The token length is an implementation limit that keeps the unique index within the
/// SQL Server key size.
/// </summary>
public class NewsletterSubscriberConfiguration : IEntityTypeConfiguration<NewsletterSubscriber>
{
    public void Configure(EntityTypeBuilder<NewsletterSubscriber> builder)
    {
        builder.Property(s => s.Email).IsRequired().HasMaxLength(254);
        builder.Property(s => s.UnsubscribeToken).IsRequired().HasMaxLength(64);
        builder.Property(s => s.SubscribedAtUtc).IsRequired();

        builder.HasIndex(s => s.Email).IsUnique();
        builder.HasIndex(s => s.UnsubscribeToken).IsUnique();
    }
}
