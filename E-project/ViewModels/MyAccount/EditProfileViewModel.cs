using System.ComponentModel.DataAnnotations;
using E_project.Helpers;

namespace E_project.ViewModels.MyAccount;

/// <summary>
/// The in-place profile edit form (DESIGN 7.2). It carries the same field rules as Complete Profile
/// (DESIGN 6.4; PRD 8.1) plus the editable full name; the email is shown read-only and is never saved.
/// </summary>
public sealed class EditProfileViewModel : IValidatableObject
{
    private const string PhoneErrorMessage =
        "Enter a phone number using 7 to 15 digits, with an optional leading +, spaces, or dashes.";

    /// <summary>Required; the column length is 100 (ARCHITECTURE Section 28.1).</summary>
    [Required]
    [StringLength(100, ErrorMessage = "The full name cannot be longer than 100 characters.")]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Display only: the email is read-only on this page (DESIGN 7.2). It is nullable so MVC does not
    /// add an implicit required rule to a field the user can never change.
    /// </summary>
    [Display(Name = "Email address")]
    public string? Email { get; set; }

    /// <summary>Required; 7 to 15 digits with an optional leading +, spaces, and dashes (DESIGN 6.4).</summary>
    [Required]
    [StringLength(20, ErrorMessage = "The phone number cannot be longer than 20 characters.")]
    [RegularExpression(@"^\s*\+?\d(?:[ -]*\d)*\s*$", ErrorMessage = PhoneErrorMessage)]
    [Display(Name = "Phone number")]
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>Optional; cannot be in the future or before 1900 (DESIGN 6.4).</summary>
    [DataType(DataType.Date)]
    [Display(Name = "Date of birth")]
    public DateOnly? DateOfBirth { get; set; }

    /// <summary>Required; up to 250 characters (DESIGN 6.4).</summary>
    [Required]
    [StringLength(250, ErrorMessage = "The address cannot be longer than 250 characters.")]
    [Display(Name = "Address")]
    public string Address { get; set; } = string.Empty;

    /// <summary>Optional; up to 100 characters (DESIGN 6.4).</summary>
    [StringLength(100, ErrorMessage = "The profession cannot be longer than 100 characters.")]
    [Display(Name = "Profession")]
    public string? Profession { get; set; }

    /// <summary>
    /// Enforces the rules a single data annotation cannot express: the 7-to-15 digit count and the
    /// date-of-birth range, compared against today in Pakistan time (ARCHITECTURE 29).
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PhoneNumber is not null)
        {
            var digits = PhoneNumber.Count(char.IsDigit);
            if (digits is < 7 or > 15)
            {
                yield return new ValidationResult(PhoneErrorMessage, new[] { nameof(PhoneNumber) });
            }
        }

        if (DateOfBirth is { } dateOfBirth)
        {
            if (dateOfBirth < new DateOnly(1900, 1, 1))
            {
                yield return new ValidationResult(
                    "Date of birth cannot be before 1900.",
                    new[] { nameof(DateOfBirth) });
            }
            else if (dateOfBirth > PakistanTime.TodayInPakistan())
            {
                yield return new ValidationResult(
                    "Date of birth cannot be in the future.",
                    new[] { nameof(DateOfBirth) });
            }
        }
    }
}
