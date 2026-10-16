namespace E_project.ViewModels.Shared;

/// <summary>
/// One story card (DESIGN 5): image, title, the organisation and month disclosure, a short line, and a
/// "Learn more about {title}" action. The whole card is one link.
/// </summary>
/// <param name="Title">The story heading, also used in the action's accessible name.</param>
/// <param name="Url">The story page destination, built by the caller.</param>
/// <param name="DisclosureIsPublic">
/// When true the disclosure is "from our public stories", otherwise "shared privately with signed-in
/// supporters" (DESIGN 5.2); the caller decides from the story's own visibility.
/// </param>
public sealed record StoryCardModel(
    string Title,
    string Url,
    string? ImageUrl = null,
    string? ImageAlt = null,
    string? NgoName = null,
    string? MonthYear = null,
    string? Description = null,
    bool DisclosureIsPublic = false)
{
    public string AccessibleName => $"Learn more about {Title}";

    /// <summary>The single line of attribution under the title (DESIGN 5).</summary>
    public string Disclosure
    {
        get
        {
            var source = DisclosureIsPublic
                ? "from our public stories"
                : "shared privately with signed-in supporters";
            return string.IsNullOrWhiteSpace(NgoName)
                ? $"A story {source}"
                : $"{NgoName} - {source}";
        }
    }
}
