using System.ComponentModel.DataAnnotations;
using E_project.Helpers;

namespace E_project.ViewModels.Account;

/// <summary>
/// Complete Profile form (PRD Section 8.1; DESIGN 6.4; ARCHITECTURE Section 25.3).
/// Shown once after the first local or Google sign-in while
/// <see cref="Models.ApplicationUser.ProfileCompletedAtUtc"/> is empty. Phone number and address are
/// required; date of birth and profession are optional. The form never binds the entity (RULES 5).
/// </summary>
public sealed class CompleteProfileViewModel : IValidatableObject
{
    private const string PhoneErrorMessage =
        "Enter a phone number using 7 to 15 digits, with an optional leading +, spaces, or dashes.";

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

    /// <summary>Kept only when it is a local URL (ARCHITECTURE Sections 25.3 and 30).</summary>
    public string? ReturnUrl { get; set; }

    /// <summary>
    /// Enforces the rules that a single data annotation cannot express: the 7-to-15 digit count and
    /// the date-of-birth range. Dates are compared against today in Pakistan time (ARCHITECTURE 29).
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
