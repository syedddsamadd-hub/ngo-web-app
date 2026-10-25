using E_project.Helpers;
using Microsoft.AspNetCore.Http;

namespace E_project.Services.Partners;

/// <summary>The status filter of the Admin Partners list (DESIGN 8.3 and 8.7).</summary>
public enum AdminPartnerStatusFilter
{
    /// <summary>Every partner, active or not.</summary>
    All,

    /// <summary>Only the partners the public page shows.</summary>
    Active,

    /// <summary>Only the deactivated partners.</summary>
    Inactive
}

/// <summary>
/// The list query of the Admin Partners page (DESIGN 8.3 and 8.7): the name search, the status filter,
/// and the page.
/// </summary>
/// <param name="Search">The name search text, or <c>null</c>.</param>
/// <param name="Status">The resolved status filter.</param>
/// <param name="Page">The requested page, one-based.</param>
public sealed record AdminPartnerQuery(string? Search, AdminPartnerStatusFilter Status, int Page);

/// <summary>
/// One row of the Admin Partners list (DESIGN 8.7): logo, name, partnership type, website, and status.
/// </summary>
/// <param name="Id">The partner key, used to build the edit and delete actions.</param>
/// <param name="Name">The partner name.</param>
/// <param name="PartnershipType">The Admin-entered partnership type, shown as a chip publicly.</param>
/// <param name="WebsiteUrl">The stored website URL, or <c>null</c>.</param>
/// <param name="Description">The short plain-text description.</param>
/// <param name="LogoPath">The stored logo path, or <c>null</c> for the initials.</param>
/// <param name="IsActive">Whether the public partners page shows the partner.</param>
public sealed record AdminPartnerRow(
    int Id,
    string Name,
    string PartnershipType,
    string? WebsiteUrl,
    string Description,
    string? LogoPath,
    bool IsActive);

/// <summary>The Admin Partners list: the requested page and the filters it was produced from.</summary>
/// <param name="Page">The paged rows.</param>
/// <param name="Search">The search text that produced the page, or <c>null</c>.</param>
/// <param name="Status">The status filter that produced the page.</param>
/// <param name="TotalPartnerCount">Every partner in the database, whatever the filters, so the page can
/// tell "none created yet" from "no matches".</param>
public sealed record AdminPartnerListing(
    PagedResult<AdminPartnerRow> Page,
    string? Search,
    AdminPartnerStatusFilter Status,
    int TotalPartnerCount);

/// <summary>One partner as the Admin edit form needs it (DESIGN 8.7).</summary>
/// <param name="Id">The partner key.</param>
/// <param name="Name">The partner name.</param>
/// <param name="PartnershipType">The partnership type.</param>
/// <param name="WebsiteUrl">The website URL, or <c>null</c>.</param>
/// <param name="Description">The short description.</param>
/// <param name="LogoPath">The stored logo path, or <c>null</c>.</param>
/// <param name="IsActive">Whether the public partners page shows the partner.</param>
public sealed record AdminPartnerEditor(
    int Id,
    string Name,
    string PartnershipType,
    string? WebsiteUrl,
    string Description,
    string? LogoPath,
    bool IsActive);

/// <summary>
/// The values one Admin partner form submission carries (DESIGN 8.7). The file and the remove flag are
/// the logo field; the service validates and stores it through <c>IFileService</c>.
/// </summary>
/// <param name="Name">The partner name.</param>
/// <param name="PartnershipType">The partnership type.</param>
/// <param name="WebsiteUrl">The website URL, or <c>null</c> for none.</param>
/// <param name="Description">The short description.</param>
/// <param name="IsActive">Whether the partner is Active or Inactive.</param>
/// <param name="Logo">The uploaded logo, or <c>null</c> to keep the current one.</param>
/// <param name="RemoveLogo">True to clear the stored logo.</param>
public sealed record AdminPartnerInput(
    string Name,
    string PartnershipType,
    string? WebsiteUrl,
    string Description,
    bool IsActive,
    IFormFile? Logo,
    bool RemoveLogo);

/// <summary>
/// The outcome of creating or updating one partner. A refused upload or a website that is not an absolute
/// http or https address reports which field failed, so the form shows it under that field and writes
/// nothing.
/// </summary>
/// <param name="Succeeded">Whether the record was saved.</param>
/// <param name="PartnerId">The saved partner key, or 0 when nothing was saved.</param>
/// <param name="NotFound">True when the requested partner does not exist.</param>
/// <param name="LogoError">The logo rejection message, or <c>null</c>.</param>
/// <param name="InvalidWebsite">True when the website is not an absolute http or https address.</param>
public sealed record AdminPartnerSaveResult(
    bool Succeeded,
    int PartnerId,
    bool NotFound,
    string? LogoError,
    bool InvalidWebsite)
{
    /// <summary>The record was saved.</summary>
    public static AdminPartnerSaveResult Saved(int partnerId) =>
        new(true, partnerId, false, null, false);

    /// <summary>The requested partner does not exist, so nothing was written.</summary>
    public static AdminPartnerSaveResult Missing() => new(false, 0, true, null, false);

    /// <summary>An upload was refused, so nothing was written.</summary>
    public static AdminPartnerSaveResult Refused(string logoError) =>
        new(false, 0, false, logoError, false);

    /// <summary>The website is not an absolute http or https address, so nothing was written.</summary>
    public static AdminPartnerSaveResult BadWebsite() => new(false, 0, false, null, true);
}
