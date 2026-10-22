using System.Globalization;
using E_project.Helpers;
using E_project.Models;
using E_project.Services;
using E_project.Services.Profiles;
using E_project.ViewModels.MyAccount;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace E_project.Controllers;

/// <summary>
/// The signed-in user's account area (ARCHITECTURE Section 26; DESIGN Section 7; RULES Section 9.2).
/// Every action requires authentication, so a guest is sent to Login with the requested page as the
/// local return URL, and every query is scoped to the current user's id. The routes follow the existing
/// navbar links (<c>/MyAccount/...</c>); ARCHITECTURE 26.1 leaves the final route names to the
/// implementation.
/// </summary>
[Authorize]
public class MyAccountController : Controller
{
    /// <summary>The placeholder used for an optional profile value that was never filled in.</summary>
    private const string NotProvided = "Not provided";

    private readonly IProfileService _profileService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ILogger<MyAccountController> _logger;

    public MyAccountController(
        IProfileService profileService,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ILogger<MyAccountController> logger)
    {
        _profileService = profileService;
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
    }

    /// <summary>
    /// My Profile (DESIGN 7.2): the three overview figures, the incomplete-profile banner, and the
    /// read-only card. <c>?edit=true</c> swaps the card for the in-place form; no data changes on a GET.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Profile(bool edit = false)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        return View(await BuildPageAsync(user, edit, editModel: null));
    }

    /// <summary>
    /// Saves the editable profile fields (DESIGN 7.2). The email is read-only and is never taken from
    /// the form; on success the page returns to read mode with a toast (post/redirect/get).
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Profile(EditProfileViewModel edit)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        edit.FullName = edit.FullName?.Trim() ?? string.Empty;
        edit.PhoneNumber = edit.PhoneNumber?.Trim() ?? string.Empty;
        edit.Address = edit.Address?.Trim() ?? string.Empty;
        edit.Profession = string.IsNullOrWhiteSpace(edit.Profession) ? null : edit.Profession.Trim();
        // The field is shown read-only; even a tampered POST cannot change the account email here.
        edit.Email = user.Email ?? string.Empty;

        if (!ModelState.IsValid)
        {
            return View(await BuildPageAsync(user, isEditing: true, edit));
        }

        var result = await _profileService.UpdateAsync(
            user,
            new ProfileUpdateRequest(
                edit.FullName,
                edit.PhoneNumber,
                edit.DateOfBirth,
                edit.Address,
                edit.Profession));

        if (!result.Succeeded)
        {
            // Codes only: the profile fields never reach the log (ARCHITECTURE Section 30).
            _logger.LogError(
                "The profile could not be saved: {ErrorCodes}.",
                string.Join(", ", result.ErrorCodes));

            ModelState.AddModelError(string.Empty, "We could not save your profile. Please try again.");
            return View(await BuildPageAsync(user, isEditing: true, edit));
        }

        TempData["ProfileSaved"] = "Your profile has been updated.";
        return RedirectToAction(nameof(Profile));
    }

    /// <summary>
    /// Changes the password of a local account (DESIGN 7.2). A Google-only account has no password, so
    /// the POST is ignored and the page keeps showing its note; a wrong current password is reported on
    /// that field and nothing changes. Identity rotates the security stamp, so the cookie is refreshed
    /// before returning to the page.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel changePassword)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        if (!await _userManager.HasPasswordAsync(user))
        {
            return RedirectToAction(nameof(Profile));
        }

        if (!ModelState.IsValid)
        {
            return View(nameof(Profile), await BuildPageAsync(user, isEditing: false, editModel: null, changePassword));
        }

        var result = await _userManager.ChangePasswordAsync(
            user,
            changePassword.CurrentPassword,
            changePassword.NewPassword);

        if (!result.Succeeded)
        {
            AddChangePasswordErrors(result);
            return View(nameof(Profile), await BuildPageAsync(user, isEditing: false, editModel: null, changePassword));
        }

        await _signInManager.RefreshSignInAsync(user);
        TempData["PasswordChanged"] = "Your password has been updated.";
        return RedirectToAction(nameof(Profile));
    }

    /// <summary>
    /// The only identity an account query may use (RULES Section 9.2). An id taken from the URL is never
    /// trusted on its own.
    /// </summary>
    protected string? CurrentUserId => _userManager.GetUserId(User);

    /// <summary>
    /// RULES Section 9.2: a record that is missing or belongs to someone else behaves like a missing
    /// record, so account actions answer 404 for another user's id.
    /// </summary>
    protected bool IsOwnedBy(string? recordUserId) =>
        !string.IsNullOrEmpty(recordUserId)
        && string.Equals(recordUserId, CurrentUserId, StringComparison.Ordinal);

    /// <summary>
    /// Builds the page for both modes: the shared navigation summary, the three overview figures, the
    /// six read-only rows, and the edit form values.
    /// </summary>
    private async Task<MyProfileViewModel> BuildPageAsync(
        ApplicationUser user,
        bool isEditing,
        EditProfileViewModel? editModel,
        ChangePasswordViewModel? changePassword = null)
    {
        var overview = await _profileService.GetAsync(user);
        var hasPassword = await _userManager.HasPasswordAsync(user);

        var stats = new List<ProfileStatModel>
        {
            new("Total donated", Money.Format(overview.TotalDonated)),
            new("Donations made", overview.DonationsMade.ToString("N0", CultureInfo.InvariantCulture)),
            new("Programmes of interest", overview.ProgramsOfInterest.ToString("N0", CultureInfo.InvariantCulture))
        };

        var details = new List<ProfileDetailModel>
        {
            new("Full name", overview.FullName),
            new("Email", overview.Email),
            new("Phone number", Display(overview.PhoneNumber)),
            new("Date of birth", overview.DateOfBirth is { } dateOfBirth
                ? PakistanTime.FormatDate(dateOfBirth)
                : NotProvided),
            new("Address", Display(overview.Address)),
            new("Profession", Display(overview.Profession))
        };

        var edit = editModel ?? new EditProfileViewModel
        {
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber ?? string.Empty,
            DateOfBirth = user.DateOfBirth,
            Address = user.Address ?? string.Empty,
            Profession = user.Profession
        };

        return new MyProfileViewModel(
            BuildNavigation(user),
            stats,
            details,
            overview.IsComplete,
            isEditing,
            edit,
            CompleteProfileUrl(),
            hasPassword,
            changePassword ?? new ChangePasswordViewModel());
    }

    /// <summary>The shared account navigation's user summary, with the creation month in Pakistan time.</summary>
    private static AccountNavViewModel BuildNavigation(ApplicationUser user) =>
        new(
            user.FullName,
            user.Email ?? string.Empty,
            PakistanTime.ToPakistan(user.CreatedAtUtc).ToString("MMMM yyyy", CultureInfo.InvariantCulture));

    /// <summary>The Complete Profile destination for the incomplete-profile banner.</summary>
    private string CompleteProfileUrl()
    {
        var profileUrl = Url.Action(nameof(Profile), "MyAccount") ?? "/MyAccount/Profile";

        return Url.Action("CompleteProfile", "Account", new { returnUrl = profileUrl })
            ?? "/Account/CompleteProfile";
    }

    /// <summary>Shows an optional profile value or the one placeholder used for "never provided".</summary>
    private static string Display(string? value) =>
        string.IsNullOrWhiteSpace(value) ? NotProvided : value.Trim();

    /// <summary>Maps Identity's change-password errors to the field that caused them.</summary>
    private void AddChangePasswordErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            var field = error.Code switch
            {
                "PasswordMismatch" => nameof(ChangePasswordViewModel.CurrentPassword),
                "PasswordTooShort" or "PasswordRequiresNonAlphanumeric" or "PasswordRequiresDigit"
                    or "PasswordRequiresLower" or "PasswordRequiresUpper" => nameof(ChangePasswordViewModel.NewPassword),
                _ => string.Empty
            };

            // Identity's own "Incorrect password." is replaced with a sentence naming the field,
            // because DESIGN 7.2 says the wrong current password is rejected and no document
            // approves the shorter wording.
            var message = error.Code == "PasswordMismatch"
                ? "The current password is incorrect."
                : error.Description;

            ModelState.AddModelError(field, message);
        }
    }
}
