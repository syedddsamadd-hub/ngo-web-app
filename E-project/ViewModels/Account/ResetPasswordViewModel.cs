using System.ComponentModel.DataAnnotations;

namespace E_project.ViewModels.Account;

/// <summary>
/// Reset Password form (DESIGN 6.4; ARCHITECTURE Section 25.5).
/// The user id and token come from the emailed link and travel in hidden fields; the two password
/// fields are validated by the same Identity policy as registration, so no second rule set is copied.
/// </summary>
public sealed class ResetPasswordViewModel
{
    /// <summary>The account id from the reset link.</summary>
    public string? UserId { get; set; }

    /// <summary>The single-use reset token from the reset link. Never logged.</summary>
    public string? Token { get; set; }

    /// <summary>New password; the policy (8 characters, upper, lower, digit) is Identity's.</summary>
    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "New password")]
    public string Password { get; set; } = string.Empty;

    /// <summary>Must match <see cref="Password"/> (PRD Section 8.1).</summary>
    [Required]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
    [Display(Name = "Confirm new password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
