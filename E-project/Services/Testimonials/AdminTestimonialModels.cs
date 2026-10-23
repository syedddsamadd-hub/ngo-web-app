using E_project.Helpers;
using Microsoft.AspNetCore.Http;

namespace E_project.Services.Testimonials;

/// <summary>The status filter of the Admin Testimonials list (DESIGN 8.3 and 8.16).</summary>
public enum AdminTestimonialStatusFilter
{
    /// <summary>Every testimonial, active or not.</summary>
    All,

    /// <summary>Only the testimonials Home shows.</summary>
    Active,

    /// <summary>Only the hidden testimonials.</summary>
    Inactive
}

/// <summary>The list query of the Admin Testimonials page (DESIGN 8.3 and 8.16).</summary>
/// <param name="Search">The author search text, or <c>null</c>.</param>
/// <param name="Status">The resolved status filter.</param>
/// <param name="Page">The requested page, one-based.</param>
public sealed record AdminTestimonialQuery(string? Search, AdminTestimonialStatusFilter Status, int Page);

/// <summary>
/// One row of the Admin Testimonials list (DESIGN 8.16): avatar, author, organization, order, and status.
/// </summary>
/// <param name="Id">The testimonial key, used to build the edit and delete actions.</param>
/// <param name="AuthorName">The author's name.</param>
/// <param name="RoleOrOrganization">The author's role or organization.</param>
/// <param name="Quote">The full quote; the list clamps it.</param>
/// <param name="AvatarPath">The stored avatar path, or <c>null</c> for the initials.</param>
/// <param name="DisplayOrder">The Admin's order; Home follows it.</param>
/// <param name="IsActive">Whether Home shows the testimonial.</param>
public sealed record AdminTestimonialRow(
    int Id,
    string AuthorName,
    string RoleOrOrganization,
    string Quote,
    string? AvatarPath,
    int DisplayOrder,
    bool IsActive);

/// <summary>The Admin Testimonials list: the requested page and the filters it was produced from.</summary>
/// <param name="Page">The paged rows.</param>
/// <param name="Search">The search text that produced the page, or <c>null</c>.</param>
/// <param name="Status">The status filter that produced the page.</param>
/// <param name="TotalTestimonialCount">Every testimonial in the database, whatever the filters, so the
/// page can tell "none created yet" from "no matches".</param>
public sealed record AdminTestimonialListing(
    PagedResult<AdminTestimonialRow> Page,
    string? Search,
    AdminTestimonialStatusFilter Status,
    int TotalTestimonialCount);

/// <summary>One testimonial as the Admin edit form needs it (DESIGN 8.16).</summary>
/// <param name="Id">The testimonial key.</param>
/// <param name="AuthorName">The author's name.</param>
/// <param name="RoleOrOrganization">The author's role or organization.</param>
/// <param name="Quote">The quote.</param>
/// <param name="AvatarPath">The stored avatar path, or <c>null</c>.</param>
/// <param name="DisplayOrder">The Admin's order.</param>
/// <param name="IsActive">Whether Home shows it.</param>
public sealed record AdminTestimonialEditor(
    int Id,
    string AuthorName,
    string RoleOrOrganization,
    string Quote,
    string? AvatarPath,
    int DisplayOrder,
    bool IsActive);

/// <summary>
/// The values one Admin testimonial form submission carries (DESIGN 8.16). The file and the remove flag
/// are the avatar field; the service validates and stores it through <c>IFileService</c>.
/// </summary>
/// <param name="AuthorName">The author's name.</param>
/// <param name="RoleOrOrganization">The author's role or organization.</param>
/// <param name="Quote">The quote.</param>
/// <param name="DisplayOrder">The Admin's order.</param>
/// <param name="IsActive">Whether the testimonial is Active or Inactive.</param>
/// <param name="Avatar">The uploaded avatar, or <c>null</c> to keep the current one.</param>
/// <param name="RemoveAvatar">True to clear the stored avatar.</param>
public sealed record AdminTestimonialInput(
    string AuthorName,
    string RoleOrOrganization,
    string Quote,
    int DisplayOrder,
    bool IsActive,
    IFormFile? Avatar,
    bool RemoveAvatar);

/// <summary>
/// The outcome of creating or updating one testimonial. A refused upload reports the reason, so the form
/// can show it under the avatar field and write nothing.
/// </summary>
/// <param name="Succeeded">Whether the record was saved.</param>
/// <param name="TestimonialId">The saved key, or 0 when nothing was saved.</param>
/// <param name="NotFound">True when the requested testimonial does not exist.</param>
/// <param name="AvatarError">The avatar rejection message, or <c>null</c>.</param>
public sealed record AdminTestimonialSaveResult(
    bool Succeeded,
    int TestimonialId,
    bool NotFound,
    string? AvatarError)
{
    /// <summary>The record was saved.</summary>
    public static AdminTestimonialSaveResult Saved(int testimonialId) =>
        new(true, testimonialId, false, null);

    /// <summary>The requested testimonial does not exist, so nothing was written.</summary>
    public static AdminTestimonialSaveResult Missing() => new(false, 0, true, null);

    /// <summary>An upload was refused, so nothing was written.</summary>
    public static AdminTestimonialSaveResult Refused(string avatarError) => new(false, 0, false, avatarError);
}
