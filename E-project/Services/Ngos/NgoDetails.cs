using E_project.Services.Causes;

namespace E_project.Services.Ngos;

/// <summary>
/// One NGO as the details page needs it (DESIGN 6.7; ARCHITECTURE Section 27). Every figure is computed:
/// the raised amount is the sum of successful donations to the NGO's active causes, and the counts come
/// from the active records; nothing is stored on the NGO.
/// </summary>
/// <param name="Id">The NGO key, used to build the causes and other links.</param>
/// <param name="Name">The NGO name, also used in the "About {NGO}" heading.</param>
/// <param name="Description">The Admin-entered description, rendered as plain paragraphs.</param>
/// <param name="LogoPath">The uploaded logo path, or <c>null</c> for the initials.</param>
/// <param name="CoverImagePath">The uploaded cover path, or <c>null</c> for the neutral placeholder.</param>
/// <param name="RegistrationNumber">Shown as the "Registered NGO" badge only when it exists.</param>
/// <param name="ContactEmail">The public contact email.</param>
/// <param name="ContactPhone">The public contact phone.</param>
/// <param name="Address">The public street address.</param>
/// <param name="City">The NGO's city.</param>
/// <param name="Province">The NGO's province.</param>
/// <param name="WebsiteUrl">The optional external website (http or https only).</param>
/// <param name="RaisedAmount">Successful donations to the NGO's active causes.</param>
/// <param name="CauseCount">The number of the NGO's active causes.</param>
/// <param name="ProgrammeCount">The number of the NGO's active programmes.</param>
/// <param name="PhotoCount">The number of gallery photos the NGO has.</param>
/// <param name="Causes">Up to four active causes, featured first and then newest.</param>
/// <param name="Programmes">All active programmes, upcoming first.</param>
/// <param name="Photos">Up to six gallery photos, newest first.</param>
/// <param name="OtherNgos">Up to three other active NGOs for the "Other partner NGOs" row.</param>
public sealed record NgoDetails(
    int Id,
    string Name,
    string Description,
    string? LogoPath,
    string? CoverImagePath,
    string? RegistrationNumber,
    string ContactEmail,
    string ContactPhone,
    string Address,
    string City,
    string Province,
    string? WebsiteUrl,
    decimal RaisedAmount,
    int CauseCount,
    int ProgrammeCount,
    int PhotoCount,
    IReadOnlyList<CauseListItem> Causes,
    IReadOnlyList<NgoProgrammeSummary> Programmes,
    IReadOnlyList<NgoPhoto> Photos,
    IReadOnlyList<NgoListItem> OtherNgos);

/// <summary>
/// One active programme of the NGO, as the compact programme card needs it (DESIGN 6.7 and 6.8). The
/// status follows ARCHITECTURE Section 27: a programme is upcoming when its start date is today or later
/// in Pakistan time; the service compares the dates so the view never does.
/// </summary>
/// <param name="Id">The programme key, used to build its details link.</param>
/// <param name="Name">The programme title.</param>
/// <param name="Overview">The short description shown on the card.</param>
/// <param name="ImagePath">The uploaded image path, or <c>null</c> for the placeholder.</param>
/// <param name="CategoryName">The programme area's name.</param>
/// <param name="StartDate">The first day of the programme.</param>
/// <param name="EndDate">The last day, or <c>null</c> for a single-day programme.</param>
/// <param name="Location">Where the programme runs.</param>
/// <param name="IsCompleted">True when the start date is before today.</param>
public sealed record NgoProgrammeSummary(
    int Id,
    string Name,
    string Overview,
    string? ImagePath,
    string CategoryName,
    DateOnly StartDate,
    DateOnly? EndDate,
    string Location,
    bool IsCompleted);

/// <summary>
/// One gallery photo of the NGO (DESIGN 6.7 "Moments"), linked to its Gallery story.
/// </summary>
/// <param name="Id">The gallery item key, used to build the story link.</param>
/// <param name="Title">The story title; it is also the image's alternative text.</param>
/// <param name="ImagePath">The stored relative image path.</param>
public sealed record NgoPhoto(int Id, string Title, string ImagePath);
