using System.ComponentModel.DataAnnotations;
using E_project.Helpers;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Admin;

/// <summary>
/// One row of the Admin Partners list (DESIGN 8.7): logo, name, partnership type, website, and status,
/// plus the two row actions. Partners are one of the content types DESIGN 8.7 allows to delete.
/// </summary>
/// <param name="Id">The partner key.</param>
/// <param name="Name">The partner name.</param>
/// <param name="PartnershipType">The partnership type, shown as a chip on the public page.</param>
/// <param name="WebsiteUrl">The stored website URL, or <c>null</c>.</param>
/// <param name="Description">The short plain-text description.</param>
/// <param name="LogoPath">The stored logo path, or <c>null</c> for the initials.</param>
/// <param name="Initials">The two-letter stand-in shown while no logo is stored.</param>
/// <param name="IsActive">Whether the public partners page shows the partner.</param>
/// <param name="Status">The Active or Inactive badge (DESIGN 9.4).</param>
/// <param name="EditUrl">The edit form destination.</param>
/// <param name="DeleteUrl">The POST destination of the permanent delete.</param>
public sealed record PartnerListRowModel(
    int Id,
    string Name,
    string PartnershipType,
    string? WebsiteUrl,
    string Description,
    string? LogoPath,
    string Initials,
    bool IsActive,
    StatusBadgeModel Status,
    string EditUrl,
    string DeleteUrl);

/// <summary>
/// The Admin Partners list page (DESIGN 8.3 and 8.7): the filter bar, the paged rows, the result count, and
/// the pagination, all built by the controller from one service read.
/// </summary>
public sealed class PartnerListViewModel
{
    /// <summary>The toolbar filters (search and status).</summary>
    public required FilterBarModel FilterBar { get; init; }

    /// <summary>The requested page of partners.</summary>
    public required PagedResult<PartnerListRowModel> Page { get; init; }

    /// <summary>The pagination links, built from the current filters.</summary>
    public required PaginationModel Pagination { get; init; }

    /// <summary>The result count line, in the listing pages' shared wording.</summary>
    public required string ResultCountLabel { get; init; }

    /// <summary>The Clear filters destination; the bar shows the link only while a filter is active.</summary>
    public string? ClearFiltersUrl { get; init; }

    /// <summary>True when at least one partner exists, so the page can tell "none yet" from "no matches".</summary>
    public bool HasAnyPartner { get; init; }
}

/// <summary>
/// The Admin partner create/edit form (DESIGN 8.7). Server-side rules follow the stored column lengths
/// (ARCHITECTURE Section 28.4). The form never binds the entity (RULES Section 5).
/// </summary>
public sealed class PartnerFormViewModel : IValidatableObject
{
    /// <summary>The partner key; 0 on the create form.</summary>
    public int Id { get; set; }

    /// <summary>Required; up to 150 characters (ARCHITECTURE Section 28.4).</summary>
    [Required(ErrorMessage = "Enter the partner name.")]
    [StringLength(150, ErrorMessage = "The name cannot be longer than 150 characters.")]
    [Display(Name = "Name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Required; up to 60 characters (ARCHITECTURE Section 28.4).</summary>
    [Required(ErrorMessage = "Enter the partnership type.")]
    [StringLength(60, ErrorMessage = "The partnership type cannot be longer than 60 characters.")]
    [Display(Name = "Partnership type")]
    public string PartnershipType { get; set; } = string.Empty;

    /// <summary>Optional; an absolute http or https address, up to 260 characters.</summary>
    [StringLength(260, ErrorMessage = "The website cannot be longer than 260 characters.")]
    [Display(Name = "Website")]
    public string? WebsiteUrl { get; set; }

    /// <summary>Required; up to 500 characters (ARCHITECTURE Section 28.4).</summary>
    [Required(ErrorMessage = "Enter a description.")]
    [StringLength(500, ErrorMessage = "The description cannot be longer than 500 characters.")]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    /// <summary>The Active/Inactive status (an inactive partner never reaches the public page).</summary>
    [Display(Name = "Status")]
    public bool IsActive { get; set; } = true;

    /// <summary>The stored logo path, shown as the preview; <c>null</c> when none is stored.</summary>
    public string? LogoPath { get; set; }

    /// <summary>The logo chosen in this submission, or <c>null</c> to keep the stored one.</summary>
    [Display(Name = "Logo")]
    public IFormFile? Logo { get; set; }

    /// <summary>True when the Admin asked to clear the stored logo.</summary>
    public bool RemoveLogo { get; set; }

    /// <summary>True on the edit form; the page uses it for the title.</summary>
    public bool IsEdit => Id > 0;

    /// <summary>The two-letter stand-in shown while no logo is stored, built from the entered name.</summary>
    public string Initials
    {
        get
        {
            var words = (Name ?? string.Empty)
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (words.Length == 0)
            {
                return "P";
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

    /// <summary>
    /// Enforces the rule DESIGN 6.14 and ARCHITECTURE Section 30 imply: a website that is entered must be an
    /// absolute http or https address, because the public card only renders such a value as a link.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(WebsiteUrl))
        {
            yield break;
        }

        var trimmed = WebsiteUrl.Trim();

        var valid = Uri.TryCreate(trimmed, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

        if (!valid)
        {
            yield return new ValidationResult(
                "Enter a full website address starting with http:// or https://.",
                new[] { nameof(WebsiteUrl) });
        }
    }
}
