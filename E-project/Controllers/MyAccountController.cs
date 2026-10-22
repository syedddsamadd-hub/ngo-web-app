using System.Globalization;
using E_project.Helpers;
using E_project.Models;
using E_project.Options;
using E_project.Services;
using E_project.Services.Contact;
using E_project.Services.Donations;
using E_project.Services.Profiles;
using E_project.Services.Programs;
using E_project.ViewModels.MyAccount;
using E_project.ViewModels.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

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
    private readonly IDonationService _donationService;
    private readonly IProgramInterestService _programInterestService;
    private readonly IContactQueryService _contactQueryService;
    private readonly SupportOptions _supportOptions;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ILogger<MyAccountController> _logger;

    public MyAccountController(
        IProfileService profileService,
        IDonationService donationService,
        IProgramInterestService programInterestService,
        IContactQueryService contactQueryService,
        IOptions<SupportOptions> supportOptions,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ILogger<MyAccountController> logger)
    {
        _profileService = profileService;
        _donationService = donationService;
        _programInterestService = programInterestService;
        _contactQueryService = contactQueryService;
        _supportOptions = supportOptions.Value;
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
    /// My Donations (DESIGN 7.3): the account summary, the status and year filters, and the paged
    /// history, newest first. Every row comes from the owner-scoped service read, so another user's
    /// donation can never appear.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Donations(
        string? status,
        int? year,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var chosenStatus = ParseDonationStatus(status);
        var history = await _donationService.GetHistoryAsync(
            user.Id,
            new DonationHistoryQuery(chosenStatus, year, page),
            cancellationToken);

        // A year with no donations is ignored by the service, so the select must show it as "All years".
        var chosenYear = year is { } requested && history.Years.Contains(requested) ? requested : (int?)null;

        var rows = history.Items.Items
            .Select(item => new DonationRowModel(
                item.Id,
                PakistanTime.FormatDate(item.CreatedAtUtc),
                item.CauseName,
                item.NgoName,
                Money.Format(item.Amount),
                "Card (demo)",
                StatusBadges.ForDonation(item.Status),
                ReceiptUrl(item.Id)))
            .ToList();

        var statusOptions = new List<DonationFilterOption>
        {
            new(string.Empty, "All", chosenStatus is null),
            new("success", "Success", chosenStatus == DonationStatus.Success),
            new("pending", "Pending", chosenStatus == DonationStatus.Pending),
            new("failed", "Failed", chosenStatus == DonationStatus.Failed)
        };

        var yearOptions = new List<DonationFilterOption>
        {
            new(string.Empty, "All years", chosenYear is null)
        };
        yearOptions.AddRange(history.Years.Select(value => new DonationFilterOption(
            value.ToString(CultureInfo.InvariantCulture),
            value.ToString(CultureInfo.InvariantCulture),
            value == chosenYear)));

        var hasActiveFilter = chosenStatus is not null || chosenYear is not null;

        return View(new MyDonationsViewModel
        {
            Navigation = BuildNavigation(user),
            Stats = new List<ProfileStatModel>
            {
                new("Total donated", Money.Format(history.TotalDonated)),
                new("Number of donations", history.DonationsMade.ToString("N0", CultureInfo.InvariantCulture)),
                new("Causes supported", history.CausesSupported.ToString("N0", CultureInfo.InvariantCulture))
            },
            Filter = new DonationFilterModel(
                statusOptions,
                yearOptions,
                hasActiveFilter ? DonationListUrl(status: null, year: null, page: 1) : null),
            Rows = rows,
            Pagination = new PaginationModel(
                history.Items.Page,
                history.Items.TotalPages,
                number => DonationListUrl(chosenStatus, chosenYear, number)),
            HasAnyDonations = history.DonationsMade > 0,
            FilterActionUrl = DonationListUrl(status: null, year: null, page: 1),
            DonateUrl = Url.Action("Index", "Cause") ?? "/Causes"
        });
    }

    /// <summary>
    /// One donation receipt (DESIGN 7.3). The service read is scoped to the signed-in owner, so another
    /// user's donation answers 404 (RULES Section 9.2). A failed payment also offers the retry that
    /// keeps its cause and amount.
    /// </summary>
    [HttpGet("MyAccount/Donations/{id:int}")]
    public async Task<IActionResult> Receipt(int id, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var receipt = await _donationService.GetReceiptAsync(id, user.Id, cancellationToken);
        if (receipt is null)
        {
            return NotFound();
        }

        return View(new DonationReceiptViewModel
        {
            Navigation = BuildNavigation(user),
            Reference = receipt.Reference,
            DateLabel = PakistanTime.FormatDateTime(receipt.CreatedAtUtc),
            CauseName = receipt.CauseName,
            CauseUrl = Url.Action("Details", "Cause", new { id = receipt.CauseId })
                ?? $"/Cause/Details/{receipt.CauseId}",
            NgoName = receipt.NgoName,
            NgoUrl = Url.Action("Details", "Ngo", new { id = receipt.NgoId })
                ?? $"/Ngo/Details/{receipt.NgoId}",
            AmountLabel = Money.Format(receipt.Amount),
            Status = StatusBadges.ForDonation(receipt.Status),
            BackUrl = DonationListUrl(status: null, year: null, page: 1),
            TryAgainUrl = receipt.Status == DonationStatus.Failed
                ? Url.Action("Create", "Donate", new { causeId = receipt.CauseId, amount = receipt.Amount })
                    ?? $"/Donate/Create?causeId={receipt.CauseId}&amount={receipt.Amount}"
                : null
        });
    }

    /// <summary>
    /// My Programs (DESIGN 7.4): the signed-in user's active programme interests, newest first, with the
    /// Upcoming or Completed chip and the withdrawal action for upcoming ones. The service read is
    /// owner-scoped, so no other user's interest can appear.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Programs(int page = 1, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var listing = await _programInterestService.GetMyProgramsAsync(user.Id, page, cancellationToken);
        var today = PakistanTime.TodayInPakistan();

        var rows = listing.Items.Items
            .Select(item => BuildProgramRow(item, listing.Items.Page, today))
            .ToList();

        return View(new MyProgramsViewModel
        {
            Navigation = BuildNavigation(user),
            Rows = rows,
            Pagination = new PaginationModel(
                listing.Items.Page,
                listing.Items.TotalPages,
                number => ProgramsUrl(number)),
            IsEmpty = listing.Items.TotalCount == 0,
            BrowseUrl = Url.Action("Index", "Program") ?? "/Programmes"
        });
    }

    /// <summary>
    /// Withdraws one interest (DESIGN 7.4; PRD Section 10) and returns to the list with a success toast.
    /// The row is set to Withdrawn rather than deleted, so the interest can be shown again later. A
    /// missing, inactive, or already-started programme answers 404 (RULES Section 9.2), and a repeated
    /// POST simply returns to the list because the outcome is already true.
    /// </summary>
    [HttpPost("MyAccount/Programs/{id:int}/Withdraw")]
    public async Task<IActionResult> WithdrawInterest(
        int id,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var userId = CurrentUserId;
        if (userId is null)
        {
            return Challenge();
        }

        var outcome = await _programInterestService.WithdrawAsync(id, userId, cancellationToken);

        switch (outcome)
        {
            case ProgramInterestWithdrawOutcome.NotFound:
            case ProgramInterestWithdrawOutcome.Ended:
                return NotFound();

            case ProgramInterestWithdrawOutcome.Withdrawn:
                TempData["InterestWithdrawn"] = "Your interest has been withdrawn.";
                break;

            default:
                // Nothing is active to withdraw (a double submit), so the list is simply shown again.
                break;
        }

        return page > 1
            ? RedirectToAction(nameof(Programs), new { page })
            : RedirectToAction(nameof(Programs));
    }

    /// <summary>
    /// My Queries (DESIGN 7.6): the signed-in user's own queries, newest first, with their status and,
    /// while a query is unanswered, when a reply is expected. The read is scoped to the owner, so a guest
    /// query and another user's query can never appear (RULES Section 9.2).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Queries(int page = 1, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var listing = await _contactQueryService.GetMyQueriesAsync(user.Id, page, cancellationToken);
        var replyTargetHours = _supportOptions.ReplyTargetHours;

        var rows = listing.Items.Items
            .Select(item => new MyQueryRowModel(
                item.Id,
                item.Subject,
                PakistanTime.FormatDate(item.CreatedAtUtc),
                StatusBadges.ForQuery(item.Status),
                item.IsAnswered
                    ? null
                    : $"Reply expected by {PakistanTime.FormatDateTime(item.CreatedAtUtc.AddHours(replyTargetHours))}",
                QueryUrl(item.Id)))
            .ToList();

        return View(new MyQueriesViewModel
        {
            Navigation = BuildNavigation(user),
            Rows = rows,
            Pagination = new PaginationModel(
                listing.Items.Page,
                listing.Items.TotalPages,
                number => MyQueriesUrl(number)),
            IsEmpty = listing.Items.TotalCount == 0,
            RaiseQueryUrl = HelpQueryFormUrl()
        });
    }

    /// <summary>
    /// One query and the team's reply (DESIGN 7.6). The owner-scoped read answers 404 for a query that is
    /// missing or belongs to someone else (RULES Section 9.2).
    /// </summary>
    [HttpGet("MyAccount/Queries/{id:int}")]
    public async Task<IActionResult> Query(int id, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var query = await _contactQueryService.GetMyQueryAsync(id, user.Id, cancellationToken);
        if (query is null)
        {
            return NotFound();
        }

        return View(new MyQueryThreadViewModel
        {
            Navigation = BuildNavigation(user),
            Subject = query.Subject,
            Status = StatusBadges.ForQuery(query.Status),
            AuthorName = query.Name,
            RaisedOnText = PakistanTime.FormatDateTime(query.CreatedAtUtc),
            MessageText = query.Message,
            ReplyText = query.ReplyText,
            ReplyDateText = query.RepliedAtUtc is { } repliedAt
                ? PakistanTime.FormatDateTime(repliedAt)
                : null,
            ReplyTargetHours = _supportOptions.ReplyTargetHours,
            BackUrl = MyQueriesUrl(1),
            RaiseQueryUrl = HelpQueryFormUrl()
        });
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

    /// <summary>
    /// DESIGN 7.3's status select values; anything else (including a hand-edited value) means "All", the
    /// same safe fallback the public listings use.
    /// </summary>
    private static DonationStatus? ParseDonationStatus(string? value) =>
        value?.Trim().ToLowerInvariant() switch
        {
            "success" => DonationStatus.Success,
            "pending" => DonationStatus.Pending,
            "failed" => DonationStatus.Failed,
            _ => null
        };

    /// <summary>
    /// Builds a My Donations URL with only the values that are set, so the filter form and the page links
    /// never carry empty parameters.
    /// </summary>
    private string DonationListUrl(DonationStatus? status, int? year, int page)
    {
        var values = new RouteValueDictionary();

        // The first page needs no page value, so the Clear link and the form action stay clean.
        if (page > 1)
        {
            values["page"] = page;
        }

        if (status is { } chosenStatus)
        {
            values["status"] = chosenStatus.ToString().ToLowerInvariant();
        }

        if (year is { } chosenYear)
        {
            values["year"] = chosenYear;
        }

        return Url.Action(nameof(Donations), "MyAccount", values) ?? "/MyAccount/Donations";
    }

    /// <summary>The owner-only receipt destination for one donation row.</summary>
    private string ReceiptUrl(int donationId) =>
        Url.Action(nameof(Receipt), "MyAccount", new { id = donationId })
            ?? $"/MyAccount/Donations/{donationId}";

    /// <summary>
    /// One My Programs row. "Upcoming" is the site's local date, exactly as the programme listing defines
    /// it (ARCHITECTURE Section 27), and only an upcoming programme can be withdrawn from.
    /// </summary>
    private MyProgramRowModel BuildProgramRow(
        ProgramInterestListItem item,
        int page,
        DateOnly today)
    {
        var isEnded = item.StartDate < today;
        var programUrl = Url.Action("Details", "Program", new { id = item.ProgramId })
            ?? $"/Program/Details/{item.ProgramId}";
        // The first page needs no page value, so the dialog's destination stays clean.
        var withdrawValues = new RouteValueDictionary { ["id"] = item.ProgramId };
        if (page > 1)
        {
            withdrawValues["page"] = page;
        }

        var withdrawUrl = Url.Action(nameof(WithdrawInterest), "MyAccount", withdrawValues)
            ?? $"/MyAccount/Programs/{item.ProgramId}/Withdraw";
        var modalId = $"ga-withdraw-{item.ProgramId}";

        return new MyProgramRowModel(
            item.ProgramId,
            item.Name,
            item.NgoName,
            item.ImagePath,
            DateRange(item.StartDate, item.EndDate),
            item.Location,
            isEnded
                ? new StatusBadgeModel("Completed", StatusBadgeTone.Neutral)
                : new StatusBadgeModel("Upcoming", StatusBadgeTone.Upcoming),
            $"Interest sent on {PakistanTime.FormatDate(item.CreatedAtUtc)}",
            programUrl,
            isEnded
                ? null
                : new ConfirmModalModel(
                    modalId,
                    "Withdraw interest",
                    // The consequence is one sentence and the action is reversible, so it is not
                    // painted as destructive (DESIGN 9.6).
                    "Your interest in this programme will be withdrawn. You can show it again while the programme is upcoming.",
                    withdrawUrl,
                    ConfirmLabel: "Withdraw interest",
                    CancelLabel: "Cancel"));
    }

    /// <summary>"12 Mar 2026", or "12 Mar 2026 - 30 Apr 2026" when the programme has an end date.</summary>
    private static string DateRange(DateOnly start, DateOnly? end)
    {
        var startText = PakistanTime.FormatDate(start);

        if (end is not { } endDate || endDate == start)
        {
            return startText;
        }

        return $"{startText} - {PakistanTime.FormatDate(endDate)}";
    }

    /// <summary>The My Programs URL for a page, with no page value on the first page.</summary>
    private string ProgramsUrl(int page) => page > 1
        ? Url.Action(nameof(Programs), "MyAccount", new { page }) ?? $"/MyAccount/Programs?page={page}"
        : Url.Action(nameof(Programs), "MyAccount") ?? "/MyAccount/Programs";

    /// <summary>The My Queries URL for a page, with no page value on the first page.</summary>
    private string MyQueriesUrl(int page) => page > 1
        ? Url.Action(nameof(Queries), "MyAccount", new { page }) ?? $"/MyAccount/Queries?page={page}"
        : Url.Action(nameof(Queries), "MyAccount") ?? "/MyAccount/Queries";

    /// <summary>The owner-only conversation destination for one query.</summary>
    private string QueryUrl(int queryId) =>
        Url.Action(nameof(Query), "MyAccount", new { id = queryId })
            ?? $"/MyAccount/Queries/{queryId}";

    /// <summary>The Help Centre form the empty state and "Raise another query" open (DESIGN 7.6).</summary>
    private string HelpQueryFormUrl() =>
        string.Concat(Url.Action("Index", "Help") ?? "/Help", "#raise-query");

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
