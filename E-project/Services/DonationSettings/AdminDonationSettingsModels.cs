namespace E_project.Services.DonationSettings;

/// <summary>
/// The single donation-amount record as the Admin page needs it (DESIGN 8.5; ARCHITECTURE 28.2).
/// </summary>
/// <param name="MinAmount">The smallest amount a donation may use.</param>
/// <param name="MaxAmount">The largest amount a donation may use.</param>
/// <param name="PresetAmounts">The quick amount buttons, ascending.</param>
/// <param name="UpdatedAtUtc">When the record was last saved, or <c>null</c> before it is first written.</param>
public sealed record AdminDonationSettings(
    decimal MinAmount,
    decimal MaxAmount,
    IReadOnlyList<decimal> PresetAmounts,
    DateTimeOffset? UpdatedAtUtc);

/// <summary>
/// The values one Admin donation-settings submission carries. The list is already validated and sorted by
/// the page model, so the service stores it as the comma-separated string the public pages read.
/// </summary>
/// <param name="MinAmount">The smallest amount a donation may use.</param>
/// <param name="MaxAmount">The largest amount a donation may use.</param>
/// <param name="PresetAmounts">The quick amount buttons, ascending.</param>
public sealed record AdminDonationSettingsInput(
    decimal MinAmount,
    decimal MaxAmount,
    IReadOnlyList<decimal> PresetAmounts);
