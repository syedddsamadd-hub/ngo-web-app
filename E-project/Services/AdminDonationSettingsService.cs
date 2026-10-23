using System.Globalization;
using E_project.Data;
using E_project.Models;
using E_project.Services.DonationSettings;
using Microsoft.EntityFrameworkCore;

namespace E_project.Services;

/// <summary>
/// The Admin Donation settings page (DESIGN 8.5; TASKS P5-05). The single <see cref="DonationSetting"/> record
/// is the one source the donation page and the cause details page already read, so a save here changes both
/// without another write path.
/// </summary>
public sealed class AdminDonationSettingsService : IAdminDonationSettingsService
{
    /// <summary>
    /// The seeded defaults (PRD Section 9; DESIGN 8.5), used only when the database has no record yet. They
    /// match <c>DbInitializer</c> and the donation service's own fallbacks.
    /// </summary>
    private const decimal DefaultMinAmount = 100m;
    private const decimal DefaultMaxAmount = 500000m;

    private static readonly decimal[] DefaultPresetAmounts = { 500m, 1000m, 2500m, 5000m };

    private readonly AppDbContext _context;

    public AdminDonationSettingsService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<AdminDonationSettings> GetAsync(CancellationToken cancellationToken = default)
    {
        var setting = await _context.DonationSettings
            .AsNoTracking()
            .OrderBy(record => record.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (setting is null)
        {
            return new AdminDonationSettings(
                DefaultMinAmount,
                DefaultMaxAmount,
                DefaultPresetAmounts,
                UpdatedAtUtc: null);
        }

        return new AdminDonationSettings(
            setting.MinAmount,
            setting.MaxAmount,
            ParsePresets(setting.PresetAmounts),
            setting.UpdatedAtUtc);
    }

    /// <inheritdoc />
    public async Task SaveAsync(
        AdminDonationSettingsInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var setting = await _context.DonationSettings
            .OrderBy(record => record.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (setting is null)
        {
            // A fresh database: the page's first save creates the single record rather than failing.
            setting = new DonationSetting();
            _context.DonationSettings.Add(setting);
        }

        setting.MinAmount = input.MinAmount;
        setting.MaxAmount = input.MaxAmount;
        setting.PresetAmounts = string.Join(
            ',',
            input.PresetAmounts.Select(amount =>
                amount.ToString("0.##", CultureInfo.InvariantCulture)));
        setting.UpdatedAtUtc = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Reads the stored list the same way the public pages do (split, positive values only, distinct,
    /// ascending), so a hand-edited row never produces a broken page.
    /// </summary>
    private static IReadOnlyList<decimal> ParsePresets(string value) =>
        (value ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(part => decimal.TryParse(
                part,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out var amount)
                ? amount
                : (decimal?)null)
            .Where(amount => amount is > 0m)
            .Select(amount => amount!.Value)
            .Distinct()
            .OrderBy(amount => amount)
            .ToList();
}
