using System.Security.Claims;
using E_project.Data;
using E_project.Helpers;
using E_project.Models;
using E_project.Options;
using E_project.Services;
using E_project.Services.Email;
using E_project.Services.RateLimiting;
using E_project.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace E_project.Controllers;

/// <summary>
/// Account pages (ARCHITECTURE Section 25.1): Register (P2-01), Login (P2-02), Google sign-in
/// (P2-03), Forgot Password (P2-04), Reset Password (P2-05), and Complete Profile (P2-06, the
/// one-time step after the first local or Google sign-in). State-changing posts are protected by
/// the global anti-forgery filter (P0-03).
/// </summary>
public class AccountController : Controller
{
    /// <summary>The approved duplicate-email message (DESIGN 6.4).</summary>
    private const string DuplicateEmailMessage =
        "An account with this email already exists. Log in or reset your password.";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IEmailService _emailService;
    private readonly IRateLimitService _rateLimitService;
    private readonly AppOptions _appOptions;
    private readonly GoogleOptions _googleOptions;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IEmailService emailService,
        IRateLimitService rateLimitService,
        IOptions<AppOptions> appOptions,
        IOptions<GoogleOptions> googleOptions,
        ILogger<AccountController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _emailService = emailService;
        _rateLimitService = rateLimitService;
        _appOptions = appOptions.Value;
        _googleOptions = googleOptions.Value;
        _logger = logger;
    }

    /// <summary>Register page (DESIGN 6.4). A signed-in visitor is sent Home.</summary>
    [HttpGet]
    public IActionResult Register(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        ViewData["GoogleEnabled"] = _googleOptions.IsConfigured;

        return View(new RegisterViewModel
        {
            ReturnUrl = NormalizeReturnUrl(returnUrl)
        });
    }

    /// <summary>
    /// Creates the account, assigns the <c>User</c> role, signs the new user in, sends the welcome
    /// email, and sends them to Complete Profile (ARCHITECTURE Section 25.3). Email failure never
    /// blocks registration: <see cref="IEmailService"/> reports it and logs safely.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        ViewData["GoogleEnabled"] = _googleOptions.IsConfigured;

        model.ReturnUrl = NormalizeReturnUrl(model.ReturnUrl);

        model.FullName = model.FullName?.Trim() ?? string.Empty;
        model.Email = model.Email?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(model.FullName))
        {
            ModelState.AddModelError(nameof(RegisterViewModel.FullName), "The Full name field is required.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // The approved duplicate-email message, checked before Identity so the wording is ours.
        if (await _userManager.FindByEmailAsync(model.Email) is not null)
        {
            ModelState.AddModelError(nameof(RegisterViewModel.Email), DuplicateEmailMessage);
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FullName = model.FullName,
            CreatedAtUtc = DateTimeOffset.UtcNow
            // ProfileCompletedAtUtc stays null: Complete Profile is the next step (P2-06).
        };

        var createResult = await _userManager.CreateAsync(user, model.Password);
        if (!createResult.Succeeded)
        {
            AddIdentityErrors(createResult);
            return View(model);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, DbInitializer.UserRole);
        if (!roleResult.Succeeded)
        {
            // The roles are seeded at startup (P0-06), so this should not happen; log the codes only
            // (never the address or password) and keep the account usable.
            _logger.LogError(
                "The User role could not be assigned to a new account: {ErrorCodes}.",
                string.Join(", ", roleResult.Errors.Select(error => error.Code)));
        }

        await _signInManager.SignInAsync(user, isPersistent: false);

        await SendWelcomeEmailAsync(user);

        return model.ReturnUrl is null
            ? RedirectToAction(nameof(CompleteProfile))
            : RedirectToAction(nameof(CompleteProfile), new { returnUrl = model.ReturnUrl });
    }

    /// <summary>
    /// Login page (DESIGN 6.4). A signed-in visitor is sent Home; the return URL is kept only when
    /// it is local.
    /// </summary>
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        ViewData["GoogleEnabled"] = _googleOptions.IsConfigured;
        ViewData["LoginError"] = TempData["LoginError"] as string;
        ViewData["LoginNotice"] = TempData["LoginNotice"] as string;

        return View(new LoginViewModel
        {
            ReturnUrl = NormalizeReturnUrl(returnUrl)
        });
    }

    /// <summary>
    /// Password sign-in with lockout (ARCHITECTURE Section 25.4): one generic failure message, five
    /// failed attempts lock the account for five minutes, and only local return URLs are followed.
    /// A user whose profile is still empty is sent to Complete Profile first (Section 25.3).
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        ViewData["GoogleEnabled"] = _googleOptions.IsConfigured;

        model.ReturnUrl = NormalizeReturnUrl(model.ReturnUrl);
        model.Email = model.Email?.Trim() ?? string.Empty;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // The user name is the email address (registration sets UserName = Email).
        var result = await _signInManager.PasswordSignInAsync(
            model.Email,
            model.Password,
            isPersistent: false,
            lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            // Approved copy (DESIGN 6.4).
            ModelState.AddModelError(string.Empty, "Too many attempts. Please try again in 5 minutes.");
            return View(model);
        }

        if (!result.Succeeded)
        {
            // Never say which part was wrong (DESIGN 6.4).
            ModelState.AddModelError(string.Empty, "Incorrect email or password.");
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user is not null && user.ProfileCompletedAtUtc is null)
        {
            return model.ReturnUrl is null
                ? RedirectToAction(nameof(CompleteProfile))
                : RedirectToAction(nameof(CompleteProfile), new { returnUrl = model.ReturnUrl });
        }

        if (model.ReturnUrl is not null)
        {
            return Redirect(model.ReturnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    /// <summary>
    /// Forgot Password page (DESIGN 6.4). A signed-in visitor is sent Home, because password reset is
    /// for people who cannot sign in. The success state is shown after the POST redirects back here.
    /// </summary>
    [HttpGet]
    public IActionResult ForgotPassword()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        ViewData["ResetLinkSentTo"] = TempData["ResetLinkSentTo"] as string;

        return View(new ForgotPasswordViewModel());
    }

    /// <summary>
    /// Requests a password reset link (ARCHITECTURE Section 25.5; DESIGN 6.4): the response is identical
    /// whether or not the email belongs to an account, the approved per-email and per-IP limits apply,
    /// and a blocked request neither sends mail nor changes the page.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        model.Email = model.Email?.Trim() ?? string.Empty;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Per-email and per-IP limits together (ARCHITECTURE Section 29). A refused attempt must not
        // reveal whether the address is registered, so it still shows the same success state below.
        var limit = _rateLimitService.TryConsume(new[]
        {
            new RateLimitRequest(RateLimitPolicy.PasswordResetPerEmailAddress, model.Email),
            new RateLimitRequest(
                RateLimitPolicy.PasswordResetPerIpAddress,
                HttpContext.Connection.RemoteIpAddress?.ToString())
        });

        if (!limit.Allowed)
        {
            // No address, IP, token, or link in the log (ARCHITECTURE Section 30).
            _logger.LogInformation(
                "A password reset request was not processed because the {Policy} limit was reached.",
                limit.PolicyName);
        }
        else
        {
            var user = await _userManager.FindByEmailAsync(model.Email);

            // An unknown address sends nothing; the page looks exactly the same either way.
            if (user is not null)
            {
                await SendPasswordResetEmailAsync(user);
            }
        }

        TempData["ResetLinkSentTo"] = model.Email;

        return RedirectToAction(nameof(ForgotPassword));
    }

    /// <summary>
    /// Reset Password page (DESIGN 6.4; ARCHITECTURE Section 25.5), reached from the emailed link. A
    /// signed-in visitor is sent Home like the other account pages. A link with no token or an unknown
    /// account shows the approved invalid-link state instead of a form.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ResetPassword(string? userId = null, string? token = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        var user = string.IsNullOrWhiteSpace(userId) ? null : await _userManager.FindByIdAsync(userId);

        if (user is null || string.IsNullOrWhiteSpace(token))
        {
            return ShowInvalidResetLink();
        }

        return View(new ResetPasswordViewModel
        {
            UserId = userId,
            Token = token
        });
    }

    /// <summary>
    /// Sets the new password (ARCHITECTURE Section 25.5). Identity validates the token and its 5-minute
    /// lifetime, and the security stamp change ends existing sessions and invalidates other reset
    /// tokens. Success returns to Login with the approved success alert; an expired or tampered token
    /// shows the approved invalid-link state. Tokens and passwords are never logged.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = string.IsNullOrWhiteSpace(model.UserId) ? null : await _userManager.FindByIdAsync(model.UserId);

        if (user is null || string.IsNullOrWhiteSpace(model.Token))
        {
            return ShowInvalidResetLink();
        }

        var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);

        if (result.Succeeded)
        {
            TempData["LoginNotice"] = "Your password has been reset. Please log in.";
            return RedirectToAction(nameof(Login));
        }

        // The default provider reports an expired, tampered, or already-used token as InvalidToken
        // (DESIGN 6.4's approved invalid-link state). Everything else is the password policy.
        if (result.Errors.Any(error => error.Code == "InvalidToken"))
        {
            return ShowInvalidResetLink();
        }

        AddResetPasswordErrors(result);
        return View(model);
    }

    /// <summary>
    /// Signs the user out (P2-07; DESIGN 2.4 and 7.1). Logout is a POST carrying the global
    /// anti-forgery token (RULES Section 8), so neither a link nor a cross-site GET can sign anyone
    /// out. There is no confirmation dialog and no message (DESIGN 7.1): the navbar simply returns
    /// to its guest state. A guest who posts here is already signed out and still goes Home.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();

        return RedirectToAction("Index", "Home");
    }

    /// <summary>
    /// Starts the Google challenge (ARCHITECTURE Section 25.6; DESIGN 6.4). It is a POST with
    /// anti-forgery and carries only a safe local return URL. The scheme exists only when the secrets
    /// are configured, so a direct POST otherwise returns to Login.
    /// </summary>
    [HttpPost]
    public IActionResult ExternalLogin(string? returnUrl = null)
    {
        if (!_googleOptions.IsConfigured)
        {
            return RedirectToAction(nameof(Login));
        }

        var redirectUrl = Url.Action(
            nameof(ExternalLoginCallback),
            "Account",
            new { returnUrl = NormalizeReturnUrl(returnUrl) });

        var properties = _signInManager.ConfigureExternalAuthenticationProperties("Google", redirectUrl);

        return Challenge(properties, "Google");
    }

    /// <summary>
    /// Google callback (ARCHITECTURE Section 25.6): an existing external login signs in; otherwise a
    /// Google-confirmed email links to the local account with that address, and only when no account
    /// exists is a new <c>User</c> created. External sign-in never changes an existing user's roles.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
    {
        returnUrl = NormalizeReturnUrl(returnUrl);

        if (!_googleOptions.IsConfigured)
        {
            return RedirectToAction(nameof(Login));
        }

        if (remoteError is not null)
        {
            return ExternalLoginFailure(returnUrl);
        }

        var info = await _signInManager.GetExternalLoginInfoAsync();
        if (info is null || !string.Equals(info.LoginProvider, "Google", StringComparison.Ordinal))
        {
            return ExternalLoginFailure(returnUrl);
        }

        var signIn = await _signInManager.ExternalLoginSignInAsync(
            info.LoginProvider,
            info.ProviderKey,
            isPersistent: false,
            bypassTwoFactor: true);

        if (signIn.Succeeded)
        {
            var linkedUser = await _userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);
            return FinishExternalSignIn(linkedUser, returnUrl);
        }

        if (signIn.IsLockedOut)
        {
            TempData["LoginError"] = "Too many attempts. Please try again in 5 minutes.";
            return RedirectToAction(nameof(Login), new { returnUrl });
        }

        var email = info.Principal.FindFirstValue(ClaimTypes.Email);
        var emailVerified = string.Equals(
            info.Principal.FindFirstValue("email_verified"),
            "true",
            StringComparison.OrdinalIgnoreCase);

        // Linking needs a Google-confirmed address (ARCHITECTURE Section 25.6); otherwise someone could
        // attach a Google login to an address they do not own.
        if (string.IsNullOrWhiteSpace(email) || !emailVerified)
        {
            return ExternalLoginFailure(returnUrl);
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = info.Principal.FindFirstValue(ClaimTypes.Name) ?? email,
                CreatedAtUtc = DateTimeOffset.UtcNow
            };

            var createResult = await _userManager.CreateAsync(user);
            if (!createResult.Succeeded)
            {
                _logger.LogWarning(
                    "A Google sign-in could not create an account: {ErrorCodes}.",
                    string.Join(", ", createResult.Errors.Select(error => error.Code)));

                return ExternalLoginFailure(returnUrl);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, DbInitializer.UserRole);
            if (!roleResult.Succeeded)
            {
                _logger.LogError(
                    "The User role could not be assigned to a new Google account: {ErrorCodes}.",
                    string.Join(", ", roleResult.Errors.Select(error => error.Code)));
            }
        }

        var addLogin = await _userManager.AddLoginAsync(user, info);
        if (!addLogin.Succeeded && addLogin.Errors.Any(error => error.Code != "LoginAlreadyAssociated"))
        {
            _logger.LogWarning(
                "A Google login could not be linked to an existing account: {ErrorCodes}.",
                string.Join(", ", addLogin.Errors.Select(error => error.Code)));

            return ExternalLoginFailure(returnUrl);
        }

        await _signInManager.SignInAsync(user, isPersistent: false);

        return FinishExternalSignIn(user, returnUrl);
    }

    /// <summary>
    /// Complete Profile page (DESIGN 6.4; PRD Section 8.1; ARCHITECTURE Section 25.3). It is shown
    /// only while the profile is incomplete; a user who already saved it goes to the safe local
    /// return URL or Home, so the step never appears twice. Any saved values are filled in, so a
    /// retried save does not lose them.
    /// </summary>
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> CompleteProfile(string? returnUrl = null)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var safeReturnUrl = NormalizeReturnUrl(returnUrl);

        if (user.ProfileCompletedAtUtc is not null)
        {
            return RedirectToSafeReturnUrl(safeReturnUrl);
        }

        return View(new CompleteProfileViewModel
        {
            PhoneNumber = user.PhoneNumber ?? string.Empty,
            DateOfBirth = user.DateOfBirth,
            Address = user.Address ?? string.Empty,
            Profession = user.Profession,
            ReturnUrl = safeReturnUrl
        });
    }

    /// <summary>
    /// Saves the required phone number and address and the optional date of birth and profession,
    /// then marks the profile complete (ARCHITECTURE Section 25.3). The user is never shown this page
    /// again; they continue to the safe return URL or Home (ARCHITECTURE Section 30).
    /// </summary>
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CompleteProfile(CompleteProfileViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        model.ReturnUrl = NormalizeReturnUrl(model.ReturnUrl);

        // A repeated POST after the profile is saved neither overwrites it nor shows the page again.
        if (user.ProfileCompletedAtUtc is not null)
        {
            return RedirectToSafeReturnUrl(model.ReturnUrl);
        }

        model.PhoneNumber = model.PhoneNumber?.Trim() ?? string.Empty;
        model.Address = model.Address?.Trim() ?? string.Empty;
        model.Profession = string.IsNullOrWhiteSpace(model.Profession) ? null : model.Profession.Trim();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        user.PhoneNumber = model.PhoneNumber;
        user.Address = model.Address;
        user.DateOfBirth = model.DateOfBirth;
        user.Profession = model.Profession;
        user.ProfileCompletedAtUtc = DateTimeOffset.UtcNow;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            // Codes only: the profile fields and the address never reach the log (ARCHITECTURE 30).
            _logger.LogError(
                "The profile could not be saved: {ErrorCodes}.",
                string.Join(", ", result.Errors.Select(error => error.Code)));

            ModelState.AddModelError(string.Empty, "We could not save your profile. Please try again.");
            return View(model);
        }

        return RedirectToSafeReturnUrl(model.ReturnUrl);
    }

    /// <summary>Keeps a return URL only when it is local (ARCHITECTURE Section 30).</summary>
    private string? NormalizeReturnUrl(string? returnUrl)
    {
        var safe = Url.LocalOrFallback(returnUrl, string.Empty);

        return string.IsNullOrEmpty(safe) ? null : safe;
    }

    /// <summary>
    /// After a successful Google sign-in: Complete Profile while the profile is still empty, otherwise
    /// the safe return URL or Home (ARCHITECTURE Section 25.3).
    /// </summary>
    private IActionResult FinishExternalSignIn(ApplicationUser? user, string? returnUrl)
    {
        if (user is not null && user.ProfileCompletedAtUtc is null)
        {
            return returnUrl is null
                ? RedirectToAction(nameof(CompleteProfile))
                : RedirectToAction(nameof(CompleteProfile), new { returnUrl });
        }

        return RedirectToSafeReturnUrl(returnUrl);
    }

    /// <summary>Follows an already-normalized local return URL, or goes Home.</summary>
    private IActionResult RedirectToSafeReturnUrl(string? returnUrl)
    {
        return string.IsNullOrEmpty(returnUrl) ? RedirectToAction("Index", "Home") : Redirect(returnUrl);
    }

    /// <summary>
    /// Returns to Login with one neutral message (DESIGN 6.4 gives no Google error copy). The provider
    /// error, the code, and any token stay out of the page and the log.
    /// </summary>
    private IActionResult ExternalLoginFailure(string? returnUrl)
    {
        TempData["LoginError"] = "Google sign-in could not be completed. Please try again.";
        return RedirectToAction(nameof(Login), new { returnUrl });
    }

    /// <summary>
    /// Sends the approved welcome email (P2-01; the copy was approved by the owner on 17 Oct 2026).
    /// The link is built from the configured public base URL, never from the request host.
    /// </summary>
    private async Task SendWelcomeEmailAsync(ApplicationUser user)
    {
        if (string.IsNullOrWhiteSpace(user.Email))
        {
            return;
        }

        var baseUrl = _appOptions.PublicBaseUrl.TrimEnd('/');
        var message = new EmailMessage
        {
            ToEmail = user.Email,
            ToName = user.FullName,
            Subject = "Welcome to Give-AID",
            Heading = "Welcome to Give-AID",
            Paragraphs = new[]
            {
                "Your account is ready. You can now donate to a cause and follow your giving.",
                "Complete your profile to finish setting up your account."
            },
            Action = baseUrl.Length == 0
                ? null
                : new EmailAction("Complete your profile", $"{baseUrl}/Account/CompleteProfile")
        };

        if (!await _emailService.SendAsync(message))
        {
            // No address, password, or token in the log (ARCHITECTURE Section 30).
            _logger.LogWarning("The welcome email was not sent for a new registration.");
        }
    }

    /// <summary>
    /// Sends the password reset email (ARCHITECTURE Section 25.5; DESIGN 6.4). The token comes from the
    /// default Identity provider, whose lifetime is set once to 5 minutes in <c>Program.cs</c>; the link
    /// is built from the configured public base URL, never from the request host. The token and the
    /// link are never logged.
    /// </summary>
    private async Task SendPasswordResetEmailAsync(ApplicationUser user)
    {
        if (string.IsNullOrWhiteSpace(user.Email))
        {
            return;
        }

        var baseUrl = _appOptions.PublicBaseUrl.TrimEnd('/');
        if (baseUrl.Length == 0)
        {
            _logger.LogWarning(
                "The password reset email was not sent because App:PublicBaseUrl is not set.");
            return;
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var link = $"{baseUrl}/Account/ResetPassword"
            + $"?userId={Uri.EscapeDataString(user.Id)}"
            + $"&token={Uri.EscapeDataString(token)}";

        var message = new EmailMessage
        {
            ToEmail = user.Email,
            ToName = user.FullName,
            Subject = "Reset your Give-AID password",
            Heading = "Reset your password",
            Paragraphs = new[]
            {
                "We received a request to reset the password for your Give-AID account.",
                "Use the button below to choose a new password."
            },
            Action = new EmailAction("Reset your password", link),
            Note = "This link is valid for 5 minutes. If you did not request a password reset, "
                + "you can ignore this email."
        };

        if (!await _emailService.SendAsync(message))
        {
            _logger.LogWarning("The password reset email was not sent.");
        }
    }

    /// <summary>
    /// The approved invalid or expired link state (DESIGN 6.4): the form is replaced by the error alert
    /// and a link to request a new one. The submitted token is not kept or shown again.
    /// </summary>
    private IActionResult ShowInvalidResetLink()
    {
        ViewData["ResetLinkInvalid"] = true;

        return View("ResetPassword", new ResetPasswordViewModel());
    }

    /// <summary>Attaches Identity's password-policy messages to the new-password field.</summary>
    private void AddResetPasswordErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            var field = error.Code switch
            {
                "PasswordTooShort" or "PasswordRequiresNonAlphanumeric" or "PasswordRequiresDigit"
                    or "PasswordRequiresLower" or "PasswordRequiresUpper" => nameof(ResetPasswordViewModel.Password),
                _ => string.Empty
            };

            ModelState.AddModelError(field, error.Description);
        }
    }

    /// <summary>Attaches Identity's messages to the field that caused them.</summary>
    private void AddIdentityErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            var field = error.Code switch
            {
                "DuplicateEmail" or "DuplicateUserName" or "InvalidEmail" => nameof(RegisterViewModel.Email),
                "PasswordTooShort" or "PasswordRequiresNonAlphanumeric" or "PasswordRequiresDigit"
                    or "PasswordRequiresLower" or "PasswordRequiresUpper" => nameof(RegisterViewModel.Password),
                _ => string.Empty
            };

            ModelState.AddModelError(field, error.Description);
        }
    }
}
