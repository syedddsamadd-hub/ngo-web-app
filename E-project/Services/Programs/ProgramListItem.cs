namespace E_project.Services.Programs;

/// <summary>
/// One active programme as the Programmes listing shows it (DESIGN 6.8; ARCHITECTURE Section 27).
/// A programme is upcoming when its start date is today or later in Pakistan time; the service compares
/// the dates so the view never does.
/// </summary>
/// <param name="Id">The programme key, used to build its details link.</param>
/// <param name="Name">The programme title.</param>
/// <param name="Overview">The short description shown on the card.</param>
/// <param name="ImagePath">The stored relative image path, when one was uploaded.</param>
/// <param name="CategoryName">The programme area's name.</param>
/// <param name="NgoName">The NGO that runs the programme.</param>
/// <param name="StartDate">The first day of the programme.</param>
/// <param name="EndDate">The last day, or <c>null</c> for a single-day programme.</param>
/// <param name="Location">Where the programme runs.</param>
/// <param name="IsCompleted">True when the start date is before today.</param>
public sealed record ProgramListItem(
    int Id,
    string Name,
    string Overview,
    string? ImagePath,
    string CategoryName,
    string NgoName,
    DateOnly StartDate,
    DateOnly? EndDate,
    string Location,
    bool IsCompleted);

/// <summary>
/// One of the three approved programme area tiles (DESIGN 6.8): its category name and the number of
/// programmes it holds under the current status, search, and NGO filters (the selected category itself
/// is not applied, so the tiles stay stable while a visitor browses areas).
/// </summary>
/// <param name="Name">The programme category name.</param>
/// <param name="Count">Eligible programmes in this area.</param>
public sealed record ProgramAreaSummary(string Name, int Count);

/// <summary>One option of the NGO select (DESIGN 6.8): an active NGO with at least one active programme.</summary>
/// <param name="Id">The NGO key, used in the <c>ngo</c> query value.</param>
/// <param name="Name">The NGO name shown in the select.</param>
public sealed record ProgramNgoOption(int Id, string Name);

/// <summary>
/// The three area names approved by DESIGN 6.8. They are fixed, unlike the other programme categories
/// (Welfare, Fundraising Events, and Other), which are offered in the filter bar only.
/// </summary>
public static class ProgramAreas
{
    public const string Education = "Education";
    public const string HealthCare = "Health Care";
    public const string SpeciallyChallengedChildren = "Specially Challenged Children";

    public static readonly IReadOnlyList<string> All =
        new[] { Education, HealthCare, SpeciallyChallengedChildren };
}
