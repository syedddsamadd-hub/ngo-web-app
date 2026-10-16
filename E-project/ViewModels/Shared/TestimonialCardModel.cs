namespace E_project.ViewModels.Shared;

/// <summary>
/// One testimonial card (DESIGN 5): a pull quote with a decorative quotation mark, the author name and
/// role, and a 64px avatar. The quote is set in a <c>blockquote</c> with the author in a
/// <c>figcaption</c>.
/// </summary>
/// <param name="AuthorRole">For example "Monthly donor since 2024" or the NGO name.</param>
public sealed record TestimonialCardModel(
    string Quote,
    string AuthorName,
    string? AuthorRole = null,
    string? AvatarImageUrl = null)
{
    /// <summary>The two letters shown when the author has no avatar (DESIGN 5).</summary>
    public string Initials
    {
        get
        {
            var words = AuthorName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return words.Length switch
            {
                0 => "?",
                1 => words[0][..Math.Min(2, words[0].Length)].ToUpperInvariant(),
                _ => $"{char.ToUpperInvariant(words[0][0])}{char.ToUpperInvariant(words[1][0])}"
            };
        }
    }
}
