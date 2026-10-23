using E_project.Services.DonationSettings;

namespace E_project.Services;

/// <summary>
/// The Admin Donation settings page (DESIGN 8.5; TASKS P5-05). One record holds the quick amount buttons and
/// the two limits, and the donation page and the cause details page already read their values from it, so a
/// save changes both without any other code.
/// </summary>
public interface IAdminDonationSettingsService
{
    /// <summary>
    /// The stored record, or the seeded defaults when the database has none yet, so the page always has
    /// something to show (the donation service uses the same defaults).
    /// </summary>
    Task<AdminDonationSettings> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves the single record, creating it when the database has none. The caller has already validated
    /// and sorted the list (DESIGN 8.5: validation of the amount list).
    /// </summary>
    Task SaveAsync(AdminDonationSettingsInput input, CancellationToken cancellationToken = default);
}
