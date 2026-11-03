using E_project.Helpers;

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
/// <param name="Id">The testimonial key, used to build the show, hide, and delete actions.</param>
/// <param name="AuthorName">The author's name.</param>
/// <param name="RoleOrOrganization">The author's role or organization.</param>
/// <param name="Quote">The full quote; the list clamps it.</param>
/// <param name="AvatarPath">The stored avatar path, or <c>null</c> for the initials.</param>
/// <param name="DisplayOrder">The stored order; Home follows it.</param>
/// <param name="IsActive">Whether the site shows the testimonial.</param>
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


