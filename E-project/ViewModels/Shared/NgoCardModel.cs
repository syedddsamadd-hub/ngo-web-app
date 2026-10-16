namespace E_project.ViewModels.Shared;

/// <summary>
/// The NGO Card (DESIGN 5), used by the Home Partner NGOs section and the NGO listing page. The whole
/// card is one link to the NGO details page, so the partial renders a single stretched link.
/// </summary>
/// <param name="Name">The NGO name; the heading and the accessible action name come from it.</param>
/// <param name="DetailsUrl">The NGO details destination, built by the caller.</param>
/// <param name="CoverImageUrl">The cover image (about 16:7); a neutral placeholder is shown when null.</param>
/// <param name="LogoImageUrl">The logo (64px circle); the name's initials are shown when null.</param>
/// <param name="RegistrationNumber">Shown as the "Registered NGO" badge only when it exists.</param>
/// <param name="CauseCategories">The cause categories; at most two chips are shown, the rest become "+N".</param>
/// <param name="RaisedAmount">Total raised, formatted with the shared money helper.</param>
public sealed record NgoCardModel(
    string Name,
    string DetailsUrl,
    string? CoverImageUrl = null,
    string? LogoImageUrl = null,
    string? RegistrationNumber = null,
    string? City = null,
    string? Province = null,
    string? Description = null,
    IReadOnlyList<string>? CauseCategories = null,
    decimal RaisedAmount = 0,
    int CauseCount = 0,
    int ProgrammeCount = 0)
{
    /// <summary>How many chips are shown before the "+N" chip (DESIGN 5).</summary>
    private const int VisibleCategoryCount = 2;

    public bool HasRegistration => !string.IsNullOrWhiteSpace(RegistrationNumber);

    /// <summary>"City, Province", omitting either part when it is missing.</summary>
    public string Location => string.Join(", ",
        new[] { City, Province }.Where(value => !string.IsNullOrWhiteSpace(value)));

    public bool HasLocation => Location.Length > 0;

    public IReadOnlyList<string> Categories => CauseCategories ?? Array.Empty<string>();

    public IReadOnlyList<string> VisibleCategories =>
        Categories.Take(VisibleCategoryCount).ToList();

    public int HiddenCategoryCount => Math.Max(0, Categories.Count - VisibleCategoryCount);

    /// <summary>The two letters shown when the NGO has no logo (DESIGN 5).</summary>
    public string Initials
    {
        get
        {
            var words = Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return words.Length switch
            {
                0 => "?",
                1 => words[0][..Math.Min(2, words[0].Length)].ToUpperInvariant(),
                _ => $"{char.ToUpperInvariant(words[0][0])}{char.ToUpperInvariant(words[1][0])}"
            };
        }
    }
}
