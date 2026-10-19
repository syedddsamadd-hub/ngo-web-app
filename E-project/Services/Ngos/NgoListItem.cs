namespace E_project.Services.Ngos;

/// <summary>
/// One NGO as the listing needs it (DESIGN 5 and 6.6). The counts and the raised amount come from active
/// causes only, and the raised amount from successful donations only (ARCHITECTURE Section 27).
/// </summary>
/// <param name="Id">The NGO id, used to build the details link.</param>
/// <param name="Name">The NGO name.</param>
/// <param name="Description">The full description; the page shortens it for the card.</param>
/// <param name="CoverImagePath">The uploaded cover path, or <c>null</c> for the placeholder.</param>
/// <param name="LogoPath">The uploaded logo path, or <c>null</c> for the initials.</param>
/// <param name="RegistrationNumber">Shown as the "Registered NGO" badge only when it exists.</param>
/// <param name="City">The NGO's city.</param>
/// <param name="Province">The NGO's province.</param>
/// <param name="Categories">The distinct cause categories of the NGO's active causes, in display order.</param>
/// <param name="RaisedAmount">Successful donations to the NGO's active causes.</param>
/// <param name="CauseCount">The number of the NGO's active causes.</param>
/// <param name="ProgrammeCount">The number of the NGO's active programmes.</param>
public sealed record NgoListItem(
    int Id,
    string Name,
    string? Description,
    string? CoverImagePath,
    string? LogoPath,
    string? RegistrationNumber,
    string City,
    string Province,
    IReadOnlyList<string> Categories,
    decimal RaisedAmount,
    int CauseCount,
    int ProgrammeCount);
