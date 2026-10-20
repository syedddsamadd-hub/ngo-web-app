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
