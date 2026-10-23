using E_project.Helpers;
using Microsoft.AspNetCore.Http;

namespace E_project.Services.Causes;

/// <summary>The status filter of the Admin Causes list (DESIGN 8.3 and 8.5).</summary>
public enum AdminCauseStatusFilter
{
    /// <summary>Every cause, active or not.</summary>
    All,

    /// <summary>Only the causes the public pages show.</summary>
    Active,

    /// <summary>Only the deactivated causes.</summary>
    Inactive
}

/// <summary>
/// The list query of the Admin Causes page (DESIGN 8.3 and 8.5): search, status, the module's two
/// selects (cause category and NGO), and the page.
/// </summary>
/// <param name="Search">The name search text, or <c>null</c>.</param>
/// <param name="Status">The resolved status filter.</param>
/// <param name="CauseCategoryId">The selected cause category, or <c>null</c> for every category.</param>
/// <param name="NgoId">The selected NGO, or <c>null</c> for every NGO.</param>
/// <param name="Page">The requested page, one-based.</param>
public sealed record AdminCauseQuery(
    string? Search,
    AdminCauseStatusFilter Status,
    int? CauseCategoryId,
    int? NgoId,
    int Page);

/// <summary>
/// One row of the Admin Causes list (DESIGN 8.5): image, name, category, NGO, target, raised, the
/// progress percentage, and status.
/// </summary>
/// <param name="Id">The cause key, used to build the edit and status actions.</param>
/// <param name="Name">The cause name.</param>
/// <param name="CategoryName">The cause's category.</param>
/// <param name="NgoName">The cause's NGO.</param>
/// <param name="TargetAmount">The stored target.</param>
/// <param name="RaisedAmount">The sum of this cause's successful donations (ARCHITECTURE Section 27).</param>
/// <param name="ProgressPercent">The rounded, clamped raised-versus-target percentage.</param>
/// <param name="ImagePath">The stored image path, or <c>null</c> for the placeholder.</param>
/// <param name="IsActive">Whether the cause is shown on the public site.</param>
public sealed record AdminCauseRow(
    int Id,
    string Name,
    string CategoryName,
    string NgoName,
    decimal TargetAmount,
    decimal RaisedAmount,
    int ProgressPercent,
    string? ImagePath,
    bool IsActive);

/// <summary>The Admin Causes list: the requested page and the filters it was produced from.</summary>
/// <param name="Page">The paged rows.</param>
/// <param name="Search">The search text that produced the page, or <c>null</c>.</param>
/// <param name="Status">The status filter that produced the page.</param>
/// <param name="CauseCategoryId">The category filter that produced the page, or <c>null</c>.</param>
/// <param name="NgoId">The NGO filter that produced the page, or <c>null</c>.</param>
/// <param name="TotalCauseCount">Every cause in the database, whatever the filters, so the page can
/// tell "none created yet" from "no matches".</param>
public sealed record AdminCauseListing(
    PagedResult<AdminCauseRow> Page,
    string? Search,
    AdminCauseStatusFilter Status,
    int? CauseCategoryId,
    int? NgoId,
    int TotalCauseCount);

/// <summary>One cause as the Admin edit form needs it (DESIGN 8.5).</summary>
/// <param name="Id">The cause key.</param>
/// <param name="Name">The cause name.</param>
/// <param name="CauseCategoryId">The chosen cause category.</param>
/// <param name="NgoId">The chosen NGO.</param>
/// <param name="Description">The description shown on the public pages.</param>
/// <param name="HowItHelps">"How your donation helps", one point per line, or <c>null</c>.</param>
/// <param name="TargetAmount">The stored target.</param>
/// <param name="ImagePath">The stored image path, or <c>null</c>.</param>
/// <param name="IsFeatured">Whether the cause is featured.</param>
/// <param name="IsActive">Whether the cause is shown on the public site.</param>
public sealed record AdminCauseEditor(
    int Id,
    string Name,
    int CauseCategoryId,
    int NgoId,
    string Description,
    string? HowItHelps,
    decimal TargetAmount,
    string? ImagePath,
    bool IsFeatured,
    bool IsActive);

/// <summary>One choice of the form's two selects.</summary>
/// <param name="Id">The record key.</param>
/// <param name="Name">The name shown in the list.</param>
/// <param name="IsActive">False for a deactivated record, which stays selectable while it is in use.</param>
public sealed record AdminCauseOption(int Id, string Name, bool IsActive);

/// <summary>
/// The choices the cause form offers. The active categories and NGOs come first; a deactivated record
/// that the cause already uses is included too, so editing never silently moves a cause.
/// </summary>
public sealed record AdminCauseFormOptions(
    IReadOnlyList<AdminCauseOption> Categories,
    IReadOnlyList<AdminCauseOption> Ngos);

/// <summary>
/// The values one Admin cause form submission carries (DESIGN 8.5). The file and the remove flag are
/// the image field; the service validates and stores it through <c>IFileService</c>.
/// </summary>
/// <param name="Name">The cause name.</param>
/// <param name="CauseCategoryId">The chosen cause category.</param>
/// <param name="NgoId">The chosen NGO.</param>
/// <param name="Description">The description shown on the public pages.</param>
/// <param name="HowItHelps">"How your donation helps", one point per line, or <c>null</c>.</param>
/// <param name="TargetAmount">The target amount.</param>
/// <param name="IsFeatured">Whether the cause is featured.</param>
/// <param name="IsActive">Whether the cause is Active or Inactive.</param>
/// <param name="Image">The uploaded image, or <c>null</c> to keep the current one.</param>
/// <param name="RemoveImage">True to clear the stored image.</param>
public sealed record AdminCauseInput(
    string Name,
    int CauseCategoryId,
    int NgoId,
    string Description,
    string? HowItHelps,
    decimal TargetAmount,
    bool IsFeatured,
    bool IsActive,
    IFormFile? Image,
    bool RemoveImage);

/// <summary>
/// The outcome of creating or updating one cause. A refused upload or a reference that no longer exists
/// reports which field failed, so the form shows it under that field and writes nothing.
/// </summary>
/// <param name="Succeeded">Whether the record was saved.</param>
/// <param name="CauseId">The saved cause key, or 0 when nothing was saved.</param>
/// <param name="NotFound">True when the requested cause does not exist.</param>
/// <param name="ImageError">The image rejection message, or <c>null</c>.</param>
/// <param name="UnknownCategory">True when the chosen cause category does not exist.</param>
/// <param name="UnknownNgo">True when the chosen NGO does not exist.</param>
public sealed record AdminCauseSaveResult(
    bool Succeeded,
    int CauseId,
    bool NotFound,
    string? ImageError,
    bool UnknownCategory,
    bool UnknownNgo)
{
    /// <summary>The record was saved.</summary>
    public static AdminCauseSaveResult Saved(int causeId) => new(true, causeId, false, null, false, false);

    /// <summary>The requested cause does not exist, so nothing was written.</summary>
    public static AdminCauseSaveResult Missing() => new(false, 0, true, null, false, false);

    /// <summary>An upload was refused, so nothing was written.</summary>
    public static AdminCauseSaveResult Refused(string imageError) =>
        new(false, 0, false, imageError, false, false);

    /// <summary>A chosen category or NGO no longer exists, so nothing was written.</summary>
    public static AdminCauseSaveResult UnknownReference(bool category, bool ngo) =>
        new(false, 0, false, null, category, ngo);
}
