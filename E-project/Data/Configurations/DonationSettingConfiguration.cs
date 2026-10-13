using E_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_project.Data.Configurations;

/// <summary>Money precision for the single <see cref="DonationSetting"/> record (ARCHITECTURE Section 28.2).</summary>
public class DonationSettingConfiguration : IEntityTypeConfiguration<DonationSetting>
{
    public void Configure(EntityTypeBuilder<DonationSetting> builder)
    {
        builder.Property(s => s.MinAmount).HasPrecision(18, 2);
        builder.Property(s => s.MaxAmount).HasPrecision(18, 2);
        builder.Property(s => s.PresetAmounts).IsRequired();
        builder.Property(s => s.UpdatedAtUtc).IsRequired();
    }
}
