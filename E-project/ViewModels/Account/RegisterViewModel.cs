using System.ComponentModel.DataAnnotations;

namespace E_project.ViewModels.Account;

/// <summary>
/// Registration form (PRD Section 8.1; DESIGN 6.4; ARCHITECTURE Section 25.2).
/// Account information only: phone number, address, date of birth, and profession are collected
/// on Complete Profile after the first sign-in, so they are deliberately absent here.
/// The form never binds <c>ApplicationUser</c> (RULES Section 5).
/// </summary>
public sealed class RegisterViewModel
{
    /// <summary>Full name; the column length is 100 (ARCHITECTURE Section 28.1).</summary>
    [Required]
    [StringLength(100, ErrorMessage = "The full name cannot be longer than 100 characters.")]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    /// <summary>Email address; Identity enforces uniqueness (PRD Section 8.1).</summary>
    [Required]
    [EmailAddress]
    [StringLength(256, ErrorMessage = "The email address cannot be longer than 256 characters.")]
    [Display(Name = "Email address")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// The password itself. The policy (8 characters, upper, lower, digit) is enforced by Identity
    /// (ARCHITECTURE Section 29), so no second rule set is duplicated here.
    /// </summary>
    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    /// <summary>Must match <see cref="Password"/> (PRD Section 8.1).</summary>
    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm password")]
    [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    /// <summary>
    /// Where to go after the Complete Profile step, kept only when it is a local URL
    /// (ARCHITECTURE Sections 25.3 and 30).
    /// </summary>
    public string? ReturnUrl { get; set; }
}
