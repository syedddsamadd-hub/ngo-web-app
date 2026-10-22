using System.ComponentModel.DataAnnotations;

namespace E_project.ViewModels.MyAccount;

/// <summary>
/// The Change password card on My Profile (DESIGN 7.2; ARCHITECTURE 26.2). The password policy
/// (8 characters with upper, lower, and digit) is Identity's, so no second rule set is copied here.
/// Local accounts only: a Google-only account sees the note instead of this form.
/// </summary>
public sealed class ChangePasswordViewModel
{
    /// <summary>Required; checked by Identity, never logged.</summary>
    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Current password")]
    public string CurrentPassword { get; set; } = string.Empty;

    /// <summary>Required; the new password must satisfy Identity's policy.</summary>
    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "New password")]
    public string NewPassword { get; set; } = string.Empty;

    /// <summary>Must match <see cref="NewPassword"/> (PRD 8.1).</summary>
    [Required]
    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "The passwords do not match.")]
    [Display(Name = "Confirm new password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
