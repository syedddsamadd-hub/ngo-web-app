using System.ComponentModel.DataAnnotations;
using E_project.Helpers;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Admin;

/// <summary>
/// One row of the Admin Testimonials list (DESIGN 8.16): avatar, author, organization, order, and status,
/// plus the two row actions. Testimonials are the one Admin content module the design allows to delete
/// permanently.
/// </summary>
/// <param name="Id">The testimonial key.</param>
/// <param name="AuthorName">The author's name.</param>
/// <param name="RoleOrOrganization">The author's role or organization.</param>
/// <param name="Quote">The full quote; the cell clamps it.</param>
/// <param name="AvatarPath">The stored avatar path, or <c>null</c> for the initials.</param>
/// <param name="Initials">The two-letter stand-in shown while no avatar is stored.</param>
/// <param name="DisplayOrder">The Admin's order; Home follows it.</param>
/// <param name="IsActive">Whether Home shows the testimonial.</param>
/// <param name="Status">The Active or Inactive badge (DESIGN 9.4).</param>
/// <param name="EditUrl">The edit form destination.</param>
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
    string EditUrl,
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

/// <summary>
/// The Admin testimonial create/edit form (DESIGN 8.16). Server-side rules follow the stored column
/// lengths (ARCHITECTURE Section 28.4); the quote keeps the design's shorter, readable limit. The form
/// never binds the entity (RULES Section 5).
/// </summary>
public sealed class TestimonialFormViewModel
{
    /// <summary>The design's quote limit (DESIGN 8.16 and the Home Testimonials section).</summary>
    public const int QuoteMaxLength = 220;

    /// <summary>The testimonial key; 0 on the create form.</summary>
    public int Id { get; set; }

    /// <summary>Required; up to 100 characters (ARCHITECTURE Section 28.4).</summary>
    [Required(ErrorMessage = "Enter the author's name.")]
    [StringLength(100, ErrorMessage = "The name cannot be longer than 100 characters.")]
    [Display(Name = "Author name")]
    public string AuthorName { get; set; } = string.Empty;

    /// <summary>Required; up to 120 characters (ARCHITECTURE Section 28.4).</summary>
    [Required(ErrorMessage = "Enter the author's role or organization.")]
    [StringLength(120, ErrorMessage = "The role or organization cannot be longer than 120 characters.")]
    [Display(Name = "Role or organization")]
    public string RoleOrOrganization { get; set; } = string.Empty;

    /// <summary>Required; up to 220 characters (DESIGN 8.16).</summary>
    [Required(ErrorMessage = "Enter the quote.")]
    [StringLength(QuoteMaxLength, ErrorMessage = "The quote cannot be longer than 220 characters.")]
    [Display(Name = "Quote")]
    public string Quote { get; set; } = string.Empty;

    /// <summary>Required; 0 to 999, where a lower number appears first on Home.</summary>
    [Range(0, 999, ErrorMessage = "Enter a display order between 0 and 999.")]
    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    /// <summary>The Active/Inactive status (an inactive testimonial never reaches Home).</summary>
    [Display(Name = "Status")]
    public bool IsActive { get; set; } = true;

    /// <summary>The stored avatar path, shown as the preview; <c>null</c> when none is stored.</summary>
    public string? AvatarPath { get; set; }

    /// <summary>The avatar chosen in this submission, or <c>null</c> to keep the stored one.</summary>
    [Display(Name = "Avatar")]
    public IFormFile? Avatar { get; set; }

    /// <summary>True when the Admin asked to clear the stored avatar.</summary>
    public bool RemoveAvatar { get; set; }

    /// <summary>True on the edit form; the page uses it for the title.</summary>
    public bool IsEdit => Id > 0;

    /// <summary>The two-letter stand-in shown while no avatar is stored, built from the entered name.</summary>
    public string Initials
    {
        get
        {
            var words = (AuthorName ?? string.Empty)
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (words.Length == 0)
            {
                return "T";
            }

            if (words.Length == 1)
            {
                var single = words[0];
                return single.Length >= 2
                    ? single[..2].ToUpperInvariant()
                    : single.ToUpperInvariant();
            }

            return string.Concat(words[0][..1], words[1][..1]).ToUpperInvariant();
        }
    }
}
