using E_project.Helpers;
using Microsoft.AspNetCore.Http;

namespace E_project.Services.Ngos;

/// <summary>The status filter of the Admin NGO list (DESIGN 8.3).</summary>
public enum AdminNgoStatusFilter
{
    /// <summary>Every NGO, active or not.</summary>
    All,

    /// <summary>Only the NGOs the public pages show.</summary>
    Active,

    /// <summary>Only the deactivated NGOs.</summary>
    Inactive
}

/// <summary>The list query of the Admin NGO page (DESIGN 8.3): search, status, and page.</summary>
/// <param name="Search">The name search text, or <c>null</c>.</param>
/// <param name="Status">The resolved status filter.</param>
/// <param name="Page">The requested page, one-based.</param>
public sealed record AdminNgoQuery(string? Search, AdminNgoStatusFilter Status, int Page);

/// <summary>
/// One row of the Admin NGO list (DESIGN 8.4): the list columns are logo, name, city, registration
/// number, active causes, programmes, and status.
/// </summary>
/// <param name="Id">The NGO key, used to build the edit and status actions.</param>
/// <param name="Name">The NGO name.</param>
/// <param name="City">The city.</param>
/// <param name="RegistrationNumber">The registration number, or <c>null</c>.</param>
/// <param name="LogoPath">The uploaded logo path, or <c>null</c> for the initials.</param>
/// <param name="ActiveCauseCount">The NGO's active causes.</param>
/// <param name="ProgrammeCount">The NGO's active programmes.</param>
/// <param name="IsActive">Whether the NGO is shown on the public site.</param>
public sealed record AdminNgoRow(
    int Id,
    string Name,
    string City,
    string? RegistrationNumber,
    string? LogoPath,
    int ActiveCauseCount,
    int ProgrammeCount,
    bool IsActive);

/// <summary>The Admin NGO list: the requested page and the filters it was produced from.</summary>
/// <param name="Page">The paged rows.</param>
/// <param name="Search">The search text that produced the page, or <c>null</c>.</param>
/// <param name="Status">The status filter that produced the page.</param>
/// <param name="TotalNgoCount">Every NGO in the database, whatever the filters, so the page can tell
/// "none created yet" from "no matches".</param>
public sealed record AdminNgoListing(
    PagedResult<AdminNgoRow> Page,
    string? Search,
    AdminNgoStatusFilter Status,
    int TotalNgoCount);

/// <summary>
/// One NGO as the Admin edit form needs it (DESIGN 8.4). Every stored field the form edits is carried,
/// so the page never reads the database itself.
/// </summary>
/// <param name="Id">The NGO key.</param>
/// <param name="Name">The NGO name.</param>
/// <param name="Description">The description shown on the public pages.</param>
/// <param name="LogoPath">The stored logo path, or <c>null</c>.</param>
/// <param name="CoverImagePath">The stored cover path, or <c>null</c>.</param>
/// <param name="ContactEmail">The public contact email.</param>
/// <param name="ContactPhone">The public contact phone.</param>
/// <param name="Address">The street address.</param>
/// <param name="City">The city.</param>
/// <param name="Province">The province.</param>
/// <param name="RegistrationNumber">The registration number, or <c>null</c>.</param>
/// <param name="IsActive">Whether the NGO is shown on the public site.</param>
public sealed record AdminNgoEditor(
    int Id,
    string Name,
    string Description,
    string? LogoPath,
    string? CoverImagePath,
    string ContactEmail,
    string ContactPhone,
    string Address,
    string City,
    string Province,
    string? RegistrationNumber,
    bool IsActive);

/// <summary>
/// The values one Admin NGO form submission carries (DESIGN 8.4). The two files and the two remove
/// flags are the image fields; the service validates and stores them through <c>IFileService</c>.
/// </summary>
/// <param name="Name">The NGO name.</param>
/// <param name="Description">The description shown on the public pages.</param>
/// <param name="ContactEmail">The public contact email.</param>
/// <param name="ContactPhone">The public contact phone.</param>
/// <param name="Address">The street address.</param>
/// <param name="City">The city.</param>
/// <param name="Province">The province.</param>
/// <param name="RegistrationNumber">The registration number, or <c>null</c>.</param>
/// <param name="IsActive">Whether the NGO is Active or Inactive.</param>
/// <param name="Logo">The uploaded logo, or <c>null</c> to keep the current one.</param>
/// <param name="Cover">The uploaded cover, or <c>null</c> to keep the current one.</param>
/// <param name="RemoveLogo">True to clear the stored logo.</param>
/// <param name="RemoveCover">True to clear the stored cover.</param>
public sealed record AdminNgoInput(
    string Name,
    string Description,
    string ContactEmail,
    string ContactPhone,
    string Address,
    string City,
    string Province,
    string? RegistrationNumber,
    bool IsActive,
    IFormFile? Logo,
    IFormFile? Cover,
    bool RemoveLogo,
    bool RemoveCover);

/// <summary>
/// The outcome of creating or updating one NGO. A refused upload reports which image field failed, so
/// the form can show the reason under that field and write nothing.
/// </summary>
/// <param name="Succeeded">Whether the record was saved.</param>
/// <param name="NgoId">The saved NGO key, or 0 when nothing was saved.</param>
/// <param name="NotFound">True when the requested NGO does not exist.</param>
/// <param name="LogoError">The logo rejection message, or <c>null</c>.</param>
/// <param name="CoverError">The cover rejection message, or <c>null</c>.</param>
public sealed record AdminNgoSaveResult(
    bool Succeeded,
    int NgoId,
    bool NotFound,
    string? LogoError,
    string? CoverError)
{
    /// <summary>The record was saved.</summary>
    public static AdminNgoSaveResult Saved(int ngoId) => new(true, ngoId, false, null, null);

    /// <summary>The requested NGO does not exist, so nothing was written.</summary>
    public static AdminNgoSaveResult Missing() => new(false, 0, true, null, null);

    /// <summary>An upload was refused, so nothing was written.</summary>
    public static AdminNgoSaveResult Refused(string? logoError, string? coverError) =>
        new(false, 0, false, logoError, coverError);
}
