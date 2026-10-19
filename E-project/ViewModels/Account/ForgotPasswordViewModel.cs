using System.ComponentModel.DataAnnotations;

namespace E_project.ViewModels.Account;

/// <summary>
/// Forgot Password form (PRD Section 8.1; DESIGN 6.4; ARCHITECTURE Section 25.5).
/// The form asks only for the email address: a reset request must never reveal whether an account
/// exists, so there is nothing else to collect.
/// </summary>
public sealed class ForgotPasswordViewModel
{
    /// <summary>Email address; the column length is 256 (ARCHITECTURE Section 28.1).</summary>
    [Required]
    [EmailAddress]
    [StringLength(256, ErrorMessage = "The email address cannot be longer than 256 characters.")]
    [Display(Name = "Email address")]
    public string Email { get; set; } = string.Empty;
}
