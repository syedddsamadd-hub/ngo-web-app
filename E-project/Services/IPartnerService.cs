using E_project.Services.Partners;

namespace E_project.Services;

/// <summary>
/// Reads the public Our Partners page (DESIGN 6.14; ARCHITECTURE Sections 10 and 27). Only active
/// partners are exposed, and the type filter is resolved against the types that actually exist, so a
/// hand-edited query string can never produce an empty page for no reason.
/// </summary>
public interface IPartnerService
{
    /// <summary>
    /// The active partners, optionally filtered by partnership type, plus the types offered as filter
    /// chips (DESIGN 6.14).
    /// </summary>
    /// <param name="type">The requested partnership type, or <c>null</c> for every partner.</param>
    /// <param name="cancellationToken">The request cancellation token.</param>
    Task<PartnerListing> GetListingAsync(string? type, CancellationToken cancellationToken = default);
}
