namespace E_project.ViewModels.Shared;

/// <summary>
/// One programme card (DESIGN 5): image, status and category chips, title, NGO name, the date and
/// location row, a clamped description, and the View details action. The address in
/// <paramref name="Url"/> is a list-row or section target, not the primary card action, so the title
/// itself is the link rather than a stretched one.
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
    string? Description = null)
{
    /// <summary>The status chip (DESIGN 5: Upcoming in the primary soft style, Completed neutral).</summary>
    public StatusBadgeModel Status => IsCompleted
        ? new StatusBadgeModel("Completed", StatusBadgeTone.Neutral)
        : new StatusBadgeModel("Upcoming", StatusBadgeTone.Upcoming);
}
