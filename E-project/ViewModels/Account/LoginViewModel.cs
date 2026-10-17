using System.ComponentModel.DataAnnotations;

namespace E_project.ViewModels.Account;

/// <summary>
/// Login form (PRD Section 8.1; DESIGN 6.4; ARCHITECTURE Section 25.4).
/// There is no "Keep me signed in" option (DESIGN 6.4 approved decisions), so the form has only
/// the email, the password, and the safe return URL.
/// </summary>
public sealed class LoginViewModel
{
    [Required]
    [EmailAddress]
    [Display(Name = "Email address")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    /// <summary>Kept only when it is a local URL (ARCHITECTURE Sections 25.4 and 30).</summary>
    public string? ReturnUrl { get; set; }
}
