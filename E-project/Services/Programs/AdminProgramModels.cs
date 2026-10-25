using E_project.Helpers;
using Microsoft.AspNetCore.Http;

namespace E_project.Services.Programs;

/// <summary>The status filter of the Admin Programmes list (DESIGN 8.3 and 8.6).</summary>
public enum AdminProgramStatusFilter
{
    /// <summary>Every programme, active or not.</summary>
    All,

    /// <summary>Only the programmes the public pages show.</summary>
    Active,

    /// <summary>Only the deactivated programmes.</summary>
    Inactive
}

/// <summary>
/// The list query of the Admin Programmes page (DESIGN 8.3 and 8.6): search, status, the module's two
/// selects (programme category and NGO), and the page.
/// </summary>
/// <param name="Search">The name search text, or <c>null</c>.</param>
/// <param name="Status">The resolved status filter.</param>
/// <param name="ProgramCategoryId">The selected programme category, or <c>null</c> for every category.</param>
/// <param name="NgoId">The selected NGO, or <c>null</c> for every NGO.</param>
/// <param name="Page">The requested page, one-based.</param>
public sealed record AdminProgramQuery(
    string? Search,
    AdminProgramStatusFilter Status,
    int? ProgramCategoryId,
    int? NgoId,
    int Page);

/// <summary>
/// One row of the Admin Programmes list (DESIGN 8.6): image, name, category, NGO, the start and end
/// dates, the location, the number of interested users, and status.
/// </summary>
/// <param name="Id">The programme key, used to build the edit and status actions.</param>
/// <param name="Name">The programme name.</param>
/// <param name="CategoryName">The programme's category.</param>
/// <param name="NgoName">The programme's NGO.</param>
/// <param name="StartDate">The first day, which also decides Upcoming against Completed.</param>
/// <param name="EndDate">The last day, or <c>null</c> for a single-day or open-ended programme.</param>
/// <param name="Location">The place shown on the public pages.</param>
/// <param name="InterestCount">The number of users currently interested (Active interests only).</param>
/// <param name="ImagePath">The stored image path, or <c>null</c> for the placeholder.</param>
/// <param name="IsActive">Whether the programme is shown on the public site.</param>
public sealed record AdminProgramRow(
    int Id,
    string Name,
    string CategoryName,
    string NgoName,
    DateOnly StartDate,
    DateOnly? EndDate,
    string Location,
    int InterestCount,
    string? ImagePath,
    bool IsActive);

/// <summary>The Admin Programmes list: the requested page and the filters it was produced from.</summary>
/// <param name="Page">The paged rows.</param>
/// <param name="Search">The search text that produced the page, or <c>null</c>.</param>
/// <param name="Status">The status filter that produced the page.</param>
/// <param name="ProgramCategoryId">The category filter that produced the page, or <c>null</c>.</param>
/// <param name="NgoId">The NGO filter that produced the page, or <c>null</c>.</param>
/// <param name="TotalProgramCount">Every programme in the database, whatever the filters, so the page can
/// tell "none created yet" from "no matches".</param>
public sealed record AdminProgramListing(
    PagedResult<AdminProgramRow> Page,
    string? Search,
    AdminProgramStatusFilter Status,
    int? ProgramCategoryId,
    int? NgoId,
    int TotalProgramCount);

/// <summary>One programme as the Admin edit form needs it (DESIGN 8.6).</summary>
/// <param name="Id">The programme key.</param>
/// <param name="Name">The programme name.</param>
/// <param name="ProgramCategoryId">The chosen programme category.</param>
/// <param name="NgoId">The chosen NGO.</param>
/// <param name="Overview">The overview shown as \"About this programme\".</param>
/// <param name="Goals">The goals, one per line.</param>
/// <param name="WhoItHelps">The people the programme helps.</param>
/// <param name="Activities">The activities, one per line.</param>
/// <param name="StartDate">The first day.</param>
/// <param name="EndDate">The last day, or <c>null</c>.</param>
/// <param name="Location">The place shown on the public pages.</param>
/// <param name="ImagePath">The stored image path, or <c>null</c>.</param>
/// <param name="IsActive">Whether the programme is shown on the public site.</param>
public sealed record AdminProgramEditor(
    int Id,
    string Name,
    int ProgramCategoryId,
    int NgoId,
    string Overview,
    string Goals,
    string WhoItHelps,
    string Activities,
    DateOnly StartDate,
    DateOnly? EndDate,
    string Location,
    string? ImagePath,
    bool IsActive);

/// <summary>One choice of the form's two selects.</summary>
/// <param name="Id">The record key.</param>
/// <param name="Name">The name shown in the list.</param>
/// <param name="IsActive">False for a deactivated record, which stays selectable while it is in use.</param>
public sealed record AdminProgramOption(int Id, string Name, bool IsActive);

/// <summary>
/// The choices the programme form offers. The active categories and NGOs come first; a deactivated
/// record that the programme already uses is included too, so editing never silently moves it.
/// </summary>
public sealed record AdminProgramFormOptions(
    IReadOnlyList<AdminProgramOption> Categories,
    IReadOnlyList<AdminProgramOption> Ngos);

/// <summary>
/// The values one Admin programme form submission carries (DESIGN 8.6). The file and the remove flag are
/// the image field; the service validates and stores it through <c>IFileService</c>.
/// </summary>
/// <param name="Name">The programme name.</param>
/// <param name="ProgramCategoryId">The chosen programme category.</param>
/// <param name="NgoId">The chosen NGO.</param>
/// <param name="Overview">The overview text.</param>
/// <param name="Goals">The goals, one per line.</param>
/// <param name="WhoItHelps">The people the programme helps.</param>
/// <param name="Activities">The activities, one per line.</param>
/// <param name="StartDate">The first day.</param>
/// <param name="EndDate">The last day, or <c>null</c>.</param>
/// <param name="Location">The place shown on the public pages.</param>
/// <param name="IsActive">Whether the programme is Active or Inactive.</param>
/// <param name="Image">The uploaded image, or <c>null</c> to keep the current one.</param>
/// <param name="RemoveImage">True to clear the stored image.</param>
public sealed record AdminProgramInput(
    string Name,
    int ProgramCategoryId,
    int NgoId,
    string Overview,
    string? Goals,
    string WhoItHelps,
    string? Activities,
    DateOnly StartDate,
    DateOnly? EndDate,
    string Location,
    bool IsActive,
    IFormFile? Image,
    bool RemoveImage);

/// <summary>
/// The outcome of creating or updating one programme. A refused upload, a reference that no longer
/// exists, or an end date before the start date reports which field failed, so the form shows it under
/// that field and writes nothing.
/// </summary>
/// <param name="Succeeded">Whether the record was saved.</param>
/// <param name="ProgramId">The saved programme key, or 0 when nothing was saved.</param>
/// <param name="NotFound">True when the requested programme does not exist.</param>
/// <param name="ImageError">The image rejection message, or <c>null</c>.</param>
/// <param name="UnknownCategory">True when the chosen programme category does not exist.</param>
/// <param name="UnknownNgo">True when the chosen NGO does not exist.</param>
/// <param name="InvalidDates">True when the end date is before the start date.</param>
public sealed record AdminProgramSaveResult(
    bool Succeeded,
    int ProgramId,
    bool NotFound,
    string? ImageError,
    bool UnknownCategory,
    bool UnknownNgo,
    bool InvalidDates)
{
    /// <summary>The record was saved.</summary>
    public static AdminProgramSaveResult Saved(int programId) =>
        new(true, programId, false, null, false, false, false);

    /// <summary>The requested programme does not exist, so nothing was written.</summary>
    public static AdminProgramSaveResult Missing() => new(false, 0, true, null, false, false, false);

    /// <summary>An upload was refused, so nothing was written.</summary>
    public static AdminProgramSaveResult Refused(string imageError) =>
        new(false, 0, false, imageError, false, false, false);

    /// <summary>A chosen category or NGO no longer exists, so nothing was written.</summary>
    public static AdminProgramSaveResult UnknownReference(bool category, bool ngo) =>
        new(false, 0, false, null, category, ngo, false);

    /// <summary>The end date is before the start date, so nothing was written.</summary>
    public static AdminProgramSaveResult DatesOutOfOrder() =>
        new(false, 0, false, null, false, false, true);
}
