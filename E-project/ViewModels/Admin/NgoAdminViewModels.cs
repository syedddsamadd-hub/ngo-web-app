using System.ComponentModel.DataAnnotations;
using E_project.Helpers;
using E_project.ViewModels.Shared;

namespace E_project.ViewModels.Admin;

/// <summary>
/// One row of the Admin NGO list (DESIGN 8.4): logo, name, city, registration number, active causes,
/// programmes, and status, plus the two row actions.
/// </summary>
/// <param name="Id">The NGO key.</param>
/// <param name="Name">The NGO name.</param>
/// <param name="City">The city.</param>
/// <param name="RegistrationNumberLabel">The registration number, or an em dash when none is stored.</param>
/// <param name="Initials">The two-letter stand-in shown while no logo is stored.</param>
/// <param name="LogoPath">The stored logo path, or <c>null</c>.</param>
/// <param name="ActiveCauseCount">The NGO's active causes.</param>
/// <param name="ProgrammeCount">The NGO's active programmes.</param>
/// <param name="IsActive">Whether the NGO appears on the public site.</param>
/// <param name="Status">The Active or Inactive badge (DESIGN 9.4).</param>
/// <param name="EditUrl">The edit form destination.</param>
/// <param name="StatusActionUrl">The POST destination that flips the status.</param>
public sealed record NgoListRowModel(
    int Id,
    string Name,
    string City,
    string RegistrationNumberLabel,
    string Initials,
    string? LogoPath,
    int ActiveCauseCount,
    int ProgrammeCount,
    bool IsActive,
    StatusBadgeModel Status,
    string EditUrl,
    string StatusActionUrl);

/// <summary>
/// The Admin NGO list page (DESIGN 8.3 and 8.4): the filter bar, the paged rows, the result count, and the
/// pagination, all built by the controller from one service read.
/// </summary>
public sealed class NgoListViewModel
{
    /// <summary>The toolbar filters (search and status).</summary>
    public required FilterBarModel FilterBar { get; init; }

    /// <summary>The requested page of NGOs.</summary>
    public required PagedResult<NgoListRowModel> Page { get; init; }

    /// <summary>The pagination links, built from the current filters.</summary>
    public required PaginationModel Pagination { get; init; }

    /// <summary>The result count line, in the listing pages' shared wording ("Showing 5 of 5 NGOs").</summary>
    public required string ResultCountLabel { get; init; }

    /// <summary>The Clear filters destination; the bar shows the link only while a filter is active.</summary>
    public string? ClearFiltersUrl { get; init; }

    /// <summary>True when at least one NGO exists, so the page can tell "none yet" from "no matches".</summary>
    public bool HasAnyNgo { get; init; }
}

/// <summary>
/// The Admin NGO create/edit form (DESIGN 8.4). Server-side rules follow the stored column lengths
/// (ARCHITECTURE Section 28.2); the phone rule is the one Complete Profile already uses (DESIGN 6.4).
/// The form never binds the entity (RULES Section 5).
/// </summary>
public sealed class NgoFormViewModel : IValidatableObject
{
    private const string PhoneErrorMessage =
        "Enter a phone number using 7 to 15 digits, with an optional leading +, spaces, or dashes.";

    /// <summary>The NGO key; 0 on the create form.</summary>
    public int Id { get; set; }

    /// <summary>Required; up to 150 characters (ARCHITECTURE Section 28.2).</summary>
    [Required(ErrorMessage = "Enter the NGO name.")]
    [StringLength(150, ErrorMessage = "The name cannot be longer than 150 characters.")]
    [Display(Name = "Name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Required; up to 4,000 characters (ARCHITECTURE Section 28.2).</summary>
    [Required(ErrorMessage = "Enter a description.")]
    [StringLength(4000, ErrorMessage = "The description cannot be longer than 4,000 characters.")]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    /// <summary>Required; a valid address of up to 254 characters (ARCHITECTURE Section 28.2).</summary>
    [Required(ErrorMessage = "Enter a contact email address.")]
    [StringLength(254, ErrorMessage = "The email address cannot be longer than 254 characters.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [Display(Name = "Contact email")]
    public string ContactEmail { get; set; } = string.Empty;

    /// <summary>Required; 7 to 15 digits with an optional leading +, spaces, and dashes.</summary>
    [Required(ErrorMessage = "Enter a contact phone number.")]
    [StringLength(20, ErrorMessage = "The phone number cannot be longer than 20 characters.")]
    [RegularExpression(@"^\s*\+?\d(?:[ -]*\d)*\s*$", ErrorMessage = PhoneErrorMessage)]
    [Display(Name = "Contact phone")]
    public string ContactPhone { get; set; } = string.Empty;

    /// <summary>Required; up to 250 characters (ARCHITECTURE Section 28.2).</summary>
    [Required(ErrorMessage = "Enter the address.")]
    [StringLength(250, ErrorMessage = "The address cannot be longer than 250 characters.")]
    [Display(Name = "Address")]
    public string Address { get; set; } = string.Empty;

    /// <summary>Required; up to 100 characters.</summary>
    [Required(ErrorMessage = "Enter the city.")]
    [StringLength(100, ErrorMessage = "The city cannot be longer than 100 characters.")]
    [Display(Name = "City")]
    public string City { get; set; } = string.Empty;

    /// <summary>Required; up to 100 characters.</summary>
    [Required(ErrorMessage = "Enter the province.")]
    [StringLength(100, ErrorMessage = "The province cannot be longer than 100 characters.")]
    [Display(Name = "Province")]
    public string Province { get; set; } = string.Empty;

    /// <summary>Optional; up to 60 characters.</summary>
    [StringLength(60, ErrorMessage = "The registration number cannot be longer than 60 characters.")]
    [Display(Name = "Registration number")]
    public string? RegistrationNumber { get; set; }

    /// <summary>The Active/Inactive status (RULES Section 7: an inactive NGO is not public).</summary>
    [Display(Name = "Status")]
    public bool IsActive { get; set; } = true;

    /// <summary>The stored logo path, shown as the preview; <c>null</c> when none is stored.</summary>
    public string? LogoPath { get; set; }

    /// <summary>The stored cover path, shown as the preview; <c>null</c> when none is stored.</summary>
    public string? CoverImagePath { get; set; }

    /// <summary>The logo chosen in this submission, or <c>null</c> to keep the stored one.</summary>
    [Display(Name = "Logo")]
    public IFormFile? Logo { get; set; }

    /// <summary>The cover chosen in this submission, or <c>null</c> to keep the stored one.</summary>
    [Display(Name = "Cover image")]
    public IFormFile? Cover { get; set; }

    /// <summary>True when the Admin asked to clear the stored logo.</summary>
    public bool RemoveLogo { get; set; }

    /// <summary>True when the Admin asked to clear the stored cover.</summary>
    public bool RemoveCover { get; set; }

    /// <summary>True on the edit form; the page uses it for the title and the action bar.</summary>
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
                return "N";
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
    /// Enforces the rules a single data annotation cannot express: the 7-to-15 digit count of the phone
    /// number, the same rule Complete Profile uses (DESIGN 6.4).
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrWhiteSpace(ContactPhone))
        {
            var digits = ContactPhone.Count(char.IsDigit);
            if (digits is < 7 or > 15)
            {
                yield return new ValidationResult(PhoneErrorMessage, new[] { nameof(ContactPhone) });
            }
        }
    }
}
