using E_project.Helpers;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Admin;

/// <summary>
/// One row of the Admin Testimonials list (DESIGN 8.16): avatar, author, organization, order, and status,
/// plus the two row actions. Testimonials arrive from visitors and the Admin only shows, hides, or deletes
/// them; this is the one Admin content module the design allows to delete permanently.
/// </summary>
/// <param name="Id">The testimonial key.</param>
/// <param name="AuthorName">The author's name.</param>
/// <param name="RoleOrOrganization">The author's role or organization.</param>
/// <param name="Quote">The full quote; the cell clamps it.</param>
/// <param name="AvatarPath">The stored avatar path, or <c>null</c> for the initials.</param>
/// <param name="Initials">The two-letter stand-in shown while no avatar is stored.</param>
/// <param name="DisplayOrder">The stored order; Home follows it.</param>
/// <param name="IsActive">Whether the site shows the testimonial.</param>
/// <param name="Status">The Active or Inactive badge (DESIGN 9.4).</param>
/// <param name="PublishUrl">The POST destination of "show on the website".</param>
/// <param name="UnpublishUrl">The POST destination of "hide from the website".</param>
/// <param name="DeleteUrl">The POST destination of the permanent delete.</param>
public sealed record TestimonialListRowModel(
    int Id,
    string AuthorName,
    string RoleOrOrganization,
    string Quote,
    string? AvatarPath,
    string Initials,
    int DisplayOrder,
    bool IsActive,
    StatusBadgeModel Status,
    string PublishUrl,
    string UnpublishUrl,
    string DeleteUrl);

/// <summary>
/// The Admin Testimonials list page (DESIGN 8.3 and 8.16): the filter bar, the paged rows, the result
/// count, and the pagination, all built by the controller from one service read.
/// </summary>
public sealed class TestimonialListViewModel
{
    /// <summary>The toolbar filters (search and status).</summary>
    public required FilterBarModel FilterBar { get; init; }

    /// <summary>The requested page of testimonials.</summary>
    public required PagedResult<TestimonialListRowModel> Page { get; init; }

    /// <summary>The pagination links, built from the current filters.</summary>
    public required PaginationModel Pagination { get; init; }

    /// <summary>The result count line, in the listing pages' shared wording.</summary>
    public required string ResultCountLabel { get; init; }

    /// <summary>The Clear filters destination; the bar shows the link only while a filter is active.</summary>
    public string? ClearFiltersUrl { get; init; }

    /// <summary>True when at least one testimonial exists, so the page can tell "none yet" from "no matches".</summary>
    public bool HasAnyTestimonial { get; init; }
}

