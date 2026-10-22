using E_project.Services.Programs;

namespace E_project.Services;

/// <summary>
/// Programme participation interest (RULES Section 13; PRD Section 10; ARCHITECTURE Sections 27 and
/// 28.3). It is the only place interest is read or written, and every rule — the programme must exist,
/// be active, and be upcoming, and one user cannot hold two active submissions for it — lives here so
/// the controller stays a request/response layer.
/// </summary>
public interface IProgramInterestService
{
    /// <summary>
    /// The user's stored interest for the programme, or <c>null</c> when none exists. Withdrawn rows are
    /// returned so the page can offer the action again.
    /// </summary>
    Task<ProgramInterestState?> GetForUserAsync(
        int programId,
        string userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Records the user's interest for an eligible upcoming programme. An existing withdrawn row is set
    /// back to Active instead of creating a second one (ARCHITECTURE Section 28.3), and an existing
    /// active row is reported as <see cref="ProgramInterestOutcome.AlreadySent"/> without a write.
    /// </summary>
    Task<ProgramInterestOutcome> ShowInterestAsync(
        int programId,
        string userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// The signed-in user's own active interests, newest first, 10 per page (DESIGN 7.4;
    /// ARCHITECTURE Sections 26.2 and 29). Only this user's rows are read, and a withdrawn interest or an
    /// inactive programme is left out because neither can be opened or acted on from the page.
    /// </summary>
    Task<ProgramInterestListing> GetMyProgramsAsync(
        string userId,
        int page,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Withdraws the user's active interest in an upcoming programme (PRD Section 10; DESIGN 7.4). The
    /// row is kept and set to Withdrawn with a timestamp, so the interest can be shown again later.
    /// </summary>
    Task<ProgramInterestWithdrawOutcome> WithdrawAsync(
        int programId,
        string userId,
        CancellationToken cancellationToken = default);
}
