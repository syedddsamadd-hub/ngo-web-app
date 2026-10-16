namespace E_project.ViewModels.Shared;

/// <summary>
/// One programme card (DESIGN 6.8): image, status and category chips, title, NGO name, the date and
/// location row, a clamped description, and the View details action. Following DESIGN 6.8 the
/// "View details" button is the real link and is stretched over the whole card, with the programme
/// title in its accessible name; the title is not a second link.
/// </summary>
/// <param name="Title">The programme title (<c>h3</c>).</param>
/// <param name="Url">The programme details destination, built by the caller.</param>
/// <param name="IsCompleted">Selects the neutral "Completed" chip; upcoming programmes are "Upcoming".</param>
/// <param name="DateRangeText">The date range, for example "12 March 2026 - 30 April 2026".</param>
public sealed record ProgramCardModel(
    string Title,
    string Url,
    bool IsCompleted = false,
    string? ImageUrl = null,
    string? CategoryName = null,
    string? NgoName = null,
    string? DateRangeText = null,
    string? Location = null,
    string? Description = null,
    string? ImageAlt = null)
{
    /// <summary>The accessible name of the stretched "View details" link (DESIGN 6.8).</summary>
    public string DetailsLabel => $"View details: {Title}";

    /// <summary>The status chip (DESIGN 5: Upcoming in the primary soft style, Completed neutral).</summary>
    public StatusBadgeModel Status => IsCompleted
        ? new StatusBadgeModel("Completed", StatusBadgeTone.Neutral)
        : new StatusBadgeModel("Upcoming", StatusBadgeTone.Upcoming);
}
