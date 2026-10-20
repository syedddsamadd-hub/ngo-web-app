namespace E_project.Services.Programs;

/// <summary>
/// One active programme as its details page needs it (DESIGN 6.9; ARCHITECTURE Section 27). Only
/// active programmes of active NGOs are returned; a missing one gives the page its 404 state. The
/// goals and activities arrive as lists because they are stored one item per line, and the status is
/// computed here from the Pakistan-time date so the view never compares dates.
/// </summary>
/// <param name="Id">The programme key, used to build the participation form and links.</param>
/// <param name="Name">The programme title, rendered as the page <c>h1</c>.</param>
/// <param name="Overview">The Admin-entered description ("About this programme").</param>
/// <param name="Goals">The "What we aim to do" checklist, one goal per line.</param>
/// <param name="WhoItHelps">The "Who it helps" paragraph.</param>
/// <param name="Activities">The "Activities" list, one activity per line.</param>
/// <param name="StartDate">The first day of the programme.</param>
/// <param name="EndDate">The last day, or <c>null</c> for a single-day programme.</param>
/// <param name="Location">Where the programme runs.</param>
/// <param name="ImagePath">The uploaded image path, or <c>null</c> for the placeholder.</param>
/// <param name="CategoryName">The programme area's name.</param>
/// <param name="NgoId">The NGO key, used to build the NGO link.</param>
/// <param name="NgoName">The NGO that runs the programme.</param>
/// <param name="NgoLogoPath">The NGO logo path, or <c>null</c> for the initials.</param>
/// <param name="IsCompleted">True when the start date is before today (DESIGN 6.9's ended state).</param>
/// <param name="Photos">Up to six gallery photos that belong to this programme, newest first.</param>
/// <param name="MorePrograms">Up to three other active programmes of the same NGO, upcoming first.</param>
public sealed record ProgramDetails(
    int Id,
    string Name,
    string Overview,
    IReadOnlyList<string> Goals,
    string WhoItHelps,
    IReadOnlyList<string> Activities,
    DateOnly StartDate,
    DateOnly? EndDate,
    string Location,
    string? ImagePath,
    string CategoryName,
    int NgoId,
    string NgoName,
    string? NgoLogoPath,
    bool IsCompleted,
    IReadOnlyList<ProgramPhoto> Photos,
    IReadOnlyList<ProgramListItem> MorePrograms);

/// <summary>
/// One gallery photo of the programme (DESIGN 6.9 "Photos"), linked to its Gallery story. The story
/// page itself is TASKS P3-08, so the destination is built from routing and resolves when it lands.
/// </summary>
/// <param name="Id">The gallery item key, used to build the story link.</param>
/// <param name="Title">The story title; it is also the image's alternative text.</param>
/// <param name="ImagePath">The stored relative image path.</param>
public sealed record ProgramPhoto(int Id, string Title, string ImagePath);
