namespace E_project.Models;

/// <summary>
/// Donation amount limits and preset buttons (ARCHITECTURE Sections 9 and 28.2).
/// A single record; seeded with MinAmount 100, MaxAmount 500000, and
/// PresetAmounts "500,1000,2500,5000".
/// </summary>
public class DonationSetting
{
    public int Id { get; set; }

    public decimal MinAmount { get; set; }

    public decimal MaxAmount { get; set; }

    /// <summary>Comma-separated positive amounts, validated before saving.</summary>
    public string PresetAmounts { get; set; } = string.Empty;

    public DateTimeOffset UpdatedAtUtc { get; set; }
}
