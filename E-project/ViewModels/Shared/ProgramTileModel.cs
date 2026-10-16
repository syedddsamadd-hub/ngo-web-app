namespace E_project.ViewModels.Shared;

/// <summary>
/// One programme tile, as used by "Programmes by area" on the Home and Programme pages
/// (DESIGN 5): image, a chip carrying a date or <c>Completed</c>, the programme name, and the NGO name.
/// </summary>
/// <param name="Name">The programme name, shown as the tile's link on hover.</param>
/// <param name="Url">The programme details destination, built by the caller.</param>
/// <param name="StatusText">The chip text: a date for upcoming programmes, <c>Completed</c> otherwise.</param>
/// <param name="IsCompleted">Selects the neutral chip style; the text still carries the meaning.</param>
/// <param name="ImageAlt">Alt text for the tile image; empty (or null) when it is decorative.</param>
public sealed record ProgramTileModel(
    string Name,
    string Url,
    string? ImageUrl = null,
    string? StatusText = null,
    bool IsCompleted = false,
    string? NgoName = null,
    string? ImageAlt = null)
{
    /// <summary>The chip, or <c>null</c> when the caller supplied no status (DESIGN 5).</summary>
    public StatusBadgeModel? Status => string.IsNullOrWhiteSpace(StatusText)
        ? null
        : new StatusBadgeModel(StatusText, IsCompleted ? StatusBadgeTone.Neutral : StatusBadgeTone.Upcoming);

    /// <summary>Programme name plus the chip text, for the link's accessible name (DESIGN 5).</summary>
    public string AccessibleName => Status is null ? Name : $"{Name}, {Status.Text}";
}
