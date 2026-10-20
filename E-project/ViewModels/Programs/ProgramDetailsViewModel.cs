using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Programs;

/// <summary>
/// The Programme Details page (DESIGN 6.9): breadcrumb and title block, the programme body in the main
/// column, the key facts and participation cards in the sticky aside (the participation card comes
/// first on mobile so the action stays visible), and up to three more programmes from the same NGO.
/// The participation state is decided by the controller; the view only renders it.
/// </summary>
public sealed class ProgramDetailsViewModel
{
    /// <summary>The programme key, used by the interest form.</summary>
    public required int ProgrammeId { get; init; }

    /// <summary>The programme title, rendered as the page <c>h1</c>.</summary>
    public required string Name { get; init; }

    /// <summary>Home &gt; Programmes &gt; title (DESIGN 6.9).</summary>
    public required IReadOnlyList<BreadcrumbItem> Breadcrumbs { get; init; }

    public required string CategoryName { get; init; }

    /// <summary>True when the programme has started, which is the Design's "ended" case.</summary>
    public required bool IsCompleted { get; init; }

    /// <summary>The "Upcoming"/"Completed" chip (DESIGN 5 and 9.4).</summary>
    public StatusBadgeModel Status => IsCompleted
        ? new StatusBadgeModel("Completed", StatusBadgeTone.Neutral)
        : new StatusBadgeModel("Upcoming", StatusBadgeTone.Upcoming);

    /// <summary>The same status as the key facts card shows it.</summary>
    public string StatusText => IsCompleted ? "Completed" : "Upcoming";

    public required string NgoName { get; init; }

    /// <summary>The NGO details destination, built by the controller (TASKS P3-05).</summary>
    public required string NgoUrl { get; init; }

    public string? NgoLogoUrl { get; init; }

    /// <summary>The two letters shown when the NGO has no logo (DESIGN 5).</summary>
    public string NgoInitials
    {
        get
        {
            var words = NgoName.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            return words.Length switch
            {
                0 => "?",
                1 => words[0][..Math.Min(2, words[0].Length)].ToUpperInvariant(),
                _ => $"{char.ToUpperInvariant(words[0][0])}{char.ToUpperInvariant(words[1][0])}"
            };
        }
    }

    public string? ImageUrl { get; init; }

    public required string Overview { get; init; }

    /// <summary>The "What we aim to do" checklist; the section is hidden when empty.</summary>
    public required IReadOnlyList<string> Goals { get; init; }

    public required string WhoItHelps { get; init; }

    /// <summary>The "Activities" list; the section is hidden when empty.</summary>
    public required IReadOnlyList<string> Activities { get; init; }

    /// <summary>The programme date range in the approved "12 Mar 2026" format (TASKS P0-09).</summary>
    public required string DateRangeText { get; init; }

    public required string Location { get; init; }

    public required IReadOnlyList<ProgramPhotoModel> Photos { get; init; }

    public required IReadOnlyList<ProgramCardModel> MorePrograms { get; init; }

    /// <summary>Which participation card DESIGN 6.9 shows, decided on the server.</summary>
    public required ProgramInterestCardState InterestState { get; init; }

    /// <summary>Login with this page as the local return URL (guest state).</summary>
    public required string LoginUrl { get; init; }

    /// <summary>
    /// My Programs (TASKS P4-05), built from routing so it resolves when that page lands; the same
    /// approach P3-03 used for its not-yet-built destinations.
    /// </summary>
    public required string MyProgramsUrl { get; init; }

    /// <summary>The Gallery page (TASKS P3-08), built from routing until it exists.</summary>
    public required string GalleryUrl { get; init; }

    /// <summary>The Help Centre query form with the design's anchor (DESIGN 6.9).</summary>
    public required string RaiseQueryUrl { get; init; }

    /// <summary>"20 Oct 2026" for the sent state; <c>null</c> in every other state.</summary>
    public string? InterestSentOnText { get; init; }

    public bool HasGoals => Goals.Count > 0;

    public bool HasWhoItHelps => !string.IsNullOrWhiteSpace(WhoItHelps);

    public bool HasActivities => Activities.Count > 0;

    public bool HasPhotos => Photos.Count > 0;

    public bool HasMorePrograms => MorePrograms.Count > 0;
}

/// <summary>
/// The four participation-card states DESIGN 6.9 approves. They are computed on the server
/// (ARCHITECTURE Section 27) from the programme status, the sign-in state, and the stored interest.
/// </summary>
public enum ProgramInterestCardState
{
    /// <summary>Guest, upcoming: a button that signs in and returns here.</summary>
    Guest,

    /// <summary>Signed in, upcoming, no active interest: the "I'm interested" POST.</summary>
    Eligible,

    /// <summary>Signed in with an active interest: the sent date, a disabled button, and My Programs.</summary>
    Sent,

    /// <summary>Completed: the ended message and the Gallery link.</summary>
    Ended
}

/// <summary>
/// One programme photo (DESIGN 6.9): the image and its Gallery story destination. The story page is
/// TASKS P3-08, so the URL is built from routing and resolves when it lands.
/// </summary>
/// <param name="Id">The gallery item key.</param>
/// <param name="Title">The story title, also the image's alternative text.</param>
/// <param name="ImageUrl">The stored relative image path.</param>
/// <param name="Url">The Gallery story destination.</param>
public sealed record ProgramPhotoModel(int Id, string Title, string ImageUrl, string Url);
