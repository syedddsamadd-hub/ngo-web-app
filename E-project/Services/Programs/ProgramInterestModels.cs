using E_project.Helpers;
using E_project.Models;

namespace E_project.Services.Programs;

/// <summary>
/// What <c>ShowInterestAsync</c> did (ARCHITECTURE Sections 27 and 28.3; PRD Section 10). The
/// controller turns every outcome into the matching DESIGN 6.9 participation-card state, so no copy
/// or rule is decided in the view.
/// </summary>
public enum ProgramInterestOutcome
{
    /// <summary>The interest was recorded (new, or re-shown after a withdrawal).</summary>
    Sent,

    /// <summary>An active interest already exists; nothing was written a second time.</summary>
    AlreadySent,

    /// <summary>The programme is missing, inactive, or belongs to an inactive NGO.</summary>
    NotFound,

    /// <summary>The programme has already started, so it no longer accepts interest.</summary>
    Ended
}

/// <summary>
/// The signed-in user's stored interest for one programme, when one exists. A withdrawn interest is
/// returned too, so the page can offer the action again (PRD Section 10).
/// </summary>
/// <param name="Status">Active or Withdrawn.</param>
/// <param name="CreatedAtUtc">When the interest was first recorded; shown as "Interest sent on".</param>
public sealed record ProgramInterestState(ProgramInterestStatus Status, DateTimeOffset CreatedAtUtc);

/// <summary>
/// One row of My Programs (DESIGN 7.4): the programme the user is interested in, its NGO, the dates and
/// place, the image, and when the interest was first recorded. A withdrawn interest is not listed.
/// </summary>
/// <param name="ProgramId">The programme key, used by the details and withdraw links.</param>
/// <param name="Name">The programme title.</param>
/// <param name="NgoName">The NGO that runs the programme, shown under the title.</param>
/// <param name="StartDate">The first day, which decides Upcoming against Completed.</param>
/// <param name="EndDate">The last day, or <c>null</c> for a single-day or open-ended programme.</param>
/// <param name="Location">The place shown with the dates.</param>
/// <param name="ImagePath">The stored programme image, or <c>null</c> for the placeholder.</param>
/// <param name="CreatedAtUtc">When the interest was first recorded, shown as "Interest sent on".</param>
public sealed record ProgramInterestListItem(
    int ProgramId,
    string Name,
    string NgoName,
    DateOnly StartDate,
    DateOnly? EndDate,
    string Location,
    string? ImagePath,
    DateTimeOffset CreatedAtUtc);

/// <summary>The My Programs page (DESIGN 7.4): the signed-in user's active interests, 10 per page.</summary>
/// <param name="Items">The rows on the requested page, newest interest first.</param>
public sealed record ProgramInterestListing(PagedResult<ProgramInterestListItem> Items);

/// <summary>
/// What <c>WithdrawAsync</c> did (PRD Section 10; DESIGN 7.4). Withdrawing never deletes the row: it
/// sets the stored status to Withdrawn and stamps the time (ARCHITECTURE Section 28.3).
/// </summary>
public enum ProgramInterestWithdrawOutcome
{
    /// <summary>The interest is now Withdrawn.</summary>
    Withdrawn,

    /// <summary>There is no such programme, or it is inactive (RULES Section 9.2: behave as missing).</summary>
    NotFound,

    /// <summary>The user holds no active interest for the programme (already withdrawn, or never sent).</summary>
    NotInterested,

    /// <summary>The programme has already started, so its interest can no longer be withdrawn.</summary>
    Ended
}
