using E_project.Helpers;

namespace E_project.Services.Users;

/// <summary>
/// The list query of the Admin Users page (DESIGN 8.12): the search text, the optional registered date
/// range, and the requested page. The dates are Pakistan-time dates, the way the Admin entered them.
/// </summary>
/// <param name="Search">The name, email, or phone search text, or <c>null</c>.</param>
/// <param name="RegisteredFrom">The first registered date to include, or <c>null</c>.</param>
/// <param name="RegisteredTo">The last registered date to include, or <c>null</c>.</param>
/// <param name="Page">The requested page, one-based.</param>
public sealed record AdminUserQuery(
    string? Search,
    DateOnly? RegisteredFrom,
    DateOnly? RegisteredTo,
    int Page);

/// <summary>
/// One row of the read-only Admin Users list (DESIGN 8.12): name, email, phone, registered date, donations
/// count, and whether the profile is complete. It carries no password, hash, security stamp, or sign-in
/// token field, so those values can never reach the page.
/// </summary>
/// <param name="FullName">The registered full name.</param>
/// <param name="Email">The account email address, or an empty string when the account has none.</param>
/// <param name="PhoneNumber">The phone number, or <c>null</c> while the profile is incomplete.</param>
/// <param name="CreatedAtUtc">When the account was registered; the page shows the Pakistan-time date.</param>
/// <param name="DonationCount">Every donation record the account holds, whatever its status.</param>
/// <param name="ProfileComplete">True when the Complete Profile step has been saved.</param>
public sealed record AdminUserRow(
    string FullName,
    string Email,
    string? PhoneNumber,
    DateTimeOffset CreatedAtUtc,
    int DonationCount,
    bool ProfileComplete);

/// <summary>The Admin Users list: the requested page and the filters it was produced from.</summary>
/// <param name="Page">The paged rows.</param>
/// <param name="Search">The search text that produced the page, or <c>null</c>.</param>
/// <param name="RegisteredFrom">The first registered date that produced the page, or <c>null</c>.</param>
/// <param name="RegisteredTo">The last registered date that produced the page, or <c>null</c>.</param>
/// <param name="TotalUserCount">Every registered account, whatever the filters, so the page can tell
/// "no users yet" from "no matches".</param>
public sealed record AdminUserListing(
    PagedResult<AdminUserRow> Page,
    string? Search,
    DateOnly? RegisteredFrom,
    DateOnly? RegisteredTo,
    int TotalUserCount);
