using E_project.ViewModels.Shared;

namespace E_project.ViewModels.MyAccount;

/// <summary>
/// One programme in My Programs (DESIGN 7.4): the thumbnail and title with the NGO, the dates and place,
/// the Upcoming or Completed chip, when the interest was sent, and the two actions (view the programme,
/// and withdraw while it is upcoming).
/// </summary>
/// <param name="ProgramId">The programme key.</param>
/// <param name="Name">The programme title.</param>
/// <param name="NgoName">The NGO that runs the programme.</param>
/// <param name="ImageUrl">The stored image, or <c>null</c> for the placeholder tile.</param>
/// <param name="DateRangeText">"12 Mar 2026" or "12 Mar 2026 - 30 Apr 2026".</param>
/// <param name="Location">The programme place.</param>
/// <param name="Status">The Upcoming or Completed chip (DESIGN 9.4).</param>
/// <param name="InterestSentOnText">"Interest sent on 20 Oct 2026" (Pakistan time).</param>
/// <param name="ProgramUrl">The programme details page.</param>
/// <param name="Confirm">
/// The dialog that guards the withdrawal, present only while the programme is upcoming; a completed
/// programme therefore offers the view action alone (DESIGN 7.4).
/// </param>
public sealed record MyProgramRowModel(
    int ProgramId,
    string Name,
    string NgoName,
    string? ImageUrl,
    string DateRangeText,
    string Location,
    StatusBadgeModel Status,
    string InterestSentOnText,
    string ProgramUrl,
    ConfirmModalModel? Confirm);

/// <summary>
/// My Programs (DESIGN 7.4): the helper line, the paged list of the signed-in user's active interests,
/// the withdrawal dialogs, and the empty state.
/// </summary>
public sealed class MyProgramsViewModel
{
    /// <summary>The shared account navigation's user summary.</summary>
    public required AccountNavViewModel Navigation { get; init; }

    /// <summary>The rows on this page, newest interest first.</summary>
    public required IReadOnlyList<MyProgramRowModel> Rows { get; init; }

    /// <summary>Pagination for the list (10 per page).</summary>
    public required PaginationModel Pagination { get; init; }

    /// <summary>True when the user has no active interest, which shows the empty state.</summary>
    public required bool IsEmpty { get; init; }

    /// <summary>The "Browse programmes" destination of the empty state.</summary>
    public required string BrowseUrl { get; init; }

    /// <summary>DESIGN 7.4's helper line above the list.</summary>
    public string HelperText => "Showing interest is not a registration. The organizers may contact you.";
}
